public class PinballRoleSelectSort : CommonSort<EPinballRoleSelectSortWayType>
{
	private int SortId(object a, object b, bool isAscending, params object[] parameters)
	{
		IPinballRoleSelectGridItemData pinballRoleSelectGridItemData = (IPinballRoleSelectGridItemData)a;
		IPinballRoleSelectGridItemData pinballRoleSelectGridItemData2 = (IPinballRoleSelectGridItemData)b;
		int id = pinballRoleSelectGridItemData.RoleData.GetId();
		int id2 = pinballRoleSelectGridItemData2.RoleData.GetId();
		if (id != id2)
		{
			return (id - id2) * (isAscending ? 1 : (-1));
		}
		return 0;
	}

	private int SortLevel(object a, object b, bool isAscending, params object[] parameters)
	{
		IPinballRoleSelectGridItemData pinballRoleSelectGridItemData = (IPinballRoleSelectGridItemData)a;
		IPinballRoleSelectGridItemData pinballRoleSelectGridItemData2 = (IPinballRoleSelectGridItemData)b;
		int level = pinballRoleSelectGridItemData.RoleData.GetLevel();
		int level2 = pinballRoleSelectGridItemData2.RoleData.GetLevel();
		if (level != level2)
		{
			return (level2 - level) * (isAscending ? 1 : (-1));
		}
		return 0;
	}

	private int SortLockState(object a, object b, bool isAscending, params object[] parameters)
	{
		IPinballRoleSelectGridItemData pinballRoleSelectGridItemData = (IPinballRoleSelectGridItemData)a;
		IPinballRoleSelectGridItemData pinballRoleSelectGridItemData2 = (IPinballRoleSelectGridItemData)b;
		bool flag = pinballRoleSelectGridItemData.RoleData.IsLocked();
		bool flag2 = pinballRoleSelectGridItemData2.RoleData.IsLocked();
		if (flag != flag2)
		{
			if (!flag)
			{
				return -1;
			}
			return 1;
		}
		return 0;
	}

	private int SortFormationFirst(object a, object b, bool isAscending, params object[] parameters)
	{
		IPinballRoleSelectGridItemData pinballRoleSelectGridItemData = (IPinballRoleSelectGridItemData)a;
		IPinballRoleSelectGridItemData pinballRoleSelectGridItemData2 = (IPinballRoleSelectGridItemData)b;
		bool flag = pinballRoleSelectGridItemData.FormationIndex >= 0;
		bool flag2 = pinballRoleSelectGridItemData2.FormationIndex >= 0;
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
			return pinballRoleSelectGridItemData.FormationIndex - pinballRoleSelectGridItemData2.FormationIndex;
		}
		return 0;
	}

	protected override void OnInitSortMap()
	{
		SortMap[EPinballRoleSelectSortWayType.Id] = SortId;
		SortMap[EPinballRoleSelectSortWayType.Level] = SortLevel;
		SortMap[EPinballRoleSelectSortWayType.LockState] = SortLockState;
		SortMap[EPinballRoleSelectSortWayType.FormationFirst] = SortFormationFirst;
	}
}
