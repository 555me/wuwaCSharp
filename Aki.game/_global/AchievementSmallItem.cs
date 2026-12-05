using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class AchievementSmallItem : GridProxyAbstract<AchievementData>
{
	private enum EChildType
	{
		Desc,
		Icon,
		ReceiveFrameObj,
		RedPoint,
		ArrowObj,
		ReceivedObj,
		ConfirmButton,
		IconTransition
	}

	private AchievementData? AchievementData;

	public Action<int>? OnClickButtonCallback;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUITextureTransitionComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		AddEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnAchievementDataWithIdNotify, OnAchievementDataWithIdNotify);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAchievementDataWithIdNotify, (Delegate)new Action<int>(OnAchievementDataWithIdNotify));
	}

	public override void Refresh(AchievementData data, bool isSelected, int gridIndex)
	{
		AchievementData = data;
		GridIndex = gridIndex;
		RefreshUi(data);
	}

	private void RefreshUi(AchievementData data)
	{
		EAchievementStateEnum finishState = data.GetFinishState();
		GetText(0).SetText(data.GetTitle(), true);
		GetItem(3).SetUIActive(data.RedPoint());
		GetItem(2).SetUIActive(finishState == EAchievementStateEnum.CanGetReward);
		GetItem(4).SetUIActive(finishState == EAchievementStateEnum.CanGetReward);
		GetItem(5).SetUIActive(finishState == EAchievementStateEnum.HaveGetReward);
		AchievementGroupData achievementGroupData = AchievementModel.Instance.GetAchievementGroupData(AchievementData.GetGroupId());
		if (!StringUtils.IsEmpty(achievementGroupData.GetSmallIcon()))
		{
			SetTextureByPath(achievementGroupData.GetSmallIcon(), GetTexture(1), null, (bool _) =>
			{
				GetUiTextureTransitionComponent(7).SetAllStateTexture(((UUITextureBase)GetTexture(1)).GetTexture());
			});
		}
	}

	private void OnAchievementDataWithIdNotify(int id)
	{
		if (id == AchievementData?.GetId())
		{
			RefreshUi(AchievementData);
		}
	}

	private void OnClickButton()
	{
		OnClickButtonCallback?.Invoke(GridIndex);
		if (AchievementData != null)
		{
			AchievementGroupData achievementGroupData = AchievementModel.Instance.GetAchievementGroupData(AchievementData.GetGroupId());
			AchievementCategoryData category = AchievementModel.Instance.GetCategory(achievementGroupData.GetCategory());
			AchievementController.Instance.OpenAchievementDetailView(category.GetId(), AchievementData.GetGroupId(), AchievementData.GetId());
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}
}
