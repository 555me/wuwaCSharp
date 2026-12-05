using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleQuestButton : BattleEntranceButton
{
	private enum EChildType
	{
		AnimNode = 2,
		QuestUpdateText
	}

	private const string MISSION_UPGRADE_IN = "MissionUpgradeIn";

	private const string MISSION_UPGRADE_OUT = "MissionUpgradeOut";

	protected LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUIItem)));
		ComponentRegisterInfos.Add((3, typeof(UUIText)));
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceStartEvent(OnSequenceStart);
		SequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
		AddEvents();
	}

	public override void Reset()
	{
		RemoveEvents();
		base.Reset();
	}

	protected override void OnShowBattleChildView()
	{
		base.OnShowBattleChildView();
		if (SequencePlayer.GetCurrentSequence() != null)
		{
			SequencePlayer.ResumeSequence();
		}
	}

	protected override void OnHideBattleChildView()
	{
		base.OnHideBattleChildView();
		if (SequencePlayer.GetCurrentSequence() != null)
		{
			SequencePlayer.PauseSequence();
		}
	}

	protected void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.MissionUpdate, (Delegate)new Action<bool>(OnMissionUpdate));
	}

	protected void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.MissionUpdate, (Delegate)new Action<bool>(OnMissionUpdate));
	}

	private void OnSequenceStart(string sequenceName)
	{
		if (!(sequenceName == "MissionUpgradeIn"))
		{
			_ = sequenceName == "MissionUpgradeOut";
			return;
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(BattleUiModel.Instance.IsMissionPanelVisible);
		}
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (!(sequenceName == "MissionUpgradeIn"))
		{
			_ = sequenceName == "MissionUpgradeOut";
			return;
		}
		SequencePlayer.PlayLevelSequenceByName("MissionUpgradeOut");
		if (AutoRunModel.Instance.GetAutoRunMode() != EAutoRunMode.Disabled)
		{
			SequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
		}
	}

	private void OnMissionUpdate(bool bNewQuest)
	{
		UUIText text = GetText(3);
		LguiUtil.Instance.SetLocalText(text, bNewQuest ? "QuestUpdateNewQuestTips" : "QuestUpdateNewGoalTips");
		SequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
		SequencePlayer.PlayLevelSequenceByName("MissionUpgradeIn");
		if (AutoRunModel.Instance.GetAutoRunMode() != EAutoRunMode.Disabled)
		{
			SequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
		}
	}
}
