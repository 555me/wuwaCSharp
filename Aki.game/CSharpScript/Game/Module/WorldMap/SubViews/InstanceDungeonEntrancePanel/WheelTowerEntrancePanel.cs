using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.InstanceDungeonEntrancePanel;

public class WheelTowerEntrancePanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int WheelTowerEntrancePanel = 0;
	}

	private const string TIME_KEY = "time";

	private const string NORMAL_KEY = "normal";

	private const string ENDLESS_KEY = "endless";

	private TipsListView? InstanceCostTipView;

	protected RewardItemBar? RewardsView;

	private TimerHandle? TimerId;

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
		RewardsView.SetRootActor(((UActorComponent)GetItem(8)).GetOwner());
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
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		if (param.Length != 0 && param[0] is TeleportMarkItem markItem)
		{
			LayoutContext.MarkItem = markItem;
			RefreshTime();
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
		}
	}

	private void OnSecondRefresh()
	{
		RefreshDifficult();
		RefreshTime();
	}

	private void RefreshDifficult()
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView.AddItemByKey("normal");
		instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		instanceDungeonCostTip.SetLeftText(ConfigMultiTextLang.GetLocalTextNew("WheelBattleMode_NormalProgress", (string)null) ?? "");
		instanceDungeonCostTip.SetStarVisible(visible: false);
		int currentRewardProgress = instance.ActivityData.GetCurrentRewardProgress(EFilterMode.Normal);
		int totalRewardProgress = instance.ActivityData.GetTotalRewardProgress(EFilterMode.Normal);
		instanceDungeonCostTip.SetRightText($"{currentRewardProgress}/{totalRewardProgress}");
		InstanceDungeonCostTip instanceDungeonCostTip2 = InstanceCostTipView.AddItemByKey("endless");
		instanceDungeonCostTip2.SetHelpButtonVisible(visible: false);
		instanceDungeonCostTip2.SetLeftText(ConfigMultiTextLang.GetLocalTextNew("WheelBattleMode_EndlessProgress", (string)null) ?? "");
		instanceDungeonCostTip2.SetStarVisible(visible: false);
		int currentRewardProgress2 = instance.ActivityData.GetCurrentRewardProgress(EFilterMode.Endless);
		int totalRewardProgress2 = instance.ActivityData.GetTotalRewardProgress(EFilterMode.Endless);
		instanceDungeonCostTip2.SetRightText($"{currentRewardProgress2}/{totalRewardProgress2}");
	}

	private void RefreshTime()
	{
		ICountDown seasonCountDownData = WheelTowerModel.Instance.GetSeasonCountDownData();
		InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView.AddItemByKey("time");
		string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_ActiveRemainTime_Text", (string)null) ?? "", new string[1] { "" });
		instanceDungeonCostTip.SetLeftText(leftText);
		instanceDungeonCostTip.SetRightText(seasonCountDownData.CountDownText ?? "");
		instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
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
