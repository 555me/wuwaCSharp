namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowDefineNpcCancelMotorcycleSharingPerformT
{
	public ENpcGroupPerformType Type { get; set; }

	public string Key { get; set; }

	public IFlowDefineNpcCancelMotorcycleSharingPerformT()
	{
		Type = ENpcGroupPerformType.HandInHand;
		Key = null;
	}
}
