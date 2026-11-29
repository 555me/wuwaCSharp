using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFastReturnEntityPosT
{
	public EFastReturnPosType Type { get; set; }

	public int EntityId { get; set; }

	public TTeleportTransitionOptionUnion TransitionOption { get; set; }

	public IFastReturnEntityPosT()
	{
		Type = EFastReturnPosType.EntityPos;
		EntityId = 0;
		TransitionOption = null;
	}
}
