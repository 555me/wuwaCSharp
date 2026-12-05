public class PhantomSmallItemGrid : SmallItemGridBase
{
	public int? MonsterId;

	public int? PhantomId;

	public bool? IsLockVisible;

	public bool? IsLockVisibleBlack;

	public bool? IsReceivableVisible;

	public bool? IsReceivedVisible;

	public bool? IsNewVisible;

	public bool? IsNotFoundVisible;

	public bool? IsSelectedFlag;

	public bool? IconHidden;

	public int? VisionRoleHeadInfo;

	public int? FetterGroupId;

	public bool? IsPhantomLock;

	public bool? IsPhantomDeprecate;

	public SmallItemMultiPlayer? MultiPlayer;

	public override ESmallItemGridType Type => ESmallItemGridType.Phantom;
}
