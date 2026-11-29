namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDartPlayableRoleInteractTypeT
{
	public EDartInteractType Type { get; set; }

	public int CompetitorId { get; set; }

	public int TargetEntityId { get; set; }

	public byte NullMask { get; set; }

	public IDartPlayableRoleInteractTypeT()
	{
		Type = EDartInteractType.Machine;
		CompetitorId = 0;
		TargetEntityId = 0;
		NullMask = 0;
	}
}
