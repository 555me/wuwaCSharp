using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public class PinballRoleViewProxy : IPinballRoleAttributeTabViewProxy, IPinballRoleWeaponTabViewProxy
{
	private PinballActivityData? ActivityData;

	private int SelectedRoleId;

	private int SelectedRoleIndex;

	private List<PinballRoleDataBase> RoleDataList;

	public void SetActivityData(PinballActivityData activityData)
	{
		ActivityData = activityData;
	}

	public void BuildRoleDataList(List<int>? formationRoleIds)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		RoleDataList = new List<PinballRoleDataBase>();
		if (ActivityData == null)
		{
			return;
		}
		int id = ActivityData.Id;
		foreach (PinballRoleConfig item in PinballConfig.Instance.GetPinballRoleConfigListByActivityId(id))
		{
			PinballRoleConfig current = item;
			if (!current.IsTrail)
			{
				PinballRoleData roleData = ActivityData.GetRoleData(current.Id);
				if (roleData != null)
				{
					RoleDataList.Add(roleData);
					continue;
				}
				PinballLockedRoleData pinballLockedRoleData = new PinballLockedRoleData(current.Id);
				pinballLockedRoleData.SetLevel(1);
				RoleDataList.Add(pinballLockedRoleData);
			}
		}
		RoleDataList.Sort((PinballRoleDataBase a, PinballRoleDataBase b) =>
		{
			if (formationRoleIds != null && formationRoleIds.Count > 0)
			{
				int num = formationRoleIds.IndexOf(a.GetId());
				int num2 = formationRoleIds.IndexOf(b.GetId());
				bool flag = num >= 0;
				bool flag2 = num2 >= 0;
				if (flag != flag2)
				{
					if (!flag)
					{
						return 1;
					}
					return -1;
				}
				if (flag & flag2)
				{
					return num - num2;
				}
			}
			bool flag3 = a.IsLocked();
			bool flag4 = b.IsLocked();
			if (flag3 != flag4)
			{
				if (!flag3)
				{
					return -1;
				}
				return 1;
			}
			int level = a.GetLevel();
			int level2 = b.GetLevel();
			return (level != level2) ? (level2 - level) : (a.GetId() - b.GetId());
		});
	}

	public void SetRoleSelectedDataByIndex(int index)
	{
		if (SelectedRoleIndex != index && index >= 0 && index < RoleDataList.Count)
		{
			SelectedRoleIndex = index;
			SelectedRoleId = RoleDataList[index].GetId();
		}
	}

	public void SetSelectedRoleDataById(int roleId)
	{
		if (SelectedRoleId != roleId)
		{
			SelectedRoleId = roleId;
			SelectedRoleIndex = RoleDataList.FindIndex((PinballRoleDataBase data) => data.GetId() == roleId);
		}
	}

	public int GetSelectedRoleId()
	{
		return SelectedRoleId;
	}

	public int GetSelectedRoleIndex()
	{
		return SelectedRoleIndex;
	}

	public List<PinballRoleDataBase> GetRoleDataList()
	{
		return RoleDataList;
	}

	public PinballActivityData GetActivityData()
	{
		return ActivityData;
	}

	public PinballRoleDataBase GetRoleData()
	{
		return RoleDataList[SelectedRoleIndex];
	}
}
