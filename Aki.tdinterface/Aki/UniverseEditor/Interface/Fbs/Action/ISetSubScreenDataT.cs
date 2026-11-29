namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetSubScreenDataT
{
	public TScreenUnion TargetScreen { get; set; }

	public ISubScreenConfigT TargetSubScreenConfig { get; set; }

	public ISubScreenTransitionT Transition { get; set; }

	public ISetSubScreenDataT()
	{
		TargetScreen = null;
		TargetSubScreenConfig = null;
		Transition = null;
	}
}
