namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum ITeleportConfig_Union : byte
{
	NONE,
	ITeleportConfig,
	IFixedPos,
	INearestEntity,
	IGravityFlipFixedPos,
	ISafePos
}
