public class WeaponSmallItemGrid : SmallItemGridBase
{
	public int? Level;

	public int? ResonanceLevel;

	public bool? IsWeaponFlagVisible;

	public override ESmallItemGridType Type => ESmallItemGridType.Weapon;
}
