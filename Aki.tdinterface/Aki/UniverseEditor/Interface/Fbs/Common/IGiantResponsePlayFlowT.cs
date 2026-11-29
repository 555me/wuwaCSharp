namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantResponsePlayFlowT
{
	public EGiantResponseType Type { get; set; }

	public IGiantFlowConfigT FlowConfig { get; set; }

	public IGiantResponsePlayFlowT()
	{
		Type = EGiantResponseType.PlayAnimation;
		FlowConfig = null;
	}
}
