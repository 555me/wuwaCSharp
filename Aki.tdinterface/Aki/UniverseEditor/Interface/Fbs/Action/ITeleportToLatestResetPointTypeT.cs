namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportToLatestResetPointTypeT
{
	public ETeleportToLatestResetPointType Type { get; set; }

	public ITeleportToLatestResetPointTypeT()
	{
		Type = ETeleportToLatestResetPointType.Directly;
	}
}
