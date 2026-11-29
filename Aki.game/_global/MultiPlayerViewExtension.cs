using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using UnrealEngine;

public class MultiPlayerViewExtension : IViewExtension
{
	private ChatNoticeComponent? ChatNotice;

	private MatchPanelComponent? MatchPanel;

	private double RequestTimeStamp;

	private readonly UUIItem RootItem;

	private readonly UUIItem ChatInfoItem;

	private readonly UUIText ChatInfoText;

	private readonly Func<List<FormationRoleSlot>> GetRoleSlots;

	private readonly Action RefreshConfirm;

	private readonly Action RefreshEnter;

	private readonly Func<bool> IsMulti;

	public MultiPlayerViewExtension(UUIItem rootItem, UUIItem chatInfoItem, UUIText chatInfoText, Func<List<FormationRoleSlot>> getRoleSlots, Action refreshConfirm, Action refreshEnter, Func<bool> isMulti)
	{
		RootItem = rootItem;
		ChatInfoItem = chatInfoItem;
		ChatInfoText = chatInfoText;
		GetRoleSlots = getRoleSlots;
		RefreshConfirm = refreshConfirm;
		RefreshEnter = refreshEnter;
		IsMulti = isMulti;
	}

	public bool ShouldActivate()
	{
		return IsMulti();
	}

	public void OnViewStart()
	{
		ChatNotice = new ChatNoticeComponent(RootItem, ChatInfoItem, ChatInfoText);
		MatchPanel = new MatchPanelComponent(GetRoleSlots);
		EventSystem.Instance.Add(EEventName.OnPushChatRowData, (Delegate)new Action<ChatRowData>(OnPushChatRowData));
		EventSystem.Instance.Add(EEventName.MatchTeamFlagChange, (Delegate)new Action<bool>(MatchTeamFlagChange));
		EventSystem.Instance.Add(EEventName.OnRefreshPlayerUiState, (Delegate)new Action<int>(OnRefreshPlayerUiState));
		EventSystem.Instance.Add(EEventName.OnRefreshEditBattleRoleReady, (Delegate)new Action<int, bool>(OnRefreshEditBattleRoleReady));
		EventSystem.Instance.Add(EEventName.ScenePlayerLeaveScene, (Delegate)new Action<int>(ScenePlayerLeaveScene));
	}

	public void OnViewRefresh()
	{
		bool editBattleTeamMatching = InstanceDungeonEntranceModel.Instance.EditBattleTeamMatching;
		MatchPanel?.Refresh(editBattleTeamMatching);
	}

	public void OnDetach()
	{
		if (ChatNotice != null)
		{
			EventSystem.Instance.Remove(EEventName.OnPushChatRowData, (Delegate)new Action<ChatRowData>(OnPushChatRowData));
			EventSystem.Instance.Remove(EEventName.MatchTeamFlagChange, (Delegate)new Action<bool>(MatchTeamFlagChange));
			EventSystem.Instance.Remove(EEventName.OnRefreshPlayerUiState, (Delegate)new Action<int>(OnRefreshPlayerUiState));
			EventSystem.Instance.Remove(EEventName.OnRefreshEditBattleRoleReady, (Delegate)new Action<int, bool>(OnRefreshEditBattleRoleReady));
			EventSystem.Instance.Remove(EEventName.ScenePlayerLeaveScene, (Delegate)new Action<int>(ScenePlayerLeaveScene));
			ChatNotice.Destroy();
			ChatNotice = null;
			MatchPanel = null;
		}
	}

	public void OnClickChat()
	{
		if (!UiManager.Instance.IsViewShow(EUiViewName.ChatView))
		{
			UiManager.Instance.OpenView(EUiViewName.ChatView);
		}
	}

	public void OnClickAddPlayer()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonEntranceModel.Instance.SetEditBattleTeamMatching(bMatching: true);
		InstanceDungeonEntranceController.Instance.SetMatchTeamMatchFlagRequest(InstanceDungeonEntranceModel.Instance.EditBattleTeamMatching);
	}

	public void OnClickInvite()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime - RequestTimeStamp > (double)OnlineModel.Instance.ApplyCd)
		{
			InstanceDungeonEntranceController.Instance.TeamMatchInviteRequest();
			RequestTimeStamp = serverTime;
			ScrollingTipsController.Instance.ShowTipsById("HaveMatched");
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsById("MatchingInviteCd");
		}
	}

	private void OnPushChatRowData(ChatRowData chatRowData)
	{
		ChatNotice?.HandlePushChatRowData(chatRowData);
	}

	private void MatchTeamFlagChange(bool isMatching)
	{
		RefreshConfirm();
		RefreshEnter();
		MatchPanel?.Refresh(isMatching);
	}

	private void OnRefreshPlayerUiState(int playerId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonModel instance = InstanceDungeonModel.Instance;
		int hostId = instance.GetMatchTeamInfo().HostId;
		foreach (FormationRoleSlot item in GetRoleSlots())
		{
			int num = item.GetPlayer() ?? (-1);
			if (num == playerId)
			{
				item.RefreshPrepareState(instance.GetPlayerUiState(num));
			}
			else if (playerId == hostId)
			{
				int playerId2 = item.GetPlayer() ?? hostId;
				item.RefreshPrepareState(instance.GetPlayerUiState(playerId2));
			}
		}
	}

	private void OnRefreshEditBattleRoleReady(int position, bool bReady)
	{
		RefreshConfirm();
		RefreshEnter();
	}

	private void ScenePlayerLeaveScene(int playerId)
	{
		RefreshConfirm();
	}
}
