using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleViewAgent
{
	protected List<int> RoleIdList;

	protected EUiTabViewName? CurSelectTabName;

	protected int CurSelectRoleId;

	protected ERoleViewState RoleViewStateInternal;

	public ETeamPositionType? TeamPositionType;

	protected EUiTabViewName? PreSelectTabName;

	public ERoleViewSource Source;

	public bool UseMainViewSort;

	public ERoleViewState RoleViewState
	{
		get
		{
			return RoleViewStateInternal;
		}
		set
		{
			RoleViewStateInternal = value;
		}
	}

	public void Init(List<int> roleIdList, int selectRoleId, EUiTabViewName? selectTabName, ERoleViewSource source = ERoleViewSource.Normal, bool useMainViewSort = false)
	{
		RoleIdList = roleIdList;
		CurSelectRoleId = selectRoleId;
		CurSelectTabName = selectTabName;
		Source = source;
		UseMainViewSort = useMainViewSort;
	}

	public IReadOnlyList<int> GetRoleIdList(Comparison<int>? customCompare = null)
	{
		if (RoleIdList.Count <= 0)
		{
			return RoleModel.Instance.GetRoleSystemRoleList(includeRobots: true, customCompare);
		}
		return RoleIdList;
	}

	public void CheckMainRoleToIdList(int mainRoleId)
	{
		if (RoleIdList.Count == 0 || RoleIdList.IndexOf(mainRoleId) >= 0 || !RoleModel.Instance.IsMainRole(mainRoleId))
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < RoleIdList.Count; i++)
		{
			if (RoleModel.Instance.IsMainRole(RoleIdList[i]))
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			RoleIdList[num] = mainRoleId;
		}
	}

	public int GetCurSelectRoleId()
	{
		bool flag = ListExtensions.IndexOf<int>(GetRoleIdList(), CurSelectRoleId) >= 0;
		if (CurSelectRoleId <= 0 || !flag)
		{
			CurSelectRoleId = GetDefaultSelectRoleId();
		}
		return CurSelectRoleId;
	}

	public int GetDefaultSelectRoleId()
	{
		if (RoleIdList.Count > 0)
		{
			return RoleIdList[0];
		}
		int? battleTeamFirstRoleId = RoleModel.Instance.GetBattleTeamFirstRoleId();
		List<int> roleSystemRoleList = RoleModel.Instance.GetRoleSystemRoleList(includeRobots: true);
		if (battleTeamFirstRoleId.HasValue && roleSystemRoleList.IndexOf(battleTeamFirstRoleId.Value) >= 0)
		{
			return battleTeamFirstRoleId.Value;
		}
		if (roleSystemRoleList.Count <= 0)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)59, "取不到角色数据！", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		return roleSystemRoleList[0];
	}

	public void SetCurSelectRoleId(int roleId)
	{
		CurSelectRoleId = roleId;
	}

	public RoleDataBase? GetCurSelectRoleData()
	{
		int curSelectRoleId = GetCurSelectRoleId();
		return RoleModel.Instance.GetRoleDataById(curSelectRoleId);
	}

	public virtual ERoleSystemMode GetRoleSystemMode()
	{
		RoleDataBase curSelectRoleData = GetCurSelectRoleData();
		if (curSelectRoleData.IsTrialRole())
		{
			if (!RoleUtils.IsSpecialTrialRole(curSelectRoleData.GetDataId()))
			{
				return ERoleSystemMode.Trial;
			}
			return ERoleSystemMode.SpecialTrial;
		}
		return ERoleSystemMode.Normal;
	}

	public IRoleSystemUiParams GetRoleSystemUiParams()
	{
		ERoleSystemMode roleSystemMode = GetRoleSystemMode();
		return RoleUiDefine.roleSystemModeUiParam[roleSystemMode];
	}

	public void SetCurSelectTabName(EUiTabViewName tabName)
	{
		CurSelectTabName = tabName;
	}

	public EUiTabViewName? GetCurSelectTabName()
	{
		return CurSelectTabName;
	}

	public void SetPreSelectTabName(EUiTabViewName? tabName)
	{
		PreSelectTabName = tabName;
	}

	public EUiTabViewName? GetPreSelectTabName()
	{
		return PreSelectTabName;
	}

	public List<UiDynamicTab> GetRoleTabDataList()
	{
		ERoleSystemMode roleSystemMode = GetRoleSystemMode();
		return new List<UiDynamicTab>(RoleModel.Instance.GetRoleTabListByUiParam(roleSystemMode, GetCurSelectRoleId()));
	}

	public int GetCurRoleResonanceGroupIndex()
	{
		RoleDataBase curSelectRoleData = GetCurSelectRoleData();
		return RoleModel.Instance.GetRoleResonanceGroupIndex(curSelectRoleData);
	}

	public List<ResonantChain>? GetCurRoleResonanceConfigList()
	{
		RoleDataBase curSelectRoleData = GetCurSelectRoleData();
		return RoleModel.Instance.GetRoleResonanceConfigList(curSelectRoleData);
	}
}
