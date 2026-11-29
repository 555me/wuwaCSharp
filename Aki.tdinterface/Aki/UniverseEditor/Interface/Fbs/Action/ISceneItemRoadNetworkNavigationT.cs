namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneItemRoadNetworkNavigationT
{
	public ERoadNetworkNavigationTarget Type { get; set; }

	public int TargetId { get; set; }

	public ISceneItemRoadNetworkNavigationT()
	{
		Type = ERoadNetworkNavigationTarget.SceneItem;
		TargetId = 0;
	}
}
