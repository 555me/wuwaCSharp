using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

[RegisterPhotoCameraComponent(EPhotoCameraComponent.Collision)]
public class PhotoCameraCollisionComponent : PhotoCameraComponentBase
{
	private const float PROBE_RADIUS = 5f;

	private const string COLLISION_PROFILE_KEY = "PhotoCameraCollisionComponent_Sweep";

	private const double ARM_RECOVER_TOLERANCE = 1.0;

	private UTraceSphereElement? SphereTrace;

	private readonly Vector SafeLocation = Vector.Create();

	private readonly Vector ArmVector = Vector.Create();

	private readonly Vector ArmDirection = Vector.Create();

	private double CurrentArmLength;

	private bool IsArmRecovering;

	protected override void OnInit()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter character = Host.Character;
		SphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)SphereTrace).bIsSingle = true;
		((UTraceBaseElement)SphereTrace).bTraceComplex = false;
		((UTraceBaseElement)SphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)SphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Camera);
		SphereTrace.Radius = 5f;
		if (character != null)
		{
			((UTraceBaseElement)SphereTrace).ActorsToIgnore.Add((AActor)(object)character);
		}
	}

	protected override void OnModeChangeFinish(PhotoCameraType? prev, PhotoCameraType next)
	{
		VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
		virtualCamera.WorldLocation.DeepCopy(virtualCamera.DesiredWorldLocation);
		virtualCamera.WorldRotation.DeepCopy(virtualCamera.DesiredWorldRotation);
		CurrentArmLength = MathUtils.Instance.VectorDistance((IVector)(object)virtualCamera.Pivot, (IVector)(object)virtualCamera.DesiredWorldLocation);
		IsArmRecovering = false;
	}

	protected override void OnTick(float deltaTime)
	{
		BP_PhotoCameraConfig_C currentConfig = Host.CurrentConfig;
		if (currentConfig == null)
		{
			return;
		}
		VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
		virtualCamera.WorldRotation.DeepCopy(virtualCamera.DesiredWorldRotation);
		virtualCamera.DesiredWorldLocation.Subtraction(virtualCamera.Pivot, ArmVector);
		double num = ArmVector.Size();
		if (num <= 1.0)
		{
			virtualCamera.WorldLocation.DeepCopy(virtualCamera.DesiredWorldLocation);
			CurrentArmLength = num;
			IsArmRecovering = false;
			return;
		}
		ArmVector.GetSafeNormal(ArmDirection, 9.99999993922529E-09);
		if (Sweep(virtualCamera.Pivot, virtualCamera.DesiredWorldLocation, SafeLocation))
		{
			CurrentArmLength = MathUtils.Instance.VectorDistance((IVector)(object)virtualCamera.Pivot, (IVector)(object)SafeLocation);
			IsArmRecovering = true;
		}
		else if (!IsArmRecovering || num <= CurrentArmLength)
		{
			CurrentArmLength = num;
			IsArmRecovering = false;
		}
		else
		{
			SPhotoCameraCommonConfig commonConfig = currentConfig.CommonConfig;
			if (commonConfig.OpenCameraAdaptive && commonConfig.AdaptiveMoveSpeed > 0f)
			{
				float num2 = MathUtils.Instance.Clamp(commonConfig.AdaptiveMoveSpeed * deltaTime, 0f, 1f);
				CurrentArmLength = MathUtils.Instance.Lerp(CurrentArmLength, num, (double)num2);
			}
			else
			{
				CurrentArmLength = num;
			}
			if (num - CurrentArmLength <= 1.0)
			{
				CurrentArmLength = num;
				IsArmRecovering = false;
			}
		}
		ArmDirection.Multiply(CurrentArmLength, ArmVector);
		virtualCamera.WorldLocation.DeepCopy(virtualCamera.Pivot);
		virtualCamera.WorldLocation.AdditionEqual(ArmVector);
	}

	protected override void OnDestroy()
	{
		if (SphereTrace != null)
		{
			((UTraceBaseElement)SphereTrace).Dispose();
			SphereTrace = null;
		}
	}

	private bool Sweep(Vector start, Vector end, Vector @out)
	{
		UTraceSphereElement sphereTrace = SphereTrace;
		UKuroHitResult hitResult = ((UTraceBaseElement)sphereTrace).HitResult;
		if (hitResult != null)
		{
			hitResult.Clear();
		}
		((UTraceBaseElement)sphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)sphereTrace, (IVector)(object)start);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)sphereTrace, (IVector)(object)end);
		if (TraceElementCommon.Instance.SphereTrace(sphereTrace, "PhotoCameraCollisionComponent_Sweep"))
		{
			TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)sphereTrace).HitResult, 0, (IVector)(object)@out);
			return true;
		}
		@out.DeepCopy(end);
		return false;
	}
}
