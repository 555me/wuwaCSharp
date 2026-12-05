namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowDefineNpcMotorcycleSharingPerformT
{
	public ENpcGroupPerformType Type { get; set; }

	public string Key { get; set; }

	public IFlowDefineNpcMotorcycleSharingPerformT()
	{
		Type = ENpcGroupPerformType.HandInHand;
		Key = null;
	}
}
