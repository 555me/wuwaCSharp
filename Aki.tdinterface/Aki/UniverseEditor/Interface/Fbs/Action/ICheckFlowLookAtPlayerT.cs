namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICheckFlowLookAtPlayerT
{
	public ECheckFlowLookAtTargetType Type { get; set; }

	public ICheckFlowLookAtPlayerT()
	{
		Type = ECheckFlowLookAtTargetType.Entity;
	}
}
