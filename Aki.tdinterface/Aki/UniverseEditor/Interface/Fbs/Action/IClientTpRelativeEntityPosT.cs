namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientTpRelativeEntityPosT
{
	public EClientTeleportType Type { get; set; }

	public int SourcePosEntityId { get; set; }

	public int TargetPosEntityId { get; set; }

	public IClientTpRelativeEntityPosT()
	{
		Type = EClientTeleportType.RelativeEntityPos;
		SourcePosEntityId = 0;
		TargetPosEntityId = 0;
	}
}
