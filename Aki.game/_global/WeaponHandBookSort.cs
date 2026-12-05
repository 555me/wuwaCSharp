using Aki.Config;

public class WeaponHandBookSort : CommonSort<EWeaponHandBookSortWayType>
{
	private int SortQuality(object? a, object? b, bool isAscending, object[]? parameters = null)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		int num = ((a is int num2) ? num2 : 0);
		int num3 = ((b is int num4) ? num4 : 0);
		WeaponConf value = WeaponConfig.Instance.GetWeaponConfigByItemId(num).Value;
		int qualityId = value.QualityId;
		value = WeaponConfig.Instance.GetWeaponConfigByItemId(num3).Value;
		int qualityId2 = value.QualityId;
		if (qualityId != qualityId2)
		{
			return (qualityId - qualityId2) * (isAscending ? 1 : (-1));
		}
		return num3 - num;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EWeaponHandBookSortWayType.Quality, SortQuality);
	}
}
