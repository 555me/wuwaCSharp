using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component.RoleMotionInteract;

public readonly struct PetalGrabPointData
{
	public Vector GrabLocation { get; }

	public Rotator GrabRotation { get; }

	public EPetalGrabHandType HandType
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public int FlightSplineId { get; }

	public ISplineMovePattern? FlightSplineMovePattern { get; }

	public PetalGrabPointData(Vector grabLocation, Rotator grabRotation, EPetalGrabHandType handType, int? flightSplineId = null, ISplineMovePattern? flightSplineMovePattern = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		GrabLocation = grabLocation;
		GrabRotation = grabRotation;
		HandType = handType;
		FlightSplineId = flightSplineId ?? (-1);
		FlightSplineMovePattern = flightSplineMovePattern;
	}
}
