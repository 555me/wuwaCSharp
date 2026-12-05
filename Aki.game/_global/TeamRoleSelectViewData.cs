using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TeamRoleSelectViewData : UiPopViewData
{
	public EFilterSortGroupId? UseWay;

	public int CurrentRoleId;

	public List<RoleDataBase>? RoleList;

	public List<BattleRoleSlotData>? BattleRoleSlotDataList;

	public int? Position = 0;

	public ETeamRoleUseFunction ForFunction;

	public int[]? FormationRoleList;

	public bool CanUseSpecialTrialRole;

	public Action<int>? ConfirmCallBack;

	public Action? OnHideFinishCallBack;

	public Action? BackCallBack;

	public Func<int, string?>? GetConfirmButtonTextCallBack;

	public Func<int, bool>? GetConfirmButtonEnableCallBack;

	public Func<int, bool>? IsNeedRevive;

	public Func<int, bool>? CanConfirmFunc;

	public Func<int, bool>? CanJoinTeam;

	public Action<int>? OnRoleSelect;

	public Action<UUIItem?>? OnModelLoadingAnchorChanged;

	public Func<int, List<TeamRoleSkillData>>? GetCustomSkillShowData;

	public Action<int>? DetailCallback;

	public Action? OnDetailOpen;

	public Action? OnDetailClose;

	public Func<int, bool>? ShowLockPanel;

	public Func<int, string>? GetLockTextCallBack;

	public Func<int, bool>? GetDetailButtonVisible;

	public Func<TeamRoleGridBase>? OverrideGridProxyCreate;

	public TeamRoleSelectViewData(EFilterSortGroupId useWay, int currentRoleId, List<RoleDataBase> roleList, Action<int>? confirmFunction, Action? backFunction, int? position = null, ETeamRoleUseFunction? forFunction = null)
	{
		UseWay = useWay;
		CurrentRoleId = currentRoleId;
		RoleList = roleList;
		BackCallBack = backFunction;
		ConfirmCallBack = confirmFunction;
		Position = position;
		ForFunction = forFunction.GetValueOrDefault();
	}

	public void SetHideFinishCallBack(Action hideFinishFunction)
	{
		OnHideFinishCallBack = hideFinishFunction;
	}

	public void SetGetConfirmButtonTextFunction(Func<int, string?> getConfirmButtonTextCallBack)
	{
		GetConfirmButtonTextCallBack = getConfirmButtonTextCallBack;
	}

	public void SetGetConfirmButtonEnableFunction(Func<int, bool> getConfirmButtonEnableCallBack)
	{
		GetConfirmButtonEnableCallBack = getConfirmButtonEnableCallBack;
	}

	public void SetOtherTeamSlotData(List<BattleRoleSlotData> dataList)
	{
		BattleRoleSlotDataList = dataList;
	}

	public void SetConfirmCheckFunction(Func<int, bool> getConfirmCheckCallBack)
	{
		CanConfirmFunc = getConfirmCheckCallBack;
	}
}
