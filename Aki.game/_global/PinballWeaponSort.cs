using Aki.Config;

public class PinballWeaponSort : CommonSort<EPinballWeaponSortWayType>
{
	private int SortQuality(object a, object b, bool isAscending, params object[] parameters)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		PinballWeaponData pinballWeaponData = (PinballWeaponData)a;
		PinballWeaponData pinballWeaponData2 = (PinballWeaponData)b;
		PinballWeaponConfig value = PinballConfig.Instance.GetPinballWeaponConfigById(pinballWeaponData.Id).Value;
		int qualityId = value.QualityId;
		value = PinballConfig.Instance.GetPinballWeaponConfigById(pinballWeaponData2.Id).Value;
		int qualityId2 = value.QualityId;
		if (qualityId != qualityId2)
		{
			return (qualityId - qualityId2) * (isAscending ? 1 : (-1));
		}
		return 0;
	}

	private int SortEquipLast(object a, object b, bool isAscending, params object[] parameters)
	{
		PinballWeaponData pinballWeaponData = (PinballWeaponData)a;
		PinballWeaponData pinballWeaponData2 = (PinballWeaponData)b;
		if (pinballWeaponData.RoleId > 0 && pinballWeaponData2.RoleId <= 0)
		{
			return 1;
		}
		if (pinballWeaponData.RoleId <= 0 && pinballWeaponData2.RoleId > 0)
		{
			return -1;
		}
		return 0;
	}

	private int SortLockLast(object a, object b, bool isAscending, params object[] parameters)
	{
		PinballWeaponData pinballWeaponData = (PinballWeaponData)a;
		PinballWeaponData pinballWeaponData2 = (PinballWeaponData)b;
		if (pinballWeaponData.GetIsLock() && !pinballWeaponData2.GetIsLock())
		{
			return 1;
		}
		if (!pinballWeaponData.GetIsLock() && pinballWeaponData2.GetIsLock())
		{
			return -1;
		}
		return 0;
	}

	protected override void OnInitSortMap()
	{
		SortMap[EPinballWeaponSortWayType.Quality] = SortQuality;
		SortMap[EPinballWeaponSortWayType.EquipLast] = SortEquipLast;
		SortMap[EPinballWeaponSortWayType.LockLast] = SortLockLast;
	}
}
