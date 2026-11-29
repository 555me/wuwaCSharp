public class SurvivorsWeaponGridData : ISurvivorsWeaponGridData
{
	public SurvivorsWeaponGainData? WeaponData { get; set; }

	public int? BondPosition { get; set; }

	public bool IsLock { get; set; }

	public int? UnlockBatch { get; set; }

	public bool IsDisable { get; set; }
}
