namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPreloadFlowsT
{
	public EPreloadObjectType Type { get; set; }

	public IPlayFlowT FlowData { get; set; }

	public IPreloadFlowsT()
	{
		Type = EPreloadObjectType.PreloadTrialCharacterForSkill;
		FlowData = null;
	}
}
