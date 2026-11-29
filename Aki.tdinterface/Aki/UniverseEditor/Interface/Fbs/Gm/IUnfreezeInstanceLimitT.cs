namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IUnfreezeInstanceLimitT
{
	public EGmCommand Type { get; set; }

	public IUnfreezeInstanceLimitT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
