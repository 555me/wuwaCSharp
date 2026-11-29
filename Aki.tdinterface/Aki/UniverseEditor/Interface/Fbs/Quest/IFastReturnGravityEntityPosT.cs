using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFastReturnGravityEntityPosT
{
	public EFastReturnPosType Type { get; set; }

	public int EntityId { get; set; }

	public TTeleportTransitionOptionUnion TransitionOption { get; set; }

	public IFastReturnGravityEntityPosT()
	{
		Type = EFastReturnPosType.EntityPos;
		EntityId = 0;
		TransitionOption = null;
	}
}
