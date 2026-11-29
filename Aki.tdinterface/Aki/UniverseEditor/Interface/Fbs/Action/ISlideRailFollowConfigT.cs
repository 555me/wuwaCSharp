namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISlideRailFollowConfigT
{
	public int EntityId { get; set; }

	public string FollowDaPath { get; set; }

	public ISlideRailFollowConfigT()
	{
		EntityId = 0;
		FollowDaPath = null;
	}
}
