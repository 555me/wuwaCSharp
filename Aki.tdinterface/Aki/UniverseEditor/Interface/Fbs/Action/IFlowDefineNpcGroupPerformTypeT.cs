namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowDefineNpcGroupPerformTypeT
{
	public ENpcGroupPerformType Type { get; set; }

	public IFlowDefineNpcGroupPerformTypeT()
	{
		Type = ENpcGroupPerformType.HandInHand;
	}
}
