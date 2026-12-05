namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IAddAllPhantomT
{
	public EGmCommand Type { get; set; }

	public IAddAllPhantomT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
