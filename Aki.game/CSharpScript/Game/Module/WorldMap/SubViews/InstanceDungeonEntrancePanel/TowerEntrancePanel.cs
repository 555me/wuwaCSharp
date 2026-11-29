using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.InstanceDungeonEntrancePanel;

public class TowerEntrancePanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int TowerEntrancePanel = 0;
	}

	private const int REWARD_ID = 3331;

	private const string TIME_KEY = "time";

	private const string DIFFICULT_KEY = "difficult";

	private const string SCORE_KEY = "score";

	private TipsListView? InstanceCostTipView;

	protected RewardItemBar? RewardsView;

	private TimerHandle? TimerId;

	private int FlowId;

	private double RemainingTime;

	public override string GetResourceId()
	{
		return "UiView_Map_Tower_Tip_Prefab";
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(true);
		}
		InstanceCostTipView = new TipsListView();
		InstanceCostTipView.Initialize((UUILayoutBase)(object)GetVerticalLayout(5));
		RewardsView = new RewardItemBar();
		RewardItemBar? rewardsView = RewardsView;
		UUIItem? item = GetItem(8);
		rewardsView.SetRootActor((item != null) ? ((UActorComponent)item).GetOwner() : null);
		base.OnStart();
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(25);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(32);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		if (param.Length != 0 && param[0] is TeleportMarkItem teleportMarkItem)
		{
			LayoutContext.MarkItem = teleportMarkItem;
			int num;
			if (teleportMarkItem == null)
			{
				num = 0;
			}
			else
			{
				MapMark value = teleportMarkItem.MarkConfig.Value;
				num = value.RelativeId;
			}
			int num2 = num;
			int markConfigId = teleportMarkItem.MarkConfigId;
			int id = ((num2 != 0) ? num2 : (InstanceDungeonEntranceConfig.Instance?.GetEntranceIdByMarkId(markConfigId) ?? 0));
			int flowId = (FlowId = InstanceDungeonEntranceConfig.Instance?.GetInstanceDungeonEntranceFlowId(id) ?? 0);
			RefreshTime();
			RefreshReward();
			RefreshExploreContainer(flowId);
			RefreshDifficult();
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateDesc(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
			bool flag = UpdateQuickGoto();
			LayoutContext?.SetConfirmBtnActive(!flag);
			ClearTimer();
			TimerId = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
			{
				OnSecondRefresh();
			}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
			RemainingTime = (double)TowerModel.Instance.TowerEndTime.GetValueOrDefault() - TimeUtil.Instance.GetServerTime();
		}
	}

	private void OnSecondRefresh()
	{
		RefreshDifficult();
		RefreshExploreContainer(FlowId);
		RefreshTime();
	}

	private void RefreshReward()
	{
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(3331);
		if (dropPackagePreviewItemList.Count == 0)
		{
			RewardsView?.SetActive(visibility: false);
			return;
		}
		RewardsView?.SetActive(visibility: true);
		RewardsView?.RebuildRewardsByData(dropPackagePreviewItemList);
	}

	private void RefreshDifficult()
	{
		InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView.AddItemByKey("difficult");
		int maxDifficulty = TowerModel.Instance.GetMaxDifficulty();
		instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		instanceDungeonCostTip.SetLeftText(ConfigMultiTextLang.GetLocalTextNew("TowerProcess", (string)null) ?? "");
		string text = TowerClimbConfig.Instance?.GetNewTowerDifficultTitle(maxDifficulty);
		instanceDungeonCostTip.SetRightText(text ?? "");
	}

	private void RefreshTime()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		ICountDown seasonCountDownData = TowerModel.Instance.GetSeasonCountDownData();
		InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView.AddItemByKey("time");
		string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_ActiveRemainTime_Text", (string)null) ?? "", new string[1] { "" });
		instanceDungeonCostTip.SetLeftText(leftText);
		instanceDungeonCostTip.SetRightText(seasonCountDownData.CountDownText ?? "");
		instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		RemainingTime--;
		if (RemainingTime < 2.0)
		{
			UniTaskExtensions.Forget<bool>(TowerController.Instance.RefreshTower());
		}
	}

	private void RefreshExploreContainer(int flowId)
	{
		if (flowId >= 4)
		{
			InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView.AddItemByKey("score");
			TowerModel instance = TowerModel.Instance;
			int maxDifficulty = instance.GetMaxDifficulty();
			int difficultyMaxStars = instance.GetDifficultyMaxStars(maxDifficulty);
			int difficultyAllStars = instance.GetDifficultyAllStars(maxDifficulty);
			instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
			instanceDungeonCostTip.SetLeftText(ConfigMultiTextLang.GetLocalTextNew("TowerScore", (string)null) ?? "");
			instanceDungeonCostTip.SetRightText($"{difficultyMaxStars}/{difficultyAllStars}");
			instanceDungeonCostTip.SetStarVisible(visible: true);
		}
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
		InstanceCostTipView?.Clear();
		ClearTimer();
	}

	private void ClearTimer()
	{
		if (TimerId != null && TimerSystem.Instance.Has(TimerId))
		{
			TimerSystem.Instance.Remove(TimerId);
			TimerId = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearTimer();
		RewardsView?.Destroy();
		InstanceCostTipView?.Clear();
		base.OnBeforeDestroy();
	}
}
