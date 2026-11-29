using CSharpScript.Game.Module.Manufacture.Forging;

public class ForgingSort : CommonSort<EForgingSortWayType>
{
	private int SortMake(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IWeaponForgingData weaponForgingData))
		{
			return 0;
		}
		if (!(b is IWeaponForgingData weaponForgingData2))
		{
			return 0;
		}
		int num = (ForgingController.Instance.CheckCanForgingOrCanUnlock(weaponForgingData.ItemId) ? 1 : 0);
		int num2 = (ForgingController.Instance.CheckCanForgingOrCanUnlock(weaponForgingData2.ItemId) ? 1 : 0);
		if (num == 1 && num == num2)
		{
			if (weaponForgingData.IsUnlock != weaponForgingData2.IsUnlock)
			{
				return (weaponForgingData.IsUnlock - weaponForgingData2.IsUnlock) * ((!isAscending) ? 1 : (-1));
			}
			return weaponForgingData.SortId - weaponForgingData2.SortId;
		}
		if (num == 0 && num == num2)
		{
			if (weaponForgingData.IsUnlock != weaponForgingData2.IsUnlock)
			{
				return (weaponForgingData2.IsUnlock - weaponForgingData.IsUnlock) * ((!isAscending) ? 1 : (-1));
			}
			return weaponForgingData.SortId - weaponForgingData2.SortId;
		}
		return (num2 - num) * ((!isAscending) ? 1 : (-1));
	}

	private int SortType(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IWeaponForgingData weaponForgingData))
		{
			return 0;
		}
		if (!(b is IWeaponForgingData weaponForgingData2))
		{
			return 0;
		}
		if (weaponForgingData2.WeaponType != weaponForgingData.WeaponType)
		{
			return (weaponForgingData2.WeaponType - weaponForgingData.WeaponType) * ((!isAscending) ? 1 : (-1));
		}
		return weaponForgingData.SortId - weaponForgingData2.SortId;
	}

	private int SortId(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IWeaponForgingData weaponForgingData))
		{
			return 0;
		}
		if (!(b is IWeaponForgingData weaponForgingData2))
		{
			return 0;
		}
		if (weaponForgingData.ItemId != weaponForgingData2.ItemId)
		{
			return (weaponForgingData2.ItemId - weaponForgingData.ItemId) * ((!isAscending) ? 1 : (-1));
		}
		return weaponForgingData.SortId - weaponForgingData2.SortId;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EForgingSortWayType.Make, SortMake);
		SortMap.Add(EForgingSortWayType.Type, SortType);
		SortMap.Add(EForgingSortWayType.Id, SortId);
	}
}
