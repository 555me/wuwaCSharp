public interface IWeaponPreviewViewParam
{
	WeaponDataBase[] WeaponDataList { get; set; }

	int SelectedIndex { get; set; }

	WeaponSkeletalObserverHandles? WeaponObservers { get; set; }
}
