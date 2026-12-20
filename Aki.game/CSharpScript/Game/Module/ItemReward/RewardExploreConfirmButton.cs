using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreConfirmButton : UiPanelBase
{
	private class EChildType
	{
		public const int ButtonText = 0;

		public const int DescriptionItem = 1;

		public const int DescriptionText = 2;

		public const int Button = 3;

		public const int TopItem = 5;

		public const int TopText = 6;
	}

	private IRewardExploreConfirmButton? ButtonData;

	private int TimeDown;

	private TimerHandle? TimeDownTimerId;

	private int CdTimeDown;

	private TimerHandle? CdTimerId;

	private readonly int ButtonIndex;

	public RewardExploreConfirmButton(AActor rootActor, int buttonIndex)
	{
		ButtonIndex = buttonIndex;
		CreateThenShowByActor(rootActor);
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickedButton));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTimeDown();
		ButtonData = null;
	}

	public void Refresh(IRewardExploreConfirmButton buttonData)
	{
		ButtonData = buttonData;
		SetButtonText(buttonData.ButtonTextId);
		bool flag = !string.IsNullOrEmpty(buttonData.TopTextId);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(6), buttonData.TopTextId);
		}
		bool flag2 = !StringUtils.IsEmpty(buttonData.DescriptionTextId);
		SetButtonDescriptionVisible(flag2);
		if (flag2)
		{
			RefreshButtonDescription();
		}
	}

	private void SetButtonText(string textId)
	{
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, textId);
	}

	private void SetButtonDescriptionVisible(bool bVisible)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	private void RefreshButtonDescription()
	{
		string descriptionTextId = ButtonData.DescriptionTextId;
		List<object> descriptionArgs = ButtonData.DescriptionArgs;
		int? timeDown = ButtonData.TimeDown;
		UUIText text = GetText(2);
		if (timeDown > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(text, descriptionTextId, new _003C_003Ez__ReadOnlySingleElementList<object>(timeDown / TimeUtil.Instance.InverseMillisecond));
			RemoveTimeDown();
			AddTimeDown(timeDown.Value);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, descriptionTextId, descriptionArgs);
		}
	}

	private void AddTimeDown(int timeDown)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		if (TimeDown == 0)
		{
			TimeDown = timeDown / TimeUtil.Instance.InverseMillisecond;
		}
		TimeDownTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTimeDownRefresh, 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTimeDown()
	{
		if (TimeDownTimerId != null && TimerSystem.GameplayTimeInstance.Has(TimeDownTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimeDownTimerId);
			TimeDownTimerId = null;
		}
	}

	private void OnTimeDownRefresh(float _)
	{
		TimeDown--;
		if (TimeDown <= 0)
		{
			RemoveTimeDown();
			if (ButtonData.OnTimeDownOnCallback != null)
			{
				ButtonData.OnTimeDownOnCallback();
			}
			if (ButtonData.IsTimeDownCloseView)
			{
				UiManager.Instance.CloseView(EUiViewName.ExploreRewardView);
			}
		}
		string descriptionTextId = ButtonData.DescriptionTextId;
		UUIText text = GetText(2);
		LguiUtil.Instance.SetLocalTextNew(text, descriptionTextId, new _003C_003Ez__ReadOnlySingleElementList<object>(TimeDown));
	}

	private void AddCdTimer(int cdTime)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		CdTimeDown = cdTime / TimeUtil.Instance.InverseMillisecond;
		CdTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnCdTimeRefresh, 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveCdTimer()
	{
		if (CdTimerId != null && TimerSystem.GameplayTimeInstance.Has(CdTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(CdTimerId);
			CdTimerId = null;
		}
	}

	private void OnCdTimeRefresh(float _)
	{
		CdTimeDown--;
		if (CdTimeDown <= 0)
		{
			RemoveCdTimer();
			SetButtonText(ButtonData.ButtonTextId);
			UUIButtonComponent? button = GetButton(3);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(true);
			}
			return;
		}
		UUIText text = GetText(0);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(ButtonData.ButtonTextId, (string)null);
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew("OnClickCd", (string)null);
		localTextNew2 = StringUtils.Format(localTextNew2, new string[1] { CdTimeDown.ToString() });
		if (text != null)
		{
			text.SetText(localTextNew + localTextNew2, true);
		}
	}

	private void OnClickedButton()
	{
		ButtonData.OnClickedCallback?.Invoke(ButtonIndex);
		int? clickCd = ButtonData.ClickCd;
		if (clickCd > 0)
		{
			AddCdTimer(clickCd.Value);
			UUIButtonComponent? button = GetButton(3);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			UUIText text = GetText(0);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(ButtonData.ButtonTextId, (string)null);
			string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew("OnClickCd", (string)null);
			localTextNew2 = StringUtils.Format(localTextNew2, new string[1] { (clickCd / TimeUtil.Instance.InverseMillisecond).ToString() });
			if (text != null)
			{
				text.SetText(localTextNew + localTextNew2, true);
			}
		}
		if (ButtonData.IsClickedCloseView)
		{
			UiManager.Instance.CloseView(EUiViewName.ExploreRewardView);
		}
	}
}
