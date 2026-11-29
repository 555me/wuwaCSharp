namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICheckFlowLookAtEntityT
{
	public ECheckFlowLookAtTargetType Type { get; set; }

	public int EntityId { get; set; }

	public ICheckFlowLookAtEntityT()
	{
		Type = ECheckFlowLookAtTargetType.Entity;
		EntityId = 0;
	}
}
