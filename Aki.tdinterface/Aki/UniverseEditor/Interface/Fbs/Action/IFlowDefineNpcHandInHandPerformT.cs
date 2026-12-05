namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowDefineNpcHandInHandPerformT
{
	public ENpcGroupPerformType Type { get; set; }

	public string Key { get; set; }

	public IFlowDefineNpcHandInHandPerformT()
	{
		Type = ENpcGroupPerformType.HandInHand;
		Key = null;
	}
}
