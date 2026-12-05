using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.ItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonResultView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public enum ECommonResultView
	{
		PanelContent,
		ResultText,
		TipsText,
		ButtonTemplate,
		ButtonParent,
		TeamPlayerItem,
		TeamPlayer1Sprite,
		TeamPlayer2Sprite
	}

	protected Dictionary<string, CommonResultButton>? ButtonMap;

	protected Dictionary<string, UUIItem>? ButtonItemMap;

	private readonly List<CommonResultButton> ButtonArray = new List<CommonResultButton>();

	protected GenericLayoutNew<CommonItemSimpleGrid>? RewardLayout;

	private TimerHandle? CounterTimer;

	private int HasRunTime;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		((UUIItem)GetText(2)).SetUIActive(false);
		SetResultText("ChallengeGetReward");
		GetItem(3).SetUIActive(false);
		ButtonMap = new Dictionary<string, CommonResultButton>();
		ButtonItemMap = new Dictionary<string, UUIItem>();
		SetupButtonFormat();
		RewardLayout = new GenericLayoutNew<CommonItemSimpleGrid>((UUILayoutBase)(object)GetHorizontalLayout(0), InitScrollViewItem);
		InitTimer();
	}

	protected override void OnBeforeDestroy()
	{
		ClearTimer();
		ResetButtonList();
		RewardLayout.ClearChildren();
		RewardLayout = null;
	}

	protected virtual void SetupButtonFormat()
	{
	}

	private CommonResultButton CreateButtonUsingTemplateButton(CommonResultButtonData data)
	{
		UUIItem item = GetItem(3);
		UUIItem item2 = GetItem(4);
		CommonResultButton commonResultButton = new CommonResultButton(LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2));
		commonResultButton.SetData(data);
		return commonResultButton;
	}

	private void ResetButtonList()
	{
		foreach (CommonResultButton value in ButtonMap.Values)
		{
			value.Destroy();
		}
		ButtonMap.Clear();
		ButtonItemMap.Clear();
	}

	public void RefreshButtonList(List<CommonResultButtonData> dataList)
	{
		foreach (CommonResultButton item in ButtonArray)
		{
			item.ResetData();
			item.SetActive(visibility: false);
		}
		int count = dataList.Count;
		List<CommonResultButton> buttonArray = ButtonArray;
		int count2 = buttonArray.Count;
		for (int i = 0; i < count; i++)
		{
			if (i < count2)
			{
				CommonResultButton commonResultButton = buttonArray[i];
				commonResultButton.SetData(dataList[i]);
				commonResultButton.SetActive(visibility: true);
			}
			else
			{
				CommonResultButton commonResultButton2 = CreateButtonUsingTemplateButton(dataList[i]);
				ButtonArray.Add(commonResultButton2);
				commonResultButton2.SetActive(visibility: true);
			}
		}
		foreach (CommonResultButton item2 in ButtonArray)
		{
			item2.DoRefreshCallBack();
		}
	}

	private ILayoutItem<CommonItemSimpleGrid> InitScrollViewItem(object data, UUIItem uiItem, int index)
	{
		CommonItemSimpleGrid commonItemSimpleGrid = new CommonItemSimpleGrid(((UActorComponent)uiItem).GetOwner());
		commonItemSimpleGrid.RefreshItem(((TItem)data).ItemData.ItemId, ((TItem)data).Count);
		return new LayoutItem<CommonItemSimpleGrid>
		{
			Key = index,
			Value = commonItemSimpleGrid
		};
	}

	public void SetResultText(string textId)
	{
		LguiUtil.Instance.SetLocalText(GetText(1), textId);
	}

	public void SetTipsText(string textId)
	{
		LguiUtil.Instance.SetLocalText(GetText(2), textId);
		((UUIItem)GetText(2)).SetUIActive(true);
	}

	private void InitTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		CounterTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)Timer, 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void Timer(float _)
	{
		foreach (CommonResultButton item in ButtonArray)
		{
			item.DoTimerCallBack(HasRunTime);
		}
		HasRunTime++;
		OnTimer();
	}

	protected virtual void OnTimer()
	{
	}

	private void ClearTimer()
	{
		if (CounterTimer != null && TimerSystem.GameplayTimeInstance.Has(CounterTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(CounterTimer);
		}
		CounterTimer = null;
	}
}
