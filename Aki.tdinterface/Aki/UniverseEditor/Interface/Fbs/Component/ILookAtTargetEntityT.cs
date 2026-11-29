namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILookAtTargetEntityT
{
	public ELookAtTargetType Type { get; set; }

	public int EntityId { get; set; }

	public ILookAtTargetEntityT()
	{
		Type = ELookAtTargetType.Entity;
		EntityId = 0;
	}
}
