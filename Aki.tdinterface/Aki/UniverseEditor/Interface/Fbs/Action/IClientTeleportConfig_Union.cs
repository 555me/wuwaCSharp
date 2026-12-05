namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum IClientTeleportConfig_Union : byte
{
	NONE,
	IClientTeleportConfig,
	IClientTpRelativeEntityPos,
	IClientTpToStreamingTargetPoint
}
