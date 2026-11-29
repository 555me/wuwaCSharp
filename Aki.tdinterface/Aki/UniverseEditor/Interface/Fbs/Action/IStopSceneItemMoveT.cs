using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStopSceneItemMoveT
{
	public List<int> EntityIds { get; set; }

	public EStopSceneItemMoveType StopType { get; set; }

	public byte NullMask { get; set; }

	public IStopSceneItemMoveT()
	{
		EntityIds = null;
		StopType = EStopSceneItemMoveType.StopAtCurrentPos;
		NullMask = 0;
	}
}
