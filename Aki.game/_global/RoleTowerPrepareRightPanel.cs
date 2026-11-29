using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerPrepareRightPanel : UiPanelBase
{
	private static class EChildType
	{
		public const int TxtLevelName = 0;

		public const int TxtLevelValue = 1;

		public const int BtnMonsterBuffLook = 2;

		public const int LevelBuffItemScroll = 3;

		public const int PnlDescItem = 4;

		public const int PnlReward = 5;

		public const int PnlStarNow = 6;

		public const int UiItem_StarNow = 7;

		public const int PnlStarNext = 8;

		public const int UiItem_StarNext = 9;

		public const int ItemScroll = 10;

		public const int UiItem_ItemBaseB = 11;

		public const int PnlFinishedTeam = 12;

		public const int PnlRole = 13;

		public const int UiItem_RoleAvatar2 = 14;

		public const int PnlStarThis = 15;

		public const int PnlStarNextDes = 16;

		public const int PnlTokenNextDes = 17;

		public const int PnlStarRoot = 18;

		public const int PnlTokenRoot = 19;

		public const int TxtStarNextDes = 20;

		public const int TxtTokenNextDes = 21;
	}

	private GenericScrollViewNew<RoleTowerFeatureItem, RoleTowerFeatureData>? FeatureList;

	private GenericScrollViewNew<RoleTowerRewardPreviewItem, RoleTowerRewardPreviewData>? RewardList;

	private GenericLayout<RoleTowerTeamAvatarItem, RoleTowerTeamAvatarData>? TeamAvatarLayout;

	private GenericLayout<RoleTowerPauseStarItem, bool>? StarNowLayout;

	private GenericLayout<RoleTowerPauseStarItem, bool>? StarNextLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIHorizontalLayout)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIHorizontalLayout)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIScrollViewWithScrollbarComponent)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIHorizontalLayout)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIText)),
			(21, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickMonsterBuffLook)) };
	}

	protected override void OnStart()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		FeatureList = new GenericScrollViewNew<RoleTowerFeatureItem, RoleTowerFeatureData>(GetScrollViewWithScrollbar(3), () => new RoleTowerFeatureItem());
		RewardList = new GenericScrollViewNew<RoleTowerRewardPreviewItem, RoleTowerRewardPreviewData>(GetScrollViewWithScrollbar(10), () => new RoleTowerRewardPreviewItem());
		TeamAvatarLayout = new GenericLayout<RoleTowerTeamAvatarItem, RoleTowerTeamAvatarData>((UUILayoutBase)(object)GetHorizontalLayout(13), () => new RoleTowerTeamAvatarItem());
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(6);
		object obj;
		if (horizontalLayout == null)
		{
			obj = null;
		}
		else
		{
			UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			obj = ((val != null) ? val.GetAttachUIChild(0) : null);
		}
		if (obj != null)
		{
			StarNowLayout = new GenericLayout<RoleTowerPauseStarItem, bool>((UUILayoutBase)(object)horizontalLayout, () => new RoleTowerPauseStarItem());
		}
		UUIHorizontalLayout horizontalLayout2 = GetHorizontalLayout(8);
		object obj2;
		if (horizontalLayout2 == null)
		{
			obj2 = null;
		}
		else
		{
			UUIItem val2 = ((ULGUIBehaviour)horizontalLayout2).RootUIComp.Get();
			obj2 = ((val2 != null) ? val2.GetAttachUIChild(0) : null);
		}
		if (obj2 != null)
		{
			StarNextLayout = new GenericLayout<RoleTowerPauseStarItem, bool>((UUILayoutBase)(object)horizontalLayout2, () => new RoleTowerPauseStarItem());
		}
	}

	public void Refresh(int stageId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable stageCfg = RoleTowerModel.Instance.GetStageCfg(stageId);
		if (stageCfg.HasValue)
		{
			RefreshTitle(stageCfg.Value);
			RefreshFeatureList(stageCfg.Value);
			bool hasReward = RefreshReward(stageCfg.Value);
			RefreshFinishedTeam(stageId, hasReward);
		}
	}

	private void RefreshTitle(RoleTowerStage cfg)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(cfg.RoleTowerStageName);
		}
		RefreshFloorRange(cfg);
	}

	private void RefreshFloorRange(RoleTowerStage cfg)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		if (text == null)
		{
			return;
		}
		IReadOnlyList<RoleTowerFloor> floorCfgListByStage = RoleTowerModel.Instance.GetFloorCfgListByStage(RoleTowerModel.Instance.CurSelectLevel, cfg.Stage);
		if (floorCfgListByStage.Count == 0)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		int num = int.MaxValue;
		int num2 = int.MinValue;
		foreach (RoleTowerFloor item in floorCfgListByStage)
		{
			RoleTowerFloor current = item;
			num = Math.Min(num, current.FloorIndex);
			num2 = Math.Max(num2, current.FloorIndex);
		}
		((UUIItem)text).SetUIActive(true);
		if (num == num2)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "RoleTowerStageShortTitle_OneFloor", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(text, "RoleTowerStageShortTitle", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
	}

	private void RefreshFeatureList(RoleTowerStage cfg)
	{
		List<RoleTowerFeatureData> list = new List<RoleTowerFeatureData>();
		if (!string.IsNullOrEmpty(cfg.RoleTowerStageDesc))
		{
			list.Add(new RoleTowerFeatureData
			{
				Desc = cfg.RoleTowerStageDesc,
				DescParams = cfg.RoleTowerStageDescParam()
			});
		}
		FeatureList?.RefreshByData(list);
	}

	private bool RefreshReward(RoleTowerStage stageCfg)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		bool flag = RefreshStarUpPreview(stageCfg);
		bool flag2 = RefreshRewardPreview(stageCfg);
		return flag | flag2;
	}

	private bool RefreshStarUpPreview(RoleTowerStage cfg)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		bool flag = cfg.StarUpPreviewLength >= 2;
		int nextStarDes = cfg.NextStarDes;
		bool flag2 = !flag && nextStarDes > 0;
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIItem? item3 = GetItem(8);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(16);
		if (item4 != null)
		{
			item4.SetUIActive(flag2);
		}
		UUIItem? item5 = GetItem(18);
		if (item5 != null)
		{
			item5.SetUIActive(flag | flag2);
		}
		if (flag)
		{
			int num = cfg.StarUpPreview(0);
			int num2 = cfg.StarUpPreview(1);
			int limit = Math.Max(GetStarLimit(), Math.Max(num, num2));
			StarNowLayout?.RefreshByData(BuildStars(limit, num));
			StarNextLayout?.RefreshByData(BuildStars(limit, num2));
		}
		else if (flag2)
		{
			Nullable stageCfgInLevel = RoleTowerModel.Instance.GetStageCfgInLevel(RoleTowerModel.Instance.CurSelectLevel, nextStarDes);
			object obj;
			if (!stageCfgInLevel.HasValue)
			{
				obj = null;
			}
			else
			{
				RoleTowerStage valueOrDefault = stageCfgInLevel.GetValueOrDefault();
				obj = valueOrDefault.RoleTowerStageName;
			}
			string text = (string)obj;
			LguiUtil.Instance.SetLocalTextNew(GetText(20), "RoleToweNextStarDes", new _003C_003Ez__ReadOnlySingleElementList<object>(string.IsNullOrEmpty(text) ? ((object)nextStarDes.ToString()) : ((object)new TableTextArgNew(text))));
		}
		return flag | flag2;
	}

	private static int GetStarLimit()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (RoleTowerStar item in RoleTowerModel.Instance.GetStarCfgListByRole())
		{
			RoleTowerStar current = item;
			num = Math.Max(num, current.StarIndex);
		}
		return num;
	}

	private static List<bool> BuildStars(int limit, int activeCount)
	{
		List<bool> list = new List<bool>();
		for (int i = 0; i < limit; i++)
		{
			list.Add(i < activeCount);
		}
		return list;
	}

	private bool RefreshRewardPreview(RoleTowerStage stageCfg)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		List<RoleTowerRewardPreviewData> list = new List<RoleTowerRewardPreviewData>();
		for (int i = 0; i < stageCfg.TokenPreviewLength; i++)
		{
			Nullable val = stageCfg.TokenPreview(i);
			if (val.HasValue)
			{
				RoleTowerModel instance = RoleTowerModel.Instance;
				DicIntInt value = val.Value;
				Nullable tokenCfg = instance.GetTokenCfg(value.Key);
				int num;
				if (!tokenCfg.HasValue)
				{
					num = 0;
				}
				else
				{
					RoleTowerToken value2 = tokenCfg.Value;
					num = value2.ItemId;
				}
				int itemId = num;
				RoleTowerRewardPreviewData roleTowerRewardPreviewData = new RoleTowerRewardPreviewData
				{
					ItemId = itemId
				};
				value = val.Value;
				roleTowerRewardPreviewData.Count = value.Value;
				list.Add(roleTowerRewardPreviewData);
			}
		}
		bool flag = list.Count > 0;
		int nextTokenDes = stageCfg.NextTokenDes;
		bool flag2 = !flag && nextTokenDes > 0;
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(10);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(flag);
			}
		}
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIItem? item2 = GetItem(19);
		if (item2 != null)
		{
			item2.SetUIActive(flag | flag2);
		}
		if (flag)
		{
			RewardList?.RefreshByData(list);
		}
		else if (flag2)
		{
			Nullable stageCfgInLevel = RoleTowerModel.Instance.GetStageCfgInLevel(RoleTowerModel.Instance.CurSelectLevel, nextTokenDes);
			object obj;
			if (!stageCfgInLevel.HasValue)
			{
				obj = null;
			}
			else
			{
				RoleTowerStage valueOrDefault = stageCfgInLevel.GetValueOrDefault();
				obj = valueOrDefault.RoleTowerStageName;
			}
			string text = (string)obj;
			LguiUtil.Instance.SetLocalTextNew(GetText(21), "RoleToweNextTokenDes", new _003C_003Ez__ReadOnlySingleElementList<object>(string.IsNullOrEmpty(text) ? ((object)nextTokenDes.ToString()) : ((object)new TableTextArgNew(text))));
		}
		return flag | flag2;
	}

	private void RefreshFinishedTeam(int stageId, bool hasReward)
	{
		RoleTowerStageData stageState = RoleTowerModel.Instance.GetStageState(stageId);
		List<int> list = stageState?.PassTeamRoleIds;
		bool flag = stageState != null && stageState.IsPassed && list != null && list.Count > 0;
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!flag & hasReward);
		}
		if (!flag)
		{
			return;
		}
		List<RoleTowerTeamAvatarData> list2 = new List<RoleTowerTeamAvatarData>();
		foreach (int item3 in list)
		{
			list2.Add(new RoleTowerTeamAvatarData
			{
				RoleId = item3
			});
		}
		TeamAvatarLayout?.RefreshByData(list2);
	}

	private void OnClickMonsterBuffLook()
	{
		RoleTowerModel.Instance.OpenMonsterDetailView(RoleTowerModel.Instance.CurSelectStage);
	}
}
