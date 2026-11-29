using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonResultButton : UiPanelBase
{
	private enum ECommonResultButton
	{
		Button,
		ButtonText,
		FloatText,
		TipsIcon,
		TipsCount,
		TipsItem
	}

	private TimerHandle? TimerId;

	private int DelayTime;

	private Action? BtnFunction;

	private CommonResultButtonData? CommonResultButtonData;

	public CommonResultButton(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(ButtonClick)) };
	}

	private void ButtonClick()
	{
		if (BtnFunction != null)
		{
			BtnFunction();
		}
		DoClickCallBack();
	}

	protected override void OnBeforeDestroy()
	{
		ClearBtnTimer();
		BtnFunction = null;
	}

	public void ResetData()
	{
		CommonResultButtonData = null;
	}

	public void SetData(CommonResultButtonData data)
	{
		CommonResultButtonData = data;
	}

	public void DoClickCallBack()
	{
		CommonResultButtonData?.GetButtonClickCallBack()?.Invoke();
	}

	public void DoTimerCallBack(int hasRunTime)
	{
		CommonResultButtonData?.GetButtonTimerCallBack()?.Invoke(hasRunTime, this);
	}

	public void DoRefreshCallBack()
	{
		CommonResultButtonData?.GetButtonRefreshCallBack()?.Invoke(this);
	}

	public void SetBtnFunction(Action btnFunction)
	{
		BtnFunction = btnFunction;
	}

	public void SetBtnCanClick(bool canClick)
	{
		UUIButtonComponent button = GetButton(0);
		if (((UUISelectableComponent)button).GetSelfInteractive() != canClick)
		{
			((UUISelectableComponent)button).SetSelfInteractive(canClick);
		}
	}

	public void SetBtnText(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalText(GetText(1), textId, args);
	}

	public UUIText GetBtnText()
	{
		return GetText(1);
	}

	public void SetTipsItem(int itemId, string? countText = null)
	{
		string text = "×" + ((countText != null) ? int.Parse(countText) : InventoryModel.Instance.GetItemCountByConfigId(itemId));
		GetText(4).SetText(text, true);
		SetItemIcon(GetTexture(3), itemId);
		GetItem(5).SetUIActive(true);
	}

	public void SetTipsItemTextColor(FColor color)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(4)).SetColor(color);
	}

	public void SetFloatText(string textId, params object[] args)
	{
		((UUIItem)GetText(2)).SetUIActive(true);
		LguiUtil.Instance.SetLocalText(GetText(2), textId, args);
	}

	public UUIText GetBtnFloatText()
	{
		((UUIItem)GetText(2)).SetUIActive(true);
		return GetText(2);
	}

	public void SetFloatTextWithTimer(int delayTime, bool canClickDuringTimer, string textId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		ClearBtnTimer();
		if (!canClickDuringTimer)
		{
			SetBtnCanClick(canClickDuringTimer);
		}
		DelayTime = delayTime;
		TimerId = TimerSystem.GameplayTimeInstance.Loop((TTimerAction)((float _) =>
		{
			if (DelayTime <= 0)
			{
				if (!canClickDuringTimer)
				{
					SetBtnCanClick(canClick: true);
				}
				else
				{
					ButtonClick();
				}
			}
			else
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(2);
				string textTableId = textId;
				CommonResultButton commonResultButton = this;
				int delayTime2 = DelayTime;
				commonResultButton.DelayTime = delayTime2 - 1;
				instance.SetLocalText(text, textTableId, new _003C_003Ez__ReadOnlySingleElementList<object>(delayTime2));
			}
		}), 1000f, delayTime + 1, 1f, (Stat)null, (string)null, true);
		((UUIItem)GetText(2)).SetUIActive(true);
	}

	protected void ClearBtnTimer()
	{
		if (TimerId != null && TimerSystem.GameplayTimeInstance.Has(TimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
		}
		TimerId = null;
	}
}
