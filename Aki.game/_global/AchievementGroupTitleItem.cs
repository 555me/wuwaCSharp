using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AchievementGroupTitleItem : UiPanelBase
{
	private enum EComponents
	{
		Confirm,
		CommonGridItem,
		Title,
		Progress,
		IconTexture,
		ProgressingText,
		ProgressPreText,
		BackgroundTexture
	}

	private AchievementGroupData? GroupData;

	private AchievementGridItem? AchievementGridItem;

	private AchievementProgressConfirmItem? ProgressConfirmItem;

	public void Initialize(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		AchievementGridItem = new AchievementGridItem();
		AchievementGridItem.Initialize(((UActorComponent)GetItem(1)).GetOwner());
		AchievementGridItem.SetActive(visibility: false);
		ProgressConfirmItem = new AchievementProgressConfirmItem(GetItem(0));
		ProgressConfirmItem.SetClickCallback(OnClickButton);
		AddEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnAchievementGroupDataNotify, OnAchievementGroupDataNotify);
	}

	public void Update(AchievementGroupData groupData)
	{
		GroupData = groupData;
		RefreshUi(groupData);
	}

	private void RefreshUi(AchievementGroupData groupData)
	{
		if (groupData == null)
		{
			return;
		}
		UUIText? text = GetText(3);
		UUIText text2 = GetText(5);
		UUIText text3 = GetText(6);
		EAchievementStateEnum finishState = groupData.GetFinishState();
		bool flag = groupData.GetRewards().Count > 0;
		UUIText? text4 = GetText(2);
		if (text4 != null)
		{
			text4.SetText(groupData.GetTitle(), true);
		}
		text.SetText(groupData.GetAchievementGroupProgress(), true);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(flag);
		}
		SetTextureByPath(groupData.GetTexture(), GetTexture(4));
		SetTextureByPath(groupData.GetBackgroundIcon(), GetTexture(7));
		ProgressConfirmItem?.SetActive((finishState == EAchievementStateEnum.CanGetReward) & flag);
		ProgressConfirmItem?.RefreshRedPoint(groupData.RedPoint());
		if (!flag)
		{
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
		}
		else
		{
			switch (finishState)
			{
			case EAchievementStateEnum.CanGetReward:
				if (text2 != null)
				{
					((UUIItem)text2).SetUIActive(false);
				}
				break;
			case EAchievementStateEnum.HaveGetReward:
				if (text2 != null)
				{
					((UUIItem)text2).SetUIActive(true);
				}
				LguiUtil.Instance.SetLocalTextNew(text2, "CollectActivity_state_recived");
				break;
			default:
				if (text2 != null)
				{
					((UUIItem)text2).SetUIActive(true);
				}
				LguiUtil.Instance.SetLocalTextNew(text2, "Text_Doing_Text");
				break;
			}
		}
		RefreshReward(groupData);
	}

	private void RefreshReward(AchievementGroupData groupData)
	{
		List<TItem> list = groupData?.GetRewards();
		if (list.Count > 0)
		{
			AchievementGridItem.SetActive(visibility: true);
			AchievementGridItemData achievementGridItemData = new AchievementGridItemData();
			achievementGridItemData.Data = list[0];
			achievementGridItemData.GetRewardState = groupData.GetFinishState() == EAchievementStateEnum.HaveGetReward;
			AchievementGridItem.Refresh(achievementGridItemData, isSelected: false, 0);
		}
		else
		{
			AchievementGridItem.SetActive(visibility: false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAchievementGroupDataNotify, (Delegate)new Action<int>(OnAchievementGroupDataNotify));
	}

	private void OnAchievementGroupDataNotify(int groupId)
	{
		RefreshUi(GroupData);
	}

	private void OnClickButton()
	{
		AchievementController.Instance.RequestGetAchievementReward(isGroup: true, GroupData.GetId());
	}
}
