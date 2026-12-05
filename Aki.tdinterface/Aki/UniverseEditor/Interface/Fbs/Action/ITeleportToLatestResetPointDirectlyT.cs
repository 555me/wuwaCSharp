namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportToLatestResetPointDirectlyT
{
	public ETeleportToLatestResetPointType Type { get; set; }

	public ITeleportToLatestResetPointDirectlyT()
	{
		Type = ETeleportToLatestResetPointType.Directly;
	}
}
