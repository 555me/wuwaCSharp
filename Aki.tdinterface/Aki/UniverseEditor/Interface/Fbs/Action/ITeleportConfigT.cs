namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportConfigT
{
	public ETeleportType Type { get; set; }

	public ITeleportConfigT()
	{
		Type = ETeleportType.FixedPos;
	}
}
