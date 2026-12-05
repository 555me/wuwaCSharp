namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IGmTeleportToEntityT
{
	public EGmCommand Type { get; set; }

	public int EntityId { get; set; }

	public int PreIncId { get; set; }

	public IGmTeleportToEntityT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		EntityId = 0;
		PreIncId = 0;
	}
}
