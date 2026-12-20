using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerBurnRoleGroupData
{
	private string Title = "";

	private List<WheelTowerBurnRoleGridData> WheelTowerBurnRoleGridDataList = new List<WheelTowerBurnRoleGridData>();

	private List<WheelTowerBurnRoleGridData> SortedTeamRoleList = new List<WheelTowerBurnRoleGridData>();

	public string GetTitle()
	{
		return Title;
	}

	public List<RoleDataBase> GetSourceRoleList()
	{
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (WheelTowerBurnRoleGridData wheelTowerBurnRoleGridData in WheelTowerBurnRoleGridDataList)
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

	private static int GetRoleSelectOrder(WheelTowerBurnRoleGridData data, Func<int, int>? getSelectOrder)
	{
		RoleDataBase role = data.GetRole();
		if (role == null || getSelectOrder == null)
		{
			return 0;
		}
		return getSelectOrder(role.GetDataId());
	}

	public void SetSortedRoleList(List<RoleDataBase>? roleList, Func<int, int>? getSelectOrder = null)
	{
		SortedTeamRoleList = new List<WheelTowerBurnRoleGridData>();
		if (roleList == null)
		{
			foreach (WheelTowerBurnRoleGridData wheelTowerBurnRoleGridData in WheelTowerBurnRoleGridDataList)
			{
				if (wheelTowerBurnRoleGridData.GetRole() != null)
				{
					SortedTeamRoleList.Add(wheelTowerBurnRoleGridData);
				}
			}
			return;
		}
		Dictionary<RoleDataBase, WheelTowerBurnRoleGridData> dictionary = new Dictionary<RoleDataBase, WheelTowerBurnRoleGridData>();
		List<WheelTowerBurnRoleGridData> list = new List<WheelTowerBurnRoleGridData>();
		foreach (WheelTowerBurnRoleGridData wheelTowerBurnRoleGridData2 in WheelTowerBurnRoleGridDataList)
		{
			RoleDataBase role = wheelTowerBurnRoleGridData2.GetRole();
			if (role != null)
			{
				if (GetRoleSelectOrder(wheelTowerBurnRoleGridData2, getSelectOrder) > 0)
				{
					list.Add(wheelTowerBurnRoleGridData2);
				}
				else
				{
					dictionary[role] = wheelTowerBurnRoleGridData2;
				}
			}
		}
		foreach (RoleDataBase role2 in roleList)
		{
			if (dictionary.TryGetValue(role2, out var value))
			{
				SortedTeamRoleList.Add(value);
			}
		}
		SortedTeamRoleList = NoLinq.OrderByToList<WheelTowerBurnRoleGridData, int>((IEnumerable<WheelTowerBurnRoleGridData>)SortedTeamRoleList, (Func<WheelTowerBurnRoleGridData, int>)GetBurnSegment);
		SortedTeamRoleList.InsertRange(0, NoLinq.OrderByToList<WheelTowerBurnRoleGridData, int>((IEnumerable<WheelTowerBurnRoleGridData>)list, (Func<WheelTowerBurnRoleGridData, int>)((WheelTowerBurnRoleGridData gridData) => GetRoleSelectOrder(gridData, getSelectOrder))));
	}

	public List<WheelTowerBurnRoleGridData> GetShowWheelTowerBurnRoleGridDataList()
	{
		return SortedTeamRoleList;
	}

	public static WheelTowerBurnRoleGroupData Phrase(string title, List<WheelTowerBurnRoleGridData> roleList)
	{
		WheelTowerBurnRoleGroupData wheelTowerBurnRoleGroupData = new WheelTowerBurnRoleGroupData();
		wheelTowerBurnRoleGroupData.Title = title;
		wheelTowerBurnRoleGroupData.WheelTowerBurnRoleGridDataList = roleList;
		wheelTowerBurnRoleGroupData.SetSortedRoleList(null);
		return wheelTowerBurnRoleGroupData;
	}
}
