using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPetalGrabRoleMotionInteractT
{
	public ERoleMotionInteractType Type { get; set; }

	public EPetalGrabHandType HandOption { get; set; }

	public IPosAndRotT GrabPointOffset { get; set; }

	public List<IPetalGrabEventT> GrabEvents { get; set; }

	public int NextPointEntityId { get; set; }

	public int FlightSplineId { get; set; }

	public TSplineMovePatternUnion FlightSplineMovePattern { get; set; }

	public byte NullMask { get; set; }

	public IPetalGrabRoleMotionInteractT()
	{
		Type = ERoleMotionInteractType.PetalGrab;
		HandOption = EPetalGrabHandType.LeftHand;
		GrabPointOffset = null;
		GrabEvents = null;
		NextPointEntityId = 0;
		FlightSplineId = 0;
		FlightSplineMovePattern = null;
		NullMask = 0;
	}
}
