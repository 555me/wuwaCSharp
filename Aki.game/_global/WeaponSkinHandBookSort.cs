using Aki.Config;

public class WeaponSkinHandBookSort : CommonSort<EWeaponSkinHandBookSortWayType>
{
	private int SortQuality(object? a, object? b, bool isAscending, object[]? parameters = null)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		int id = ((a is int num) ? num : 0);
		int id2 = ((b is int num2) ? num2 : 0);
		WeaponSkin weaponSkinConfig = WeaponConfig.Instance.GetWeaponSkinConfig(id);
		int qualityId = weaponSkinConfig.QualityId;
		weaponSkinConfig = WeaponConfig.Instance.GetWeaponSkinConfig(id2);
		int qualityId2 = weaponSkinConfig.QualityId;
		if (qualityId != qualityId2)
		{
			return (qualityId - qualityId2) * (isAscending ? 1 : (-1));
		}
		return 0;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EWeaponSkinHandBookSortWayType.Quality, SortQuality);
	}
}
