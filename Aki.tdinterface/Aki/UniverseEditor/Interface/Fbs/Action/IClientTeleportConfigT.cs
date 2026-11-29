namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientTeleportConfigT
{
	public EClientTeleportType Type { get; set; }

	public IClientTeleportConfigT()
	{
		Type = EClientTeleportType.RelativeEntityPos;
	}
}
