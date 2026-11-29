namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICheckFlowLookAtTargetT
{
	public ECheckFlowLookAtTargetType Type { get; set; }

	public ICheckFlowLookAtTargetT()
	{
		Type = ECheckFlowLookAtTargetType.Entity;
	}
}
