namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcFollowConfigT
{
	public IPerformerRangeBoundaryActionTriggerT PerformerWhenEnter { get; set; }

	public IPerformerRangeBoundaryActionTriggerT PerformerWhenExit { get; set; }

	public INpcFollowConfigT()
	{
		PerformerWhenEnter = null;
		PerformerWhenExit = null;
	}
}
