namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerEntityT
{
	public ETargetEntityType Type { get; set; }

	public EPlayerTargetType PlayerTargetType { get; set; }

	public byte NullMask { get; set; }

	public IPlayerEntityT()
	{
		Type = ETargetEntityType.Target;
		PlayerTargetType = EPlayerTargetType.CurrentRole;
		NullMask = 0;
	}
}
