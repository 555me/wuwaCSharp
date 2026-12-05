using System;
using System.Collections.Generic;

public class MultiTeamRoleData
{
	private string Title = "";

	private List<MultiTeamRoleGridData> MultiTeamRoleGridDataList = new List<MultiTeamRoleGridData>();

	private List<MultiTeamRoleGridData> SortedTeamRoleList = new List<MultiTeamRoleGridData>();

	private List<RoleDataBase> SortedRoleList = new List<RoleDataBase>();

	private Func<MultiTeamRoleGridData, bool>? PromoteToTopPredicate;

	private Func<MultiTeamRoleGridData, bool>? SinkToBottomPredicate;

	public void SetPromoteToTopPredicate(Func<MultiTeamRoleGridData, bool>? predicate)
	{
		PromoteToTopPredicate = predicate;
	}

	public void SetSinkToBottomPredicate(Func<MultiTeamRoleGridData, bool>? predicate)
	{
		SinkToBottomPredicate = predicate;
	}

	public string GetTitle()
	{
		return Title;
	}

	public List<RoleDataBase> GetSourceRoleList()
	{
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (MultiTeamRoleGridData multiTeamRoleGridData in MultiTeamRoleGridDataList)
		{
			RoleDataBase role = multiTeamRoleGridData.GetRole();
			if (role != null)
			{
				list.Add(role);
			}
		}
		return list;
	}

	public void SetSortedRoleList(List<RoleDataBase>? roleList)
	{
		if (roleList == null)
		{
			SortedTeamRoleList = new List<MultiTeamRoleGridData>();
			foreach (MultiTeamRoleGridData multiTeamRoleGridData in MultiTeamRoleGridDataList)
			{
				if (multiTeamRoleGridData.GetRole() != null)
				{
					SortedTeamRoleList.Add(multiTeamRoleGridData);
				}
			}
			ApplySortPriority();
			return;
		}
		SortedRoleList = roleList;
		SortedTeamRoleList = new List<MultiTeamRoleGridData>();
		foreach (MultiTeamRoleGridData multiTeamRoleGridData2 in MultiTeamRoleGridDataList)
		{
			RoleDataBase role = multiTeamRoleGridData2.GetRole();
			if (role != null && SortedRoleList.Contains(role))
			{
				SortedTeamRoleList.Add(multiTeamRoleGridData2);
			}
		}
		SortedTeamRoleList.Sort((MultiTeamRoleGridData a, MultiTeamRoleGridData b) =>
		{
			RoleDataBase role2 = a.GetRole();
			RoleDataBase role3 = b.GetRole();
			return (role2 != null && role3 != null) ? (SortedRoleList.IndexOf(role2) - SortedRoleList.IndexOf(role3)) : 0;
		});
		ApplySortPriority();
	}

	private void ApplySortPriority()
	{
		if ((PromoteToTopPredicate == null && SinkToBottomPredicate == null) || SortedTeamRoleList.Count == 0)
		{
			return;
		}
		List<MultiTeamRoleGridData> list = new List<MultiTeamRoleGridData>();
		List<MultiTeamRoleGridData> list2 = new List<MultiTeamRoleGridData>(SortedTeamRoleList.Count);
		List<MultiTeamRoleGridData> list3 = new List<MultiTeamRoleGridData>();
		foreach (MultiTeamRoleGridData sortedTeamRole in SortedTeamRoleList)
		{
			Func<MultiTeamRoleGridData, bool>? promoteToTopPredicate = PromoteToTopPredicate;
			if (promoteToTopPredicate != null && promoteToTopPredicate(sortedTeamRole))
			{
				list.Add(sortedTeamRole);
				continue;
			}
			Func<MultiTeamRoleGridData, bool>? sinkToBottomPredicate = SinkToBottomPredicate;
			if (sinkToBottomPredicate != null && sinkToBottomPredicate(sortedTeamRole))
			{
				list3.Add(sortedTeamRole);
			}
			else
			{
				list2.Add(sortedTeamRole);
			}
		}
		list.AddRange(list2);
		list.AddRange(list3);
		SortedTeamRoleList = list;
	}

	public List<MultiTeamRoleGridData> GetShowMultiTeamRoleGridDataList()
	{
		return SortedTeamRoleList;
	}

	public static MultiTeamRoleData Phrase(string title, List<MultiTeamRoleGridData> roleList)
	{
		MultiTeamRoleData multiTeamRoleData = new MultiTeamRoleData();
		multiTeamRoleData.Title = title;
		multiTeamRoleData.MultiTeamRoleGridDataList = roleList;
		multiTeamRoleData.SetSortedRoleList(null);
		return multiTeamRoleData;
	}
}
