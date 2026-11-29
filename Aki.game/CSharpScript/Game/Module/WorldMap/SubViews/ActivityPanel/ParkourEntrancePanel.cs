using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.ActivityPanel;

public class ParkourEntrancePanel : WorldMapSecondaryUiLayoutA
{
	public static class ParkourConstants
	{
		public const string SCORE_KEY = "score";

		public const string LINE_NUMBER_KEY = "line";
	}

	private ParkourMarkItem? SelectedMarkItem;

	private TipsListView? ScoreTipsView;

	public override string GetResourceId()
	{
		return "UiView_Huodong_Prefab";
	}

	protected override void OnStart()
	{
		ScoreTipsView = new TipsListView();
		ScoreTipsView.Initialize((UUILayoutBase)(object)GetVerticalLayout(5));
		base.OnStart();
	}

	protected override void OnBeforeDestroy()
	{
		ScoreTipsView?.Clear();
		base.OnBeforeDestroy();
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(false);
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] parameters)
	{
		if (parameters.Length != 0 && parameters[0] is ParkourMarkItem parkourMarkItem)
		{
			SelectedMarkItem = parkourMarkItem;
			LayoutContext.MarkItem = parkourMarkItem;
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateDesc(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithTrackStyle(LayoutContext);
			RefreshScore();
		}
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
		ScoreTipsView?.Clear();
	}

	private void RefreshScore()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedMarkItem == null)
		{
			return;
		}
		ActivityRunData challengeDataByMarkId = ActivityRunModel.Instance.GetChallengeDataByMarkId(SelectedMarkItem.MarkConfigId);
		Nullable config = ConfigParkourChallengeByMarkId.GetConfig(SelectedMarkItem.MarkId, true);
		if (config.HasValue)
		{
			InstanceDungeonCostTip instanceDungeonCostTip = ScoreTipsView.AddItemByKey("line");
			instanceDungeonCostTip.SetLeftText(ConfigMultiTextLang.GetLocalTextNew("CurrentLine", (string)null) ?? "");
			string text = ConfigMultiTextLang.GetLocalTextNew("LineNumber", (string)null) ?? "";
			string[] array = new string[1];
			ParkourChallenge value = config.Value;
			array[0] = value.Id.ToString();
			string rightText = StringUtils.Format(text, array);
			instanceDungeonCostTip.SetRightText(rightText);
			instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
			InstanceDungeonCostTip instanceDungeonCostTip2 = ScoreTipsView.AddItemByKey("score");
			instanceDungeonCostTip2.SetHelpButtonVisible(visible: false);
			string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_ActiveRunMaxPoint_Text", (string)null) ?? "", new string[1] { "" });
			instanceDungeonCostTip2.SetLeftText(leftText);
			if (challengeDataByMarkId.GetMiniTime() == 0)
			{
				instanceDungeonCostTip2.SetRightText(ConfigMultiTextLang.GetLocalTextNew("Text_ActivityRunNoPoint_Text", (string)null) ?? "");
			}
			else
			{
				instanceDungeonCostTip2.SetRightText(challengeDataByMarkId.GetMaxScore().ToString());
			}
		}
	}

	protected override void OnConfirmBtnClick(int index)
	{
		HandleTrack();
	}
}
