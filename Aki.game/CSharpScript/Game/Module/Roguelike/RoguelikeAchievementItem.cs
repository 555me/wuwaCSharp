using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchievementItem : GridProxyAbstract<AchievementData>
{
	private class ERoguelikeAchievementItemDefine
	{
		public const int TxtTitle = 0;

		public const int TxtProgress = 1;

		public const int RewardedItem = 2;

		public const int CommonGridItem = 3;

		public const int BtnReward = 4;

		public const int TxtConfirm = 5;

		public const int DoingItem = 6;
	}

	public CommonItemSmallItemGrid? CommonGridItem;

	public AchievementData? Data;

	public Action? OnBtnRewardClick;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnBtnRewardClickInternal));
		BtnBindInfo = list2;
	}

	protected void OnBtnRewardClickInternal()
	{
		OnBtnRewardClick?.Invoke();
	}

	protected override void OnStart()
	{
		if (CommonGridItem == null)
		{
			CommonGridItem = new CommonItemSmallItemGrid();
			CommonGridItem.Initialize(((UActorComponent)GetItem(3)).GetOwner());
		}
		CommonGridItem.SetActive(visibility: false);
	}

	public override object GetKey(AchievementData data, int displayIndex)
	{
		return data.GetId();
	}

	public override void Refresh(AchievementData data, bool isSelected, int gridIndex)
	{
		Update(data);
	}

	public void Update(AchievementData? data = null)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		Data = ((data != null) ? data : Data);
		GetText(0).SetText(Data.GetDesc(), true);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Rogue_Achievement_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			Data.GetCurrentProgress(),
			Data.GetMaxProgress()
		}));
		switch (Data.GetFinishState())
		{
		case EAchievementStateEnum.CanGetReward:
			GetItem(2).SetUIActive(false);
			((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(true);
			GetItem(6).SetUIActive(false);
			break;
		case EAchievementStateEnum.UnFinished:
			GetItem(2).SetUIActive(false);
			((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(false);
			GetItem(6).SetUIActive(true);
			break;
		case EAchievementStateEnum.HaveGetReward:
			GetItem(2).SetUIActive(true);
			((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(false);
			GetItem(6).SetUIActive(false);
			break;
		}
		List<TItem> rewards = Data.GetRewards();
		if (rewards.Count > 0)
		{
			CommonGridItem.SetActive(visibility: true);
			CommonGridItem.Refresh(rewards[0]);
		}
	}
}
