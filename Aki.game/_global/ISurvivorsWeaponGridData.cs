public interface ISurvivorsWeaponGridData
{
	SurvivorsWeaponGainData? WeaponData { get; }

	int? BondPosition { get; }

	bool IsLock { get; }

	int? UnlockBatch { get; }

	bool IsDisable { get; }
}
