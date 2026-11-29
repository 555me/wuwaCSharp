namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantTriggerStableValueT
{
	public EGiantTriggerType Type { get; set; }

	public TGiantStableValueUnion StableValueOption { get; set; }

	public IGiantTriggerStableValueT()
	{
		Type = EGiantTriggerType.RoleState;
		StableValueOption = null;
	}
}
