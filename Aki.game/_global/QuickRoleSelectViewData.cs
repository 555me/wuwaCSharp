using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class QuickRoleSelectViewData
{
	public EFilterSortGroupId? UseWay;

	public int[]? SelectedRoleList;

	public List<RoleDataBase>? RoleList;

	public string YellowTipText = "";

	public bool IsNeedChangeBtnState;

	public bool CanUseSpecialTrialRole;

	public bool ShowDetailButton = true;

	public Func<int[], bool>? CanConfirm;

	public Action<int[]>? OnConfirm;

	public Func<List<int>, UniTask>? OnWaitLoadingConfirm;

	public Action? OnBack;

	public Action? OnHideFinish;

	public Action? OnRoleSelectFull;

	public Func<int, int[], bool>? CanSelectRole;

	public QuickRoleSelectViewData(EFilterSortGroupId useWay, int[] selectedRoleList, List<RoleDataBase> roleList)
	{
		UseWay = useWay;
		SelectedRoleList = selectedRoleList;
		RoleList = roleList;
	}
}
