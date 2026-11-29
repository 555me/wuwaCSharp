namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRoadNetworkNavigationTypeT
{
	public ERoadNetworkNavigationType Type { get; set; }

	public IRoadNetworkNavigationTypeT()
	{
		Type = ERoadNetworkNavigationType.Traffic;
	}
}
