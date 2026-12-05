public class CharacterSmallItemGrid : SmallItemGridBase
{
	public int? ElementId;

	public bool? IsLockVisible;

	public bool? IsReceivableVisible;

	public bool? IsReceivedVisible;

	public bool? IsSelectedFlag;

	public bool? IsCookUp;

	public bool? IsBlack;

	public override ESmallItemGridType Type => ESmallItemGridType.Character;
}
