using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackReturnDungeonT
{
	public int DungeonId { get; set; }

	public bool IsRegroup { get; set; }

	public TTeleportTransitionOptionUnion TransitionOption { get; set; }

	public string TidTip { get; set; }

	public byte NullMask { get; set; }

	public ITrackReturnDungeonT()
	{
		DungeonId = 0;
		IsRegroup = false;
		TransitionOption = null;
		TidTip = null;
		NullMask = 0;
	}
}
