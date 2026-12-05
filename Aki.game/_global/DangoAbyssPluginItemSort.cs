public class DangoAbyssPluginItemSort : CommonSort<DangoAbyssPluginItemSort.EComposeExchangeSortWayType>
{
	public enum EComposeExchangeSortWayType
	{
		CurrentRoleFirst = 1,
		OtherRoleLast,
		RoleId,
		Quality,
		ItemId,
		LockLast,
		DeprecateFirst,
		ValidFirst,
		EquipLast
	}

	private int SortCurrentRoleFirst(object a, object b, bool isAscending, object[]? param = null)
	{
		int num = ((param != null && param.Length != 0 && param[0] is int) ? ((int)param[0]) : 0);
		AbyssPluginItemInfo obj = a as AbyssPluginItemInfo;
		AbyssPluginItemInfo abyssPluginItemInfo = b as AbyssPluginItemInfo;
		int num2 = ((obj.GetRoleId() != num) ? 1 : (-1));
		int num3 = ((abyssPluginItemInfo.GetRoleId() != num) ? 1 : (-1));
		return num2 - num3;
	}

	private int SortOtherRoleLast(object a, object b, bool isAscending, object[]? param = null)
	{
		int num = ((param != null && param.Length != 0 && param[0] is int) ? ((int)param[0]) : 0);
		AbyssPluginItemInfo obj = a as AbyssPluginItemInfo;
		AbyssPluginItemInfo abyssPluginItemInfo = b as AbyssPluginItemInfo;
		int num2 = ((obj.GetRoleId() != num) ? 1 : (-1));
		int num3 = ((abyssPluginItemInfo.GetRoleId() != num) ? 1 : (-1));
		return num2 - num3;
	}

	private int SortRoleId(object a, object b, bool isAscending, object[]? param = null)
	{
		AbyssPluginItemInfo obj = a as AbyssPluginItemInfo;
		AbyssPluginItemInfo abyssPluginItemInfo = b as AbyssPluginItemInfo;
		int num = obj.GetRoleId() - abyssPluginItemInfo.GetRoleId();
		if (!isAscending)
		{
			return -num;
		}
		return num;
	}

	private int SortQuality(object a, object b, bool isAscending, object[]? param = null)
	{
		AbyssPluginItemInfo obj = a as AbyssPluginItemInfo;
		AbyssPluginItemInfo abyssPluginItemInfo = b as AbyssPluginItemInfo;
		int num = obj.GetQuality() - abyssPluginItemInfo.GetQuality();
		if (!isAscending)
		{
			return -num;
		}
		return num;
	}

	private int SortItemId(object a, object b, bool isAscending, object[]? param = null)
	{
		AbyssPluginItemInfo obj = a as AbyssPluginItemInfo;
		AbyssPluginItemInfo abyssPluginItemInfo = b as AbyssPluginItemInfo;
		int num = obj.GetItemId() - abyssPluginItemInfo.GetItemId();
		if (!isAscending)
		{
			return -num;
		}
		return num;
	}

	private int SortLockLast(object a, object b, bool isAscending, object[]? param = null)
	{
		AbyssPluginItemInfo obj = a as AbyssPluginItemInfo;
		AbyssPluginItemInfo abyssPluginItemInfo = b as AbyssPluginItemInfo;
		int num = (obj.GetIsLock() ? 1 : (-1));
		int num2 = (abyssPluginItemInfo.GetIsLock() ? 1 : (-1));
		return num - num2;
	}

	private int SortDeprecateFirst(object a, object b, bool isAscending, object[]? param = null)
	{
		AbyssPluginItemInfo obj = a as AbyssPluginItemInfo;
		AbyssPluginItemInfo abyssPluginItemInfo = b as AbyssPluginItemInfo;
		int num = ((!obj.GetIsDeprecated()) ? 1 : (-1));
		int num2 = ((!abyssPluginItemInfo.GetIsDeprecated()) ? 1 : (-1));
		return num - num2;
	}

	private int SortValidFirst(object a, object b, bool isAscending, object[]? param = null)
	{
		int roleId = ((param != null && param.Length != 0 && param[0] is int) ? ((int)param[0]) : 0);
		AbyssPluginItemInfo item = a as AbyssPluginItemInfo;
		AbyssPluginItemInfo item2 = b as AbyssPluginItemInfo;
		int num = ((!DangoAbyssModel.Instance.IsPluginHasValidTag(roleId, item)) ? 1 : (-1));
		int num2 = ((!DangoAbyssModel.Instance.IsPluginHasValidTag(roleId, item2)) ? 1 : (-1));
		return num - num2;
	}

	private int SortEquipLast(object a, object b, bool isAscending, object[]? param = null)
	{
		AbyssPluginItemInfo obj = a as AbyssPluginItemInfo;
		AbyssPluginItemInfo abyssPluginItemInfo = b as AbyssPluginItemInfo;
		return obj.GetRoleId() - abyssPluginItemInfo.GetRoleId();
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EComposeExchangeSortWayType.CurrentRoleFirst, SortCurrentRoleFirst);
		SortMap.Add(EComposeExchangeSortWayType.OtherRoleLast, SortOtherRoleLast);
		SortMap.Add(EComposeExchangeSortWayType.RoleId, SortRoleId);
		SortMap.Add(EComposeExchangeSortWayType.Quality, SortQuality);
		SortMap.Add(EComposeExchangeSortWayType.ItemId, SortItemId);
		SortMap.Add(EComposeExchangeSortWayType.LockLast, SortLockLast);
		SortMap.Add(EComposeExchangeSortWayType.DeprecateFirst, SortDeprecateFirst);
		SortMap.Add(EComposeExchangeSortWayType.ValidFirst, SortValidFirst);
		SortMap.Add(EComposeExchangeSortWayType.EquipLast, SortEquipLast);
	}
}
