public class UiWeaponDataComponent : UiModelComponentBase
{
	private WeaponDataBase? WeaponDataInternal;

	public int WeaponConfigId => WeaponDataInternal?.GetItemId() ?? 0;

	public WeaponDataBase? WeaponData => WeaponDataInternal;

	public void SetWeaponData(WeaponDataBase weaponData)
	{
		WeaponDataInternal = weaponData;
	}
}
