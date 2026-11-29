using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerBurnRoleGroupData
{
	private string _title = "";

	private List<WheelTowerBurnRoleGridData> _wheelTowerBurnRoleGridDataList = new List<WheelTowerBurnRoleGridData>();

	private List<WheelTowerBurnRoleGridData> _sortedTeamRoleList = new List<WheelTowerBurnRoleGridData>();

	public string GetTitle()
	{
		return _title;
	}

	public List<RoleDataBase> GetSourceRoleList()
	{
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (WheelTowerBurnRoleGridData wheelTowerBurnRoleGridData in _wheelTowerBurnRoleGridDataList)
		{
			RoleDataBase role = wheelTowerBurnRoleGridData.GetRole();
			if (role != null)
			{
				list.Add(role);
			}
		}
		return list;
	}

	private static int GetBurnSegment(WheelTowerBurnRoleGridData data)
	{
		return data.GetBurnState() switch
		{
			EWheelTowerRoleBurnState.Burnable => 0, 
			EWheelTowerRoleBurnState.Burned => 2, 
			_ => 1, 
		};
	}

	public void SetSortedRoleList(List<RoleDataBase>? roleList)
	{
		_sortedTeamRoleList = new List<WheelTowerBurnRoleGridData>();
		if (roleList == null)
		{
			foreach (WheelTowerBurnRoleGridData wheelTowerBurnRoleGridData in _wheelTowerBurnRoleGridDataList)
			{
				if (wheelTowerBurnRoleGridData.GetRole() != null)
				{
					_sortedTeamRoleList.Add(wheelTowerBurnRoleGridData);
				}
			}
			return;
		}
		Dictionary<RoleDataBase, WheelTowerBurnRoleGridData> dictionary = new Dictionary<RoleDataBase, WheelTowerBurnRoleGridData>();
		foreach (WheelTowerBurnRoleGridData wheelTowerBurnRoleGridData2 in _wheelTowerBurnRoleGridDataList)
		{
			RoleDataBase role = wheelTowerBurnRoleGridData2.GetRole();
			if (role != null)
			{
				dictionary[role] = wheelTowerBurnRoleGridData2;
			}
		}
		foreach (RoleDataBase role2 in roleList)
		{
			if (dictionary.TryGetValue(role2, out var value))
			{
				_sortedTeamRoleList.Add(value);
			}
		}
		_sortedTeamRoleList = NoLinq.OrderByToList<WheelTowerBurnRoleGridData, int>((IEnumerable<WheelTowerBurnRoleGridData>)_sortedTeamRoleList, (Func<WheelTowerBurnRoleGridData, int>)GetBurnSegment);
	}

	public List<WheelTowerBurnRoleGridData> GetShowWheelTowerBurnRoleGridDataList()
	{
		return _sortedTeamRoleList;
	}

	public static WheelTowerBurnRoleGroupData Phrase(string title, List<WheelTowerBurnRoleGridData> roleList)
	{
		WheelTowerBurnRoleGroupData wheelTowerBurnRoleGroupData = new WheelTowerBurnRoleGroupData();
		wheelTowerBurnRoleGroupData._title = title;
		wheelTowerBurnRoleGroupData._wheelTowerBurnRoleGridDataList = roleList;
		wheelTowerBurnRoleGroupData.SetSortedRoleList(null);
		return wheelTowerBurnRoleGroupData;
	}
}
