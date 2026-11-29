using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAdjustHorizontalCameraT
{
	public EAdjustPlayerCamera Type { get; set; }

	public int Priority { get; set; }

	public float FadeInTime { get; set; }

	public IBaseCurveT FadeInCurve { get; set; }

	public float FadeOutTime { get; set; }

	public IBaseCurveT FadeOutCurve { get; set; }

	public float ArmLength { get; set; }

	public float MinumArmLength { get; set; }

	public float MaxiumArmLength { get; set; }

	public IVectorInfoT Offset { get; set; }

	public IVectorInfoT ArmOffset { get; set; }

	public float YawLimitMin { get; set; }

	public float YawLimitMax { get; set; }

	public float PitchLimitMin { get; set; }

	public float PitchLimitMax { get; set; }

	public float Fov { get; set; }

	public bool IsDisableResetFocus { get; set; }

	public TGravityDirectionUnion GravityDirection { get; set; }

	public bool IsDisableCollision { get; set; }

	public bool IsDisableDither { get; set; }

	public string SubScreenBindKey { get; set; }

	public int SplineEntityId { get; set; }

	public float YawAngle { get; set; }

	public float PitchAngle { get; set; }

	public float RollAngle { get; set; }

	public ICameraDepthOfFieldT DepthOfField { get; set; }

	public ICameraOffsetInMovementDirectionT OffsetInMovementDirection { get; set; }

	public float NearClipDistanceToTarget { get; set; }

	public ISpringArmSoftZoneConfigT SpringArmSoftZoneConfig { get; set; }

	public ISpringArmFixConfigT SpringArmFix { get; set; }

	public bool IsCameraFollowSplineRoll { get; set; }

	public ushort NullMask { get; set; }

	public IAdjustHorizontalCameraT()
	{
		Type = EAdjustPlayerCamera.Basic;
		Priority = 0;
		FadeInTime = 0f;
		FadeInCurve = null;
		FadeOutTime = 0f;
		FadeOutCurve = null;
		ArmLength = 0f;
		MinumArmLength = 0f;
		MaxiumArmLength = 0f;
		Offset = null;
		ArmOffset = null;
		YawLimitMin = 0f;
		YawLimitMax = 0f;
		PitchLimitMin = 0f;
		PitchLimitMax = 0f;
		Fov = 0f;
		IsDisableResetFocus = false;
		GravityDirection = null;
		IsDisableCollision = false;
		IsDisableDither = false;
		SubScreenBindKey = null;
		SplineEntityId = 0;
		YawAngle = 0f;
		PitchAngle = 0f;
		RollAngle = 0f;
		DepthOfField = null;
		OffsetInMovementDirection = null;
		NearClipDistanceToTarget = 0f;
		SpringArmSoftZoneConfig = null;
		SpringArmFix = null;
		IsCameraFollowSplineRoll = false;
		NullMask = 0;
	}
}
