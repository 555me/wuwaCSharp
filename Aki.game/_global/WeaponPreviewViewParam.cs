public class WeaponPreviewViewParam : IWeaponPreviewViewParam
{
	public WeaponDataBase[] WeaponDataList { get; set; }

	public int SelectedIndex { get; set; }

	public WeaponSkeletalObserverHandles? WeaponObservers { get; set; }
}
