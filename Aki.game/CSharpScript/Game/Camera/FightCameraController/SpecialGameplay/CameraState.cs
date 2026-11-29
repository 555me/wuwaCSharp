using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class CameraState
{
	public FName SocketName;

	public bool RotationFirst;

	public double YawMin;

	public double YawMax;

	public double FollowYawSpeedMax = 10.0;

	public double PitchMin;

	public double PitchMax;

	public double FollowPitchSpeedMax = 30.0;

	public double OverheadYawDisablePitchDeg = 85.0;

	public float FollowIdleDelaySec = 0.5f;

	public float FollowAngleReturnSec = 0.5f;

	public readonly Vector Position = Vector.Create();

	public readonly Vector Offset = Vector.Create();

	public readonly Quat Rotation = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public readonly List<FollowAxisConfig> FollowAxisConfigs = new List<FollowAxisConfig>
	{
		default,
		default,
		default
	};

	public float PredictionBaseYaw;

	public float PredictionBasePitch;

	public float Fov = 80f;

	public float ArmLength = 1000f;
}
