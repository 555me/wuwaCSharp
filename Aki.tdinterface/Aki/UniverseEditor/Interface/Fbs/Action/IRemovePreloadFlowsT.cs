namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemovePreloadFlowsT
{
	public ERemovePreloadResourceObjectType Type { get; set; }

	public IPlayFlowT FlowId { get; set; }

	public IRemovePreloadFlowsT()
	{
		Type = ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
		FlowId = null;
	}
}
