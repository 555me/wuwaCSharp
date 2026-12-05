namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowDefineNpcCancelSupportedWalkingPerformT
{
	public ENpcGroupPerformType Type { get; set; }

	public string Key { get; set; }

	public IFlowDefineNpcCancelSupportedWalkingPerformT()
	{
		Type = ENpcGroupPerformType.HandInHand;
		Key = null;
	}
}
