using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Module.InstanceDungeon;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleOnlineButton : BattleEntranceButton
{
	private enum EChildType
	{
		Button,
		RedDotItem,
		AniItem,
		Icon
	}

	[StaticVariableRuleIgnore]
	private static readonly string[] OnlinePlayerIconList = new string[3] { "Online1PIcon", "Online2PIcon", "Online3PIcon" };

	private LevelSequencePlayer? LevelSequencePlayer;

	private UUISprite? OnlineIconComponent;

	private string LastIconPathKey = string.Empty;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUIItem)));
		ComponentRegisterInfos.Add((3, typeof(UUISprite)));
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		if (param != null)
		{
			OnlineIconComponent = GetSprite(3);
			AddEvents();
			LevelSequencePlayer = new LevelSequencePlayer(RootItem.GetParentAsUIItem());
		}
	}

	protected override void OnShowBattleChildView()
	{
		base.OnShowBattleChildView();
		if (InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Matching)
		{
			GetItem(2).SetUIActive(true);
			if (LevelSequencePlayer.GetCurrentSequence() == "AutoLoop")
			{
				LevelSequencePlayer.ReplaySequenceByKey("AutoLoop");
			}
			else
			{
				LevelSequencePlayer.PlayLevelSequenceByName("AutoLoop");
			}
		}
		else
		{
			GetItem(2).SetUIActive(false);
			LevelSequencePlayer?.StopCurrentSequence();
		}
		RefreshButtonState();
	}

	public override void Reset()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		RemoveEvents();
		base.Reset();
	}

	protected void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnMatchingChange, (Action)OnMatchingChange);
		EventSystem.Instance.Add(EEventName.OnMatchingBegin, (Action)OnMatchingBegin);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnFormationInfoChanged);
		EventSystem.Instance.Add(EEventName.ChangeModeFinish, (Action)OnChangeModeFinish);
		EventSystem.Instance.Add(EEventName.OnlineDisableStateChange, (Action)OnlineDisableStateChange);
	}

	protected void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnMatchingChange, (Action)OnMatchingChange);
		EventSystem.Instance.Remove(EEventName.OnMatchingBegin, (Action)OnMatchingBegin);
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnFormationInfoChanged);
		EventSystem.Instance.Remove(EEventName.ChangeModeFinish, (Action)OnChangeModeFinish);
		EventSystem.Instance.Remove(EEventName.OnlineDisableStateChange, (Action)OnlineDisableStateChange);
	}

	private void OnMatchingChange()
	{
		if (InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Default)
		{
			GetItem(2).SetUIActive(false);
			LevelSequencePlayer?.StopCurrentSequence();
		}
	}

	private void OnMatchingBegin()
	{
		GetItem(2).SetUIActive(true);
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("AutoLoop");
	}

	private void OnFormationInfoChanged()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			RefreshButtonState();
		}
	}

	private void OnChangeModeFinish()
	{
		RefreshButtonState();
	}

	private void OnlineDisableStateChange()
	{
		RefreshButtonState();
	}

	public override void SetGamepadHide(bool isGamepad)
	{
		if (GameModeModel.Instance.IsMulti)
		{
			base.SetGamepadHide(isGamepad: false);
		}
		else
		{
			base.SetGamepadHide(isGamepad);
		}
	}

	private void RefreshOnlineIcon()
	{
		string text;
		if (GameModeModel.Instance.IsMulti)
		{
			int playerId = CreatureModel.Instance.GetPlayerId();
			OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(playerId);
			if (currentTeamListById == null)
			{
				return;
			}
			text = OnlinePlayerIconList[currentTeamListById.PlayerNumber - 1];
		}
		else
		{
			text = (OnlineModel.Instance.IsOnlineDisabled() ? "OnlineLimitIcon" : "OnlineNoLimitIcon");
		}
		if (!(LastIconPathKey == text))
		{
			LastIconPathKey = text;
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
			if (!string.IsNullOrEmpty(resourcePath))
			{
				SetSpriteByPath(resourcePath, OnlineIconComponent, setSize: true);
			}
		}
	}

	public void RefreshButtonState()
	{
		if (OnlineIconComponent == null)
		{
			return;
		}
		if (GameModeController.Instance.IsInInstance())
		{
			SetOtherHide(isHide: true);
			return;
		}
		bool isMulti = GameModeModel.Instance.IsMulti;
		if (InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Matching && !isMulti && Info.Instance.IsInGamepad())
		{
			SetOtherHide(isHide: true);
			return;
		}
		SetOtherHide(isHide: false);
		RefreshOnlineIcon();
	}
}
