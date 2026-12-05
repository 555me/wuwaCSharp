using CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class PropSmallItemGrid : SmallItemGridBase
{
	public ERoleDevelopStateTagType? RoleDevelopStateTagType;

	public int? ElementId;

	public bool? IsLockVisible;

	public bool? IsLockVisibleBlack;

	public bool? IsReceivableVisible;

	public bool? IsStarReceivableVisible;

	public bool? IsReceivedVisible;

	public bool? IsNewVisible;

	public bool? IsNotFoundVisible;

	public int? CoolDownTime;

	public bool? IsBirthdayEffectVisible;

	public bool? IsOrnamentConflictVisible;

	public bool? IsTimeFlagVisible;

	public override ESmallItemGridType Type => ESmallItemGridType.Prop;
}
