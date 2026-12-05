namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ITeleportToEntityT
{
	public EGmCommand Type { get; set; }

	public int EntityId { get; set; }

	public float Rotation { get; set; }

	public byte NullMask { get; set; }

	public ITeleportToEntityT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		EntityId = 0;
		Rotation = 0f;
		NullMask = 0;
	}
}
