namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOverrideLookAtTypeT
{
	public EOverrideLookAtType Type { get; set; }

	public IOverrideLookAtTypeT()
	{
		Type = EOverrideLookAtType.CheckFlowLookAt;
	}
}
