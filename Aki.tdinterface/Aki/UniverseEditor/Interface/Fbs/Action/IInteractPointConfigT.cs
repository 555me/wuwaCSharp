namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractPointConfigT
{
	public EInteractUnlockType Type { get; set; }

	public IInteractPointConfigT()
	{
		Type = EInteractUnlockType.Sequence;
	}
}
