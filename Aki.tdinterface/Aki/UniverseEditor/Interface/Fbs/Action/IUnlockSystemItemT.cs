namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUnlockSystemItemT
{
	public TUnlockSystemOptionUnion SystemOption { get; set; }

	public IUnlockSystemItemT()
	{
		SystemOption = null;
	}
}
