using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.CorniceMeeting;

public class CorniceMeetingEntrancePanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int CorniceMeetingPanel = 0;
	}

	private const string CURRENT_DUNGEON = "CurrentDungeon";

	private const string SCORE_KEY = "score";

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

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(32);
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

	protected override void OnBeforeDestroy()
	{
		ScoreTipsView?.Clear();
		base.OnBeforeDestroy();
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		if (param.Length != 0 && param[0] is CorniceMeetingMarkItem markItem)
		{
			LayoutContext.MarkItem = markItem;
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateDesc(LayoutContext);
			UpdateButtonState();
			RefreshScore();
		}
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
		ScoreTipsView?.Clear();
	}

	private void RefreshScore()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		ActivityCorniceMeetingData currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		CorniceMeetingMarkItem corniceMeetingMarkItem = LayoutContext.MarkItem as CorniceMeetingMarkItem;
		Nullable val = ActivityCorniceMeetingConfig.Instance?.GetCorniceMeetingChallengeByMarkId(corniceMeetingMarkItem?.MarkId ?? 0);
		if (!val.HasValue)
		{
			return;
		}
		CorniceChallenge value = val.Value;
		ActivityCorniceMeetingLevelEntryData levelEntryData = currentActivityData.GetLevelEntryData(value.Id);
		if (levelEntryData == null)
		{
			return;
		}
		InstanceDungeonCostTip instanceDungeonCostTip = ScoreTipsView?.AddItemByKey("CurrentDungeon");
		if (instanceDungeonCostTip != null)
		{
			instanceDungeonCostTip.SetLeftText(ConfigMultiTextLang.GetLocalTextNew("CorniceMeetingMarkPanelCurrent", (string)null) ?? "");
			value = val.Value;
			instanceDungeonCostTip.SetRightText(ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null) ?? "");
			instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		}
		InstanceDungeonCostTip instanceDungeonCostTip2 = ScoreTipsView?.AddItemByKey("score");
		if (instanceDungeonCostTip2 != null)
		{
			instanceDungeonCostTip2.SetHelpButtonVisible(visible: false);
			instanceDungeonCostTip2.SetLeftText(ConfigMultiTextLang.GetLocalTextNew("CorniceMeetingMarkPanelScore", (string)null) ?? "");
			if (levelEntryData.MaxScore == 0)
			{
				instanceDungeonCostTip2.SetRightText(ConfigMultiTextLang.GetLocalTextNew("ActivityCorniceMeetingScoreNoRecord", (string)null) ?? "");
				return;
			}
			int maxScore = levelEntryData.MaxScore;
			int maxScoreConfig = levelEntryData.GetMaxScoreConfig();
			int num = ((maxScore > maxScoreConfig) ? maxScoreConfig : maxScore);
			string rightText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_ItemCost_Text", (string)null) ?? "", new string[2]
			{
				num.ToString(),
				maxScoreConfig.ToString()
			});
			instanceDungeonCostTip2.SetRightText(rightText);
		}
	}

	private void UpdateButtonState()
	{
		LayoutContext?.SetConfirmBtnText("Text_TeleportFastMove_Text");
	}

	protected override void OnConfirmBtnClick(int index)
	{
		CloseWithCallBack(() =>
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			CorniceMeetingMarkItem corniceMeetingMarkItem = LayoutContext.MarkItem as CorniceMeetingMarkItem;
			Nullable val = ActivityCorniceMeetingConfig.Instance?.GetCorniceMeetingChallengeByMarkId(corniceMeetingMarkItem?.MarkId ?? 0);
			if (val.HasValue)
			{
				ActivityCorniceMeetingController instance = ActivityCorniceMeetingController.Instance;
				CorniceChallenge value = val.Value;
				instance.CorniceMeetingChallengeTransRequest(value.Id);
			}
		});
	}
}
