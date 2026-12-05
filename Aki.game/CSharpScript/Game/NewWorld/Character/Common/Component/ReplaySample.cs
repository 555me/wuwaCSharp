using Aki.Protocol;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class ReplaySample
{
	public Vector Location = Vector.Create();

	public Rotator Rotation = Rotator.Create();

	public Vector LinearVelocity = Vector.Create();

	public Vector SlideForward = Vector.Create();

	public float ControllerPitch;

	public int MovementMode;

	public int Input;

	public double TimeStamp;

	public RelativeMove? RelativeMove;

	public int ControllerPlayerId;

	public float TimeScale;

	public long ServerTimeStamp;

	public int Rtt;

	public ReplaySample(MoveReplaySample moveInfo, int controllerPlayerId, double time)
	{
		Vector location = moveInfo.Location;
		Rotator rotation = moveInfo.Rotation;
		Vector linearVelocity = moveInfo.LinearVelocity;
		Vector slideForward = moveInfo.SlideForward;
		Location.Set((double)location.X, (double)location.Y, (double)location.Z);
		Rotation.Set(rotation.Pitch, rotation.Yaw, rotation.Roll);
		if (linearVelocity != null)
		{
			LinearVelocity.Set((double)linearVelocity.X, (double)linearVelocity.Y, (double)linearVelocity.Z);
		}
		if (slideForward != null)
		{
			SlideForward.Set((double)slideForward.X, (double)slideForward.Y, (double)slideForward.Z);
		}
		ControllerPitch = moveInfo.ControllerPitch;
		MovementMode = moveInfo.MovementMode;
		Input = moveInfo.InputDirection;
		TimeScale = moveInfo.TimeScale;
		TimeStamp = time;
		ControllerPlayerId = controllerPlayerId;
		ServerTimeStamp = moveInfo.ServerTimeStamp;
		Rtt = moveInfo.RTT;
		RelativeMoveReplaySample relativeMoveReplaySample = moveInfo.RelativeMoveReplaySample;
		if (relativeMoveReplaySample != null)
		{
			RelativeMove = new RelativeMove
			{
				BaseMovementEntityId = relativeMoveReplaySample.BaseMovementEntityId
			};
			Rotator relativeRotation = relativeMoveReplaySample.RelativeRotation;
			Vector relativeLocation = relativeMoveReplaySample.RelativeLocation;
			RelativeMove.RelativeRotation = Rotator.Create(relativeRotation.Pitch, relativeRotation.Yaw, relativeRotation.Roll);
			RelativeMove.RelativeLocation = Vector.Create((double)relativeLocation.X, (double)relativeLocation.Y, (double)relativeLocation.Z);
		}
	}
}
