namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowDefineNpcSupportedWalkingPerformT
{
	public ENpcGroupPerformType Type { get; set; }

	public string Key { get; set; }

	public IFlowDefineNpcSupportedWalkingPerformT()
	{
		Type = ENpcGroupPerformType.HandInHand;
		Key = null;
	}
}
