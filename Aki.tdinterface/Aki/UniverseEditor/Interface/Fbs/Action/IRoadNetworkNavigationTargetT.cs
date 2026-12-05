namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRoadNetworkNavigationTargetT
{
	public ERoadNetworkNavigationTarget Type { get; set; }

	public IRoadNetworkNavigationTargetT()
	{
		Type = ERoadNetworkNavigationTarget.SceneItem;
	}
}
