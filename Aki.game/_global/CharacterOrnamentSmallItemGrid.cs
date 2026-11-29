public class CharacterOrnamentSmallItemGrid : SmallItemGridBase
{
	public bool? IsLockVisibleBlack;

	public bool? IsReceivableVisible;

	public bool? IsReceivedVisible;

	public bool? IsSelectedFlag;

	public bool? IsOrnamentConflictVisible;

	public override ESmallItemGridType Type => ESmallItemGridType.CharacterOrnament;
}
