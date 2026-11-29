using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeMemoryPlaceView : UiViewBase
{
	private class ERoguelikeMemoryPlaceViewDefine
	{
		public const int CaptionItem = 0;

		public const int BtnTokenOverView = 1;

		public const int BtnAchievementView = 2;

		public const int TxtCurLevel = 3;

		public const int TxtScore = 4;

		public const int TxtAchievementCollect = 5;

		public const int TxtTokenCollect = 6;

		public const int LoopScrollView = 7;

		public const int LoopScrollItem = 8;

		public const int PanelBottom = 9;
	}

	protected PopupCaptionItem? CaptionItem;

	protected LoopScrollView<RoguelikeMemoryRewardItem, RoguelikeMemoryRewardItemData>? LoopScrollView;

	protected SeasonData? SeasonData;

	public RoguelikeMemoryPlaceView(UiViewInfo info)
		: base(info)
	{
	}

	private RoguelikeMemoryRewardItem CreateLoopScrollItem()
	{
		return new RoguelikeMemoryRewardItem();
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnBtnTokenOverViewClick));
		num++;
		span2[num] = (2, new Action(OnBtnAchievementViewClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(() =>
		{
			UiManager.Instance.CloseView(ViewInfo.Name);
		});
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(7);
		AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
		LoopScrollView = new LoopScrollView<RoguelikeMemoryRewardItem, RoguelikeMemoryRewardItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateLoopScrollItem);
		((ULGUIBehaviour)GetLoopScrollViewComponent(7)).RootUIComp.Get().GetParentAsUIItem().SetUIActive(false);
		CaptionItem.SetHelpBtnActive(state: false);
		object? openParam = OpenParam;
		SeasonData = (SeasonData?)((openParam is SeasonData) ? openParam : null);
		IReadOnlyList<RogueSeasonReward> rogueSeasonReward = RoguelikeConfig.Instance.GetRogueSeasonReward(SeasonData.SeasonId);
		List<RoguelikeMemoryRewardItemData> list = new List<RoguelikeMemoryRewardItemData>();
		for (int num = 0; num < rogueSeasonReward.Count; num++)
		{
			RogueSeasonReward value = rogueSeasonReward[num];
			RoguelikeMemoryRewardItemData roguelikeMemoryRewardItemData = new RoguelikeMemoryRewardItemData();
			roguelikeMemoryRewardItemData.SeasonReward = SeasonData.SeasonRewardList[num];
			roguelikeMemoryRewardItemData.Config = value;
			list.Add(roguelikeMemoryRewardItemData);
		}
		LoopScrollView.ReloadData(list);
		UpdateView();
	}

	private void OnBtnTokenOverViewClick()
	{
		UiManager.Instance.OpenView(EUiViewName.RoguelikeTokenOverView, SeasonData);
	}

	private void OnBtnAchievementViewClick()
	{
		UiManager.Instance.OpenView(EUiViewName.RoguelikeAchievementView);
	}

	protected void UpdateView()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		int count = SeasonData.SeasonRewardList.Count;
		RogueParam value = RoguelikeModel.Instance.GetParamConfigBySeasonId().Value;
		int pointItem = value.PointItem;
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(pointItem);
		Nullable paramConfigBySeasonId = RoguelikeModel.Instance.GetParamConfigBySeasonId();
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "Roguelike_MemoryPlace_Level", new _003C_003Ez__ReadOnlySingleElementList<object>(count.ToString()));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		object[] array = new object[2] { itemCountByConfigId, null };
		value = paramConfigBySeasonId.Value;
		array[1] = value.PointItemMaxCount;
		instance.SetLocalTextNew(text, "Roguelike_MemoryPlace_Exp", new _003C_003Ez__ReadOnlyArray<object>(array));
		Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(SeasonData.SeasonId);
		AchievementModel instance2 = AchievementModel.Instance;
		RogueSeason value2 = rogueSeasonConfigById.Value;
		List<AchievementGroupData> achievementCategoryGroups = instance2.GetAchievementCategoryGroups(value2.Achievement);
		int num = 0;
		int num2 = 0;
		foreach (AchievementGroupData item in achievementCategoryGroups)
		{
			num2 += item.GetMaxProgress();
			num += item.GetCurrentProgress();
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "Rogue_MemoryPlace_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
		int count2 = RoguelikeConfig.Instance.GetRogueTokenBySeasonId(SeasonData.SeasonId).Count;
		int count3 = SeasonData.RoguelikeTokenList.Count;
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "Rogue_MemoryPlace_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { count3, count2 }));
	}
}
