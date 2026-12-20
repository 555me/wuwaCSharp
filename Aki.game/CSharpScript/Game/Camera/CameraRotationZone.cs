using System;
using System.Collections.Generic;
using System.Diagnostics;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class CameraRotationZone
{
	private enum ECameraZoneState
	{
		Standby,
		InDeadZone,
		InSoftZone,
		DeadZoneTransitionToSoftZone,
		TransitionToForward,
		TransitionToForwardWithSoftZone
	}

	private const int CAMERA_DIRECTION_LENGTH = 500;

	private const int CAMERA_DIRECTION_ARROW_SIZE = 2000;

	private const int INVALID_PITCH_THRESHOLD = 100;

	private const float INVALID_PITCH_TIME = 0.5f;

	private readonly int[] VehicleStandbyZone = new int[1] { GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.镜头保持"] };

	private readonly int[] CharacterStandbyZone = new int[1] { GameplayTagDefine.EGameplayTagId["角色.Common.功能开关.镜头保持"] };

	private float MotorStandByLargePitchAngle = 85f;

	private float MotorStandByLargePitchTime = 2f;

	private FightCameraLogicComponent? Camera;

	private EntityHandle? CharacterEntityHandle;

	private CharacterInputComponent? CharacterInputComponent;

	private CharacterActorComponent? CharacterActorComponent;

	private CharacterGlideComponent? CharacterGlideComponent;

	private CharacterAnimationComponent? CharacterAnimationComponent;

	private BaseTagComponent? CharacterTagComponent;

	private bool IsMecha;

	private CharacterJetFlightComponent? CharacterJetFlightComponent;

	private CharacterFlowerFlyingComponent? CharacterFlowerFlyingComponent;

	private EntityHandle? VehicleEntityHandle;

	private VehicleActorComponent? VehicleActorComponent;

	private VehicleTagComponent? VehicleTagComponent;

	private ECameraZoneState CameraPitchZoneState;

	private ECameraZoneState CameraYawZoneState;

	private float StandByLargePitchAngle;

	private float YawInputTime;

	private float YawRollbackTime;

	private float YawMovementRollbackTime;

	private float YawSoftZoneMin;

	private float YawSoftZoneMax;

	private float YawDeadZoneMin;

	private float YawDeadZoneMax;

	private float PitchInputTime;

	private float PitchRollbackTime;

	private float PitchMovementRollbackTime;

	private float PitchSoftZoneMin;

	private float PitchSoftZoneMax;

	private float PitchDeadZoneMin;

	private float PitchDeadZoneMax;

	private readonly Vector InputVector = Vector.Create();

	private readonly Vector TmpVector = Vector.Create();

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Rotator TmpRotator1 = Rotator.Create();

	private readonly HashSet<object> BlockSet = new HashSet<object>();

	private readonly bool EnableDebug;

	public string DebugPitchZoneState => CameraPitchZoneState.ToString();

	public string DebugYawZoneState => CameraYawZoneState.ToString();

	private bool UseMechaAirPassageRotation
	{
		get
		{
			if (IsMecha)
			{
				EntityHandle? characterEntityHandle = CharacterEntityHandle;
				if (characterEntityHandle != null && characterEntityHandle.Valid)
				{
					FightCameraLogicComponent camera = Camera;
					if (camera != null && camera.CameraZoneMode == EFightCameraZoneMode.Character)
					{
						return camera.IsInMechaAirPassage;
					}
					return false;
				}
			}
			return false;
		}
	}

	public void Init(FightCameraLogicComponent camera)
	{
		Camera = camera;
		MotorStandByLargePitchAngle = ConfigCommonParamById.GetFloatConfig("MotorJumpPitchThreshold") ?? 100f;
		MotorStandByLargePitchTime = ConfigCommonParamById.GetFloatConfig("MotorJumpPitchTime") ?? 0.5f;
	}

	public void SetCharacter(EntityHandle? characterEntityHandle)
	{
		CharacterEntityHandle = characterEntityHandle;
		EntityHandle? characterEntityHandle2 = CharacterEntityHandle;
		if (characterEntityHandle2 != null && characterEntityHandle2.Valid)
		{
			CharacterInputComponent = ((Entity)CharacterEntityHandle.Entity).GetComponent<CharacterInputComponent>();
			CharacterActorComponent = ((Entity)CharacterEntityHandle.Entity).GetComponent<CharacterActorComponent>();
			CharacterGlideComponent = ((Entity)CharacterEntityHandle.Entity).GetComponent<CharacterGlideComponent>();
			CharacterAnimationComponent = ((Entity)CharacterEntityHandle.Entity).GetComponent<CharacterAnimationComponent>();
			CharacterTagComponent = ((Entity)CharacterEntityHandle.Entity).GetComponent<BaseTagComponent>();
			IsMecha = ((Entity)CharacterEntityHandle.Entity).GetComponent<CreatureDataComponent>()?.IsMecha() ?? false;
			CharacterJetFlightComponent = ((Entity)CharacterEntityHandle.Entity).GetComponent<CharacterJetFlightComponent>();
			CharacterFlowerFlyingComponent = ((Entity)CharacterEntityHandle.Entity).GetComponent<CharacterFlowerFlyingComponent>();
		}
	}

	public void SetVehicle(EntityHandle? vehicleEntityHandle)
	{
		VehicleEntityHandle = vehicleEntityHandle;
		EntityHandle? vehicleEntityHandle2 = VehicleEntityHandle;
		if (vehicleEntityHandle2 == null || !vehicleEntityHandle2.Valid)
		{
			VehicleActorComponent = null;
			VehicleTagComponent = null;
		}
		else
		{
			VehicleActorComponent = ((Entity)VehicleEntityHandle.Entity).GetComponent<VehicleActorComponent>();
			VehicleTagComponent = ((Entity)VehicleEntityHandle.Entity).GetComponent<VehicleTagComponent>();
		}
	}

	public void UpdateInputState(float deltaTime)
	{
		if (Camera.CameraZoneMode != EFightCameraZoneMode.None && BlockSet.Count <= 0)
		{
			Camera.TryGetCameraZoneInput(InputVector);
			if (IsHasPitchMovement())
			{
				PitchInputTime += deltaTime;
			}
			else
			{
				PitchInputTime = 0f;
			}
			double num3;
			double num4;
			(num3, num4) = CharacterInputComponent.GetCameraInput();
			if (!MathUtils.Instance.IsNearlyZero(num4, (double?)0.0001))
			{
				PitchRollbackTime = 0f;
			}
			else
			{
				PitchRollbackTime += deltaTime;
			}
			if (!MathUtils.Instance.IsNearlyZero(InputVector.Y, (double?)0.0001))
			{
				YawInputTime += deltaTime;
			}
			else
			{
				YawInputTime = 0f;
			}
			if (!MathUtils.Instance.IsNearlyZero(num3, (double?)0.0001))
			{
				YawRollbackTime = 0f;
			}
			else
			{
				YawRollbackTime += deltaTime;
			}
			if (!MathUtils.Instance.IsNearlyZero(InputVector.X, (double?)0.0001))
			{
				PitchMovementRollbackTime = 0f;
			}
			else
			{
				PitchMovementRollbackTime += deltaTime;
			}
			if (!MathUtils.Instance.IsNearlyZero(InputVector.Y, (double?)0.0001))
			{
				YawMovementRollbackTime = 0f;
			}
			else
			{
				YawMovementRollbackTime += deltaTime;
			}
			if (Camera.PlayerRotatorInGravity.Pitch > GetLargePitchStandByAngle())
			{
				StandByLargePitchAngle = 0f;
			}
			else
			{
				StandByLargePitchAngle += deltaTime;
			}
		}
	}

	public void UpdatePitchZone(float deltaTime)
	{
		if (!CheckValid() || !IsPitchZoneEnable())
		{
			return;
		}
		UpdatePitchZoneLimit();
		float pitch = Camera.PlayerRotatorInGravity.Pitch;
		if ((Camera.CameraZoneMode == EFightCameraZoneMode.Soar || Camera.CameraZoneMode == EFightCameraZoneMode.Flower) && !CharacterActorComponent.ActorVelocityProxy.IsNearlyZero(9.999999747378752E-05))
		{
			Vector actorVelocityProxy = CharacterActorComponent.ActorVelocityProxy;
			if (Camera.IsInNormalGravityMode())
			{
				MathUtils.Instance.LookRotationForwardFirst(actorVelocityProxy, Vector.UpVectorProxy, (object)TmpQuat);
				TmpQuat.Rotator(TmpRotator);
			}
			else
			{
				actorVelocityProxy.Rotation((IRotator)(object)TmpRotator);
				CameraUtility.GetRotatorInGravity(TmpRotator, TmpRotator);
			}
			pitch = TmpRotator.Pitch;
		}
		pitch += Camera.PitchBasis;
		float pitchInGravity = CameraUtility.GetPitchInGravity(Camera.DesiredCamera.ArmRotation);
		float deltaPitch = MathUtils.Instance.WrapAngle(pitch - pitchInGravity);
		float num;
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Flower)
		{
			num = GetTargetFlowerPitch(pitch, pitchInGravity, deltaPitch, deltaTime);
		}
		else
		{
			UpdateZonePitchState(deltaPitch, pitchInGravity);
			num = GetTargetPitch(pitch, pitchInGravity, deltaPitch, deltaTime);
		}
		CameraUtility.SetPitchInGravity(Camera.DesiredCamera.ArmRotation, num, Camera.DesiredCamera.ArmRotation);
	}

	private void UpdatePitchZoneLimit()
	{
		PitchSoftZoneMin = Camera.PitchSoftZoneMin;
		PitchSoftZoneMax = Camera.PitchSoftZoneMax;
		PitchDeadZoneMin = Camera.PitchDeadZoneMin;
		PitchDeadZoneMax = Camera.PitchDeadZoneMax;
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Motor)
		{
			PitchSoftZoneMin += Math.Max(0f, Camera.PlayerRotatorInGravity.Pitch);
		}
	}

	private void UpdateZonePitchState(float deltaPitch, float cameraPitch)
	{
		if (deltaPitch >= PitchSoftZoneMin && deltaPitch <= PitchSoftZoneMax && !UseMechaAirPassageRotation)
		{
			CameraPitchZoneState = ECameraZoneState.InSoftZone;
		}
		if (IsStandbyPitchEnable())
		{
			CameraPitchZoneState = ECameraZoneState.Standby;
		}
		else if (CharacterInputComponent.HasCameraInput() || BlockSet.Count > 0)
		{
			CameraPitchZoneState = ECameraZoneState.InDeadZone;
		}
		else if (IsSoftPitchEnable())
		{
			if (CameraPitchZoneState != ECameraZoneState.InSoftZone && IsDeadZoneTransitionToSoftZoneEnable())
			{
				CameraPitchZoneState = ECameraZoneState.DeadZoneTransitionToSoftZone;
			}
		}
		else if (IsPitchTransitionToForwardEnable())
		{
			CameraPitchZoneState = ECameraZoneState.TransitionToForward;
		}
		_ = EnableDebug;
	}

	private float GetTargetPitch(float actorPitch, float cameraPitch, float deltaPitch, float deltaTime)
	{
		if (CameraPitchZoneState == ECameraZoneState.Standby && IsStandByPitchFreeLook())
		{
			return cameraPitch;
		}
		float num = MathUtils.Instance.Lerp(Camera.PitchZoneSpeedMin, Camera.PitchZoneSpeedMax, MathUtils.Instance.Clamp(Math.Abs(deltaPitch) / PitchSoftZoneMax, 0f, 1f));
		float targetDeltaPitch = deltaTime * num;
		float num2 = cameraPitch;
		if (CameraPitchZoneState != ECameraZoneState.Standby && CameraPitchZoneState != ECameraZoneState.InDeadZone)
		{
			num2 = GetTargetPitchTransitionToForward(cameraPitch, actorPitch, targetDeltaPitch, deltaPitch);
			float num3 = MathUtils.Instance.WrapAngle(actorPitch - num2);
			if (num3 >= PitchSoftZoneMin && num3 <= PitchSoftZoneMax && !UseMechaAirPassageRotation)
			{
				CameraPitchZoneState = ECameraZoneState.InSoftZone;
			}
		}
		_ = EnableDebug;
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar || Camera.CameraZoneMode == EFightCameraZoneMode.Vehicle)
		{
			return ClampAxisAngle(CameraPitchZoneState == ECameraZoneState.InSoftZone, actorPitch, num2, PitchSoftZoneMin, PitchSoftZoneMax, PitchDeadZoneMin, PitchDeadZoneMax);
		}
		return ClampRelativePitchAngle(CameraPitchZoneState == ECameraZoneState.InSoftZone, num2, PitchSoftZoneMin, PitchSoftZoneMax, PitchDeadZoneMin, PitchDeadZoneMax);
	}

	public void UpdateYawZone(float deltaTime)
	{
		if (CheckValid() && IsYawZoneEnable())
		{
			UpdateYawZoneLimit();
			float num;
			if (Camera.CameraZoneMode == EFightCameraZoneMode.Flower)
			{
				num = GetTargetFlowerYaw(deltaTime);
			}
			else
			{
				UpdateZoneYawState();
				num = GetTargetYaw(deltaTime);
			}
			CameraUtility.SetYawInGravity(Camera.DesiredCamera.ArmRotation, num, Camera.DesiredCamera.ArmRotation);
		}
	}

	private void UpdateYawZoneLimit()
	{
		YawSoftZoneMin = Camera.YawSoftZoneMin;
		YawSoftZoneMax = Camera.YawSoftZoneMax;
		YawDeadZoneMin = Camera.YawDeadZoneMin;
		YawDeadZoneMax = Camera.YawDeadZoneMax;
	}

	private void UpdateZoneYawState()
	{
		float yaw = Camera.PlayerRotatorInGravity.Yaw;
		float yawInGravity = CameraUtility.GetYawInGravity(Camera.DesiredCamera.ArmRotation);
		float num = MathUtils.Instance.WrapAngle(yaw - yawInGravity);
		if (num >= YawSoftZoneMin && num <= YawSoftZoneMax && !UseMechaAirPassageRotation)
		{
			CameraYawZoneState = ECameraZoneState.InSoftZone;
		}
		if (IsStandbyYawEnable())
		{
			CameraYawZoneState = ECameraZoneState.Standby;
		}
		else if ((IsDeadYawEnable() && CharacterInputComponent.HasCameraInput()) || BlockSet.Count > 0)
		{
			CameraYawZoneState = ECameraZoneState.InDeadZone;
		}
		else if (IsSoftYawEnable())
		{
			if (CameraYawZoneState != ECameraZoneState.InSoftZone && IsDeadZoneTransitionToSoftZoneEnable())
			{
				CameraYawZoneState = ECameraZoneState.DeadZoneTransitionToSoftZone;
			}
		}
		else if (IsYawTransitionToForwardEnable())
		{
			if (UseMechaAirPassageRotation)
			{
				CameraYawZoneState = ECameraZoneState.TransitionToForward;
			}
			else if (CameraYawZoneState == ECameraZoneState.InSoftZone)
			{
				CameraYawZoneState = ECameraZoneState.TransitionToForwardWithSoftZone;
			}
			else if (CameraYawZoneState != ECameraZoneState.TransitionToForwardWithSoftZone)
			{
				CameraYawZoneState = ECameraZoneState.TransitionToForward;
			}
		}
		_ = EnableDebug;
	}

	private float GetTargetYaw(float deltaTime)
	{
		if (CameraYawZoneState == ECameraZoneState.Standby && IsStandByYawFreeLook())
		{
			return CameraUtility.GetYawInGravity(Camera.DesiredCamera.ArmRotation);
		}
		float yaw = Camera.PlayerRotatorInGravity.Yaw;
		float yawInGravity = CameraUtility.GetYawInGravity(Camera.DesiredCamera.ArmRotation);
		float num = MathUtils.Instance.WrapAngle(yaw - yawInGravity);
		float targetDeltaYaw = deltaTime * GetYawSpeed();
		float num2 = yawInGravity;
		if (CameraYawZoneState == ECameraZoneState.InSoftZone)
		{
			num2 = GetTargetYawInSoftZone(yawInGravity, targetDeltaYaw);
		}
		else if (CameraYawZoneState == ECameraZoneState.DeadZoneTransitionToSoftZone)
		{
			num2 = GetTargetYawDeadZoneTransitionToSoftZone(yawInGravity, targetDeltaYaw, num, num2);
			float num3 = (IsSoftYawAddAngle() ? YawSoftZoneMin : YawSoftZoneMax);
			float num4 = MathUtils.Instance.WrapAngle(yaw - num2);
			if ((num < 0f && num4 > num3) || (num > 0f && num4 < num3))
			{
				CameraYawZoneState = ECameraZoneState.InSoftZone;
			}
		}
		else if (CameraYawZoneState == ECameraZoneState.TransitionToForward || CameraYawZoneState == ECameraZoneState.TransitionToForwardWithSoftZone)
		{
			num2 = GetTargetYawTransitionToForward(yawInGravity, yaw, targetDeltaYaw, num);
			float num5 = MathUtils.Instance.WrapAngle(yaw - num2);
			if (num5 >= YawSoftZoneMin && num5 <= YawSoftZoneMax && !UseMechaAirPassageRotation)
			{
				CameraYawZoneState = ECameraZoneState.InSoftZone;
			}
		}
		_ = EnableDebug;
		num2 = ClampAxisAngle(CameraYawZoneState == ECameraZoneState.InSoftZone || CameraYawZoneState == ECameraZoneState.TransitionToForwardWithSoftZone, yaw, num2, YawSoftZoneMin, YawSoftZoneMax, YawDeadZoneMin, YawDeadZoneMax);
		_ = EnableDebug;
		return num2;
	}

	private float GetTargetYawInSoftZone(float cameraYaw, float targetDeltaYaw)
	{
		if ((Camera.CameraZoneMode == EFightCameraZoneMode.Motor || Camera.CameraZoneMode == EFightCameraZoneMode.Character) && IsEnableSoftYawAddAngle() && !MathUtils.Instance.IsNearlyZero(InputVector.Y, (double?)0.0001))
		{
			if (IsSoftYawAddAngle())
			{
				return MathUtils.Instance.WrapAngle(cameraYaw + targetDeltaYaw * Camera.YawSoftZoneSpeedRatio);
			}
			return MathUtils.Instance.WrapAngle(cameraYaw - targetDeltaYaw * Camera.YawSoftZoneSpeedRatio);
		}
		return MathUtils.Instance.WrapAngle(cameraYaw + ((!IsEnableSoftYawAddAngle()) ? 0f : (IsSoftYawAddAngle() ? targetDeltaYaw : (0f - targetDeltaYaw))));
	}

	private float GetTargetYawDeadZoneTransitionToSoftZone(float cameraYaw, float targetDeltaYaw, float deltaYaw, float targetYaw)
	{
		if (IsDeadYawTransitionToSoftYawAddAngle(deltaYaw))
		{
			return MathUtils.Instance.WrapAngle(cameraYaw + targetDeltaYaw * Camera.YawDeadZoneTransToSoftZoneSpeedRatio);
		}
		if (IsDeadYawTransitionToSoftYawMinusAngle(deltaYaw))
		{
			return MathUtils.Instance.WrapAngle(cameraYaw - targetDeltaYaw * Camera.YawDeadZoneTransToSoftZoneSpeedRatio);
		}
		return targetYaw;
	}

	private float GetTargetYawTransitionToForward(float cameraYaw, float actorYaw, float targetDeltaYaw, float deltaYaw)
	{
		if (deltaYaw < 0f)
		{
			float num = MathUtils.Instance.WrapAngle(cameraYaw - targetDeltaYaw * Camera.YawTransToForwardSpeedRatio);
			if (!(MathUtils.Instance.WrapAngle(actorYaw - num) > 0f))
			{
				return num;
			}
			return actorYaw;
		}
		float num2 = MathUtils.Instance.WrapAngle(cameraYaw + targetDeltaYaw * Camera.YawTransToForwardSpeedRatio);
		if (!(MathUtils.Instance.WrapAngle(actorYaw - num2) < 0f))
		{
			return num2;
		}
		return actorYaw;
	}

	private float GetTargetPitchTransitionToForward(float cameraPitch, float actorPitch, float targetDeltaPitch, float deltaPitch)
	{
		if (deltaPitch < 0f)
		{
			float num = MathUtils.Instance.WrapAngle(cameraPitch - targetDeltaPitch);
			if (!(MathUtils.Instance.WrapAngle(actorPitch - num) > 0f))
			{
				return num;
			}
			return actorPitch;
		}
		float num2 = MathUtils.Instance.WrapAngle(cameraPitch + targetDeltaPitch);
		if (!(MathUtils.Instance.WrapAngle(actorPitch - num2) < 0f))
		{
			return num2;
		}
		return actorPitch;
	}

	private float ClampAxisAngle(bool isInSoftZone, float actorAngle, float targetAngle, float softZoneMinAngle, float softZoneMaxAngle, float deadZoneMinAngle, float deadZoneMaxAngle)
	{
		float num = MathUtils.Instance.WrapAngle(actorAngle - targetAngle);
		float num2 = (isInSoftZone ? softZoneMinAngle : deadZoneMinAngle);
		float num3 = (isInSoftZone ? softZoneMaxAngle : deadZoneMaxAngle);
		if (num < num2)
		{
			return MathUtils.Instance.WrapAngle(actorAngle - num2);
		}
		if (num > num3)
		{
			return MathUtils.Instance.WrapAngle(actorAngle - num3);
		}
		return targetAngle;
	}

	private float ClampRelativePitchAngle(bool isInSoftZone, float targetPitch, float softZoneMinAngle, float softZoneMaxAngle, float deadZoneMinAngle, float deadZoneMaxAngle)
	{
		Rotator tmpRotator = TmpRotator;
		Vector tmpVector = TmpVector;
		CameraUtility.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, TmpRotator);
		tmpRotator.Pitch = targetPitch;
		tmpRotator.Vector(tmpVector);
		Rotator tmpRotator2 = TmpRotator1;
		tmpRotator2.DeepCopy(Camera.PlayerRotatorInGravity);
		tmpRotator2.Roll = 0f;
		tmpRotator2.Quaternion(TmpQuat);
		TmpQuat.UnRotateVector(tmpVector, tmpVector);
		tmpVector.Rotation((IRotator)(object)tmpRotator);
		tmpRotator.Pitch = ClampRelativeAxisAngle(isInSoftZone, tmpRotator.Pitch, softZoneMinAngle, softZoneMaxAngle, deadZoneMinAngle, deadZoneMaxAngle);
		tmpRotator.Vector(tmpVector);
		TmpQuat.RotateVector(tmpVector, tmpVector);
		tmpVector.Rotation((IRotator)(object)tmpRotator);
		return tmpRotator.Pitch;
	}

	private float ClampRelativeAxisAngle(bool isInSoftZone, float targetAngle, float softZoneMinAngle, float softZoneMaxAngle, float deadZoneMinAngle, float deadZoneMaxAngle)
	{
		float num = (isInSoftZone ? softZoneMinAngle : deadZoneMinAngle);
		float num2 = (isInSoftZone ? softZoneMaxAngle : deadZoneMaxAngle);
		if (targetAngle < 0f - num2)
		{
			return 0f - num2;
		}
		if (targetAngle > 0f - num)
		{
			return 0f - num;
		}
		return targetAngle;
	}

	private bool IsPitchZoneEnable()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.None)
		{
			return false;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Horizontal)
		{
			return false;
		}
		return true;
	}

	private bool IsYawZoneEnable()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.None)
		{
			return false;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Horizontal)
		{
			return false;
		}
		return true;
	}

	private bool IsStandbyYawEnable()
	{
		if (BlockSet.Count > 0)
		{
			return false;
		}
		bool flag = IsInCameraDrivenMove();
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar)
		{
			if (!((Camera.CharacterMoveEnterState == ECharMoveState.Soar || CharacterAnimationComponent.HasKuroRootMotion) | flag))
			{
				if (YawInputTime > 0f && YawRollbackTime > 0f)
				{
					return !IsYawRollback();
				}
				return false;
			}
			return true;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Vehicle)
		{
			if (YawInputTime > 0f && YawRollbackTime > 0f)
			{
				return !IsYawRollback();
			}
			return false;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Motor)
		{
			if (IsStandByLargePitchAngle() && !VehicleTagComponent.HasAnyTag((IEnumerable<int>)VehicleStandbyZone) && !(VehicleActorComponent.ActorVelocityProxy.Size() <= 5.0))
			{
				if (YawInputTime > 0f && YawRollbackTime > 0f)
				{
					return !IsYawRollback();
				}
				return false;
			}
			return true;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			bool flag2 = YawInputTime > 0f && YawRollbackTime > 0f && !IsYawRollback();
			if (UseMechaAirPassageRotation)
			{
				flag2 = YawRollbackTime > 0f && !IsYawRollback();
			}
			return (flag || !IsStandByLargePitchAngle() || CharacterTagComponent.HasAnyTag((IEnumerable<int>)CharacterStandbyZone)) | flag2;
		}
		return flag;
	}

	private bool IsInCameraDrivenMove()
	{
		bool flag = false;
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar)
		{
			flag |= CharacterInputComponent.IsInCameraDrivenAutoFlightMode();
		}
		if (IsMecha)
		{
			CharacterJetFlightComponent characterJetFlightComponent = CharacterJetFlightComponent;
			flag |= characterJetFlightComponent != null && ((EntityComponent)characterJetFlightComponent).Active && characterJetFlightComponent.IsOwnMode() && characterJetFlightComponent.IsInFocusMode();
		}
		return flag;
	}

	private bool IsStandbyPitchEnable()
	{
		if (BlockSet.Count > 0)
		{
			return false;
		}
		bool flag = IsInCameraDrivenMove();
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar)
		{
			if (!((Camera.CharacterMoveEnterState == ECharMoveState.Soar || CharacterAnimationComponent.HasKuroRootMotion) | flag))
			{
				if (PitchRollbackTime > 0f)
				{
					return !IsPitchRollback();
				}
				return false;
			}
			return true;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Vehicle)
		{
			if (PitchRollbackTime > 0f)
			{
				return !IsPitchRollback();
			}
			return false;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Motor)
		{
			if (IsStandByLargePitchAngle() && !VehicleTagComponent.HasAnyTag((IEnumerable<int>)VehicleStandbyZone) && !(VehicleActorComponent.ActorVelocityProxy.Size() <= 5.0))
			{
				if (PitchRollbackTime > 0f)
				{
					return !IsPitchRollback();
				}
				return false;
			}
			return true;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			if (!flag && IsStandByLargePitchAngle() && !CharacterTagComponent.HasAnyTag((IEnumerable<int>)CharacterStandbyZone))
			{
				if (PitchRollbackTime > 0f)
				{
					return !IsPitchRollback();
				}
				return false;
			}
			return true;
		}
		return flag;
	}

	private bool IsDeadYawEnable()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar)
		{
			return !IsInCameraDrivenMove();
		}
		return true;
	}

	private bool IsSoftYawEnable()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar || Camera.CameraZoneMode == EFightCameraZoneMode.Motor)
		{
			if (IsYawInputEnable())
			{
				return IsYawRollback();
			}
			return false;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			if (!UseMechaAirPassageRotation && IsYawInputEnable())
			{
				return IsYawRollback();
			}
			return false;
		}
		return false;
	}

	private bool IsSoftPitchEnable()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar)
		{
			if (!CharacterAnimationComponent.HasKuroRootMotion && IsPitchInputEnable())
			{
				return IsPitchRollback();
			}
			return false;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Motor)
		{
			if (IsPitchInputEnable())
			{
				return IsPitchRollback();
			}
			return false;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			if (!UseMechaAirPassageRotation && IsPitchInputEnable())
			{
				return IsPitchRollback();
			}
			return false;
		}
		return false;
	}

	private bool IsEnableSoftYawAddAngle()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar || Camera.CameraZoneMode == EFightCameraZoneMode.Motor || Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			return true;
		}
		return false;
	}

	private bool IsSoftYawAddAngle()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar)
		{
			return InputVector.Y < 0.0;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Motor || Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			return InputVector.Y > 0.0;
		}
		return false;
	}

	private bool IsDeadZoneTransitionToSoftZoneEnable()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar || Camera.CameraZoneMode == EFightCameraZoneMode.Motor || Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			return true;
		}
		return false;
	}

	private bool IsDeadYawTransitionToSoftYawAddAngle(float deltaYaw)
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar || Camera.CameraZoneMode == EFightCameraZoneMode.Motor || Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			if (InputVector.Y > 0.0)
			{
				return deltaYaw > 0f;
			}
			return false;
		}
		return false;
	}

	private bool IsDeadYawTransitionToSoftYawMinusAngle(float deltaYaw)
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar || Camera.CameraZoneMode == EFightCameraZoneMode.Motor || Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			if (InputVector.Y < 0.0)
			{
				return deltaYaw < 0f;
			}
			return false;
		}
		return false;
	}

	private bool IsYawTransitionToForwardEnable()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar || Camera.CameraZoneMode == EFightCameraZoneMode.Vehicle)
		{
			return IsYawRollback();
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Motor)
		{
			if (!IsYawRollback())
			{
				if (CameraYawZoneState == ECameraZoneState.InSoftZone)
				{
					return !MathUtils.Instance.IsNearlyZero(InputVector.Y, (double?)0.0001);
				}
				return false;
			}
			return true;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			if (UseMechaAirPassageRotation)
			{
				return IsYawRollback();
			}
			if (!IsYawRollback())
			{
				if (CameraYawZoneState == ECameraZoneState.InSoftZone)
				{
					return !MathUtils.Instance.IsNearlyZero(InputVector.Y, (double?)0.0001);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private bool IsPitchTransitionToForwardEnable()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Soar)
		{
			if (!CharacterAnimationComponent.HasKuroRootMotion)
			{
				return IsPitchRollback();
			}
			return true;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Vehicle)
		{
			return IsPitchRollback();
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Motor)
		{
			if (!IsPitchRollback())
			{
				if (CameraPitchZoneState == ECameraZoneState.InSoftZone)
				{
					return !MathUtils.Instance.IsNearlyZero(InputVector.X, (double?)0.0001);
				}
				return false;
			}
			return true;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			if (UseMechaAirPassageRotation)
			{
				return IsPitchRollback();
			}
			if (!IsPitchRollback())
			{
				if (CameraPitchZoneState == ECameraZoneState.InSoftZone)
				{
					return !MathUtils.Instance.IsNearlyZero(InputVector.X, (double?)0.0001);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private float GetYawSpeed()
	{
		float yaw = Camera.PlayerRotatorInGravity.Yaw;
		float yawInGravity = CameraUtility.GetYawInGravity(Camera.DesiredCamera.ArmRotation);
		float value = MathUtils.Instance.WrapAngle(yaw - yawInGravity);
		return MathUtils.Instance.Lerp(Camera.YawZoneSpeedMin, Camera.YawZoneSpeedMax, MathUtils.Instance.Clamp(Math.Abs(value) / YawDeadZoneMax, 0f, 1f));
	}

	private bool IsStandByPitchFreeLook()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Motor || Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			return false;
		}
		return true;
	}

	private bool IsStandByYawFreeLook()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Motor || Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			return false;
		}
		return true;
	}

	private bool CheckValid()
	{
		EntityHandle? characterEntityHandle = CharacterEntityHandle;
		if (characterEntityHandle == null || !characterEntityHandle.Valid)
		{
			return false;
		}
		CharacterInputComponent? characterInputComponent = CharacterInputComponent;
		if (characterInputComponent == null || !((EntityComponent)characterInputComponent).Valid)
		{
			return false;
		}
		CharacterActorComponent? characterActorComponent = CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			return false;
		}
		CharacterAnimationComponent? characterAnimationComponent = CharacterAnimationComponent;
		if (characterAnimationComponent == null || !((EntityComponent)characterAnimationComponent).Valid)
		{
			return false;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Flower)
		{
			return CheckFlowerValid();
		}
		CharacterGlideComponent? characterGlideComponent = CharacterGlideComponent;
		if ((characterGlideComponent == null || !((EntityComponent)characterGlideComponent).Valid) && !IsMecha)
		{
			return false;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Motor && !IsVehicleValid())
		{
			return false;
		}
		if (IsMecha)
		{
			CharacterJetFlightComponent? characterJetFlightComponent = CharacterJetFlightComponent;
			if (characterJetFlightComponent == null || !((EntityComponent)characterJetFlightComponent).Valid)
			{
				return false;
			}
		}
		return true;
	}

	private float GetLargePitchStandByAngle()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Motor)
		{
			return MotorStandByLargePitchAngle;
		}
		return 100f;
	}

	public float GetLargePitchStandByTime()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Motor)
		{
			return MotorStandByLargePitchTime;
		}
		return 0.5f;
	}

	public bool IsPitchRollback()
	{
		return PitchRollbackTime >= Camera.PitchRollbackEnableTime;
	}

	private bool IsPitchInputEnable()
	{
		return PitchInputTime >= Camera.PitchInputEnableTime;
	}

	private bool IsYawRollback()
	{
		return YawRollbackTime >= Camera.YawRollbackEnableTime;
	}

	public bool IsYawInputEnable()
	{
		return YawInputTime >= Camera.YawInputEnableTime;
	}

	private bool IsStandByLargePitchAngle()
	{
		return StandByLargePitchAngle >= GetLargePitchStandByTime();
	}

	private bool IsHasPitchMovement()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Flower)
		{
			return IsHasFlowerPitchMovement();
		}
		if (IsMecha)
		{
			return !InputVector.IsNearlyZero(9.999999747378752E-05);
		}
		CharacterGlideComponent? characterGlideComponent = CharacterGlideComponent;
		if (characterGlideComponent != null && ((EntityComponent)characterGlideComponent).Valid)
		{
			CharacterActorComponent? characterActorComponent = CharacterActorComponent;
			if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
			{
				if (!CharacterGlideComponent.SoarBoostOn)
				{
					return !InputVector.IsNearlyZero(9.999999747378752E-05);
				}
				return true;
			}
		}
		return false;
	}

	public bool IsHasPitchUpMovement()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Flower)
		{
			return IsHasFlowerPitchUpMovement();
		}
		if (IsMecha)
		{
			CharacterJetFlightComponent? characterJetFlightComponent = CharacterJetFlightComponent;
			if (characterJetFlightComponent != null && ((EntityComponent)characterJetFlightComponent).Active && !MathUtils.Instance.IsNearlyZero((double)CharacterJetFlightComponent.CurrentPitch, (double?)null))
			{
				return CharacterJetFlightComponent.CurrentPitch > 0f;
			}
			return false;
		}
		CharacterGlideComponent? characterGlideComponent = CharacterGlideComponent;
		if (characterGlideComponent == null || !((EntityComponent)characterGlideComponent).Valid)
		{
			return false;
		}
		return InputVector.X < 0.0;
	}

	public bool IsHasPitchHorizontalMovement()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Flower)
		{
			return IsHasFlowerPitchHorizontalMovement();
		}
		if (IsMecha)
		{
			CharacterJetFlightComponent? characterJetFlightComponent = CharacterJetFlightComponent;
			if (characterJetFlightComponent != null && ((EntityComponent)characterJetFlightComponent).Active)
			{
				return MathUtils.Instance.IsNearlyZero((double)CharacterJetFlightComponent.CurrentPitch, (double?)null);
			}
			return false;
		}
		CharacterGlideComponent? characterGlideComponent = CharacterGlideComponent;
		if (characterGlideComponent != null && ((EntityComponent)characterGlideComponent).Valid)
		{
			CharacterActorComponent? characterActorComponent = CharacterActorComponent;
			if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
			{
				return CharacterGlideComponent.SoarBalanceOn;
			}
		}
		return false;
	}

	public bool IsHasYawHorizontalMovement()
	{
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Motor && IsVehicleValid())
		{
			if (!MathUtils.Instance.IsNearlyZero(VehicleActorComponent.ActorVelocityProxy.Size(), (double?)5.0))
			{
				return !MathUtils.Instance.IsNearlyZero(InputVector.Y, (double?)0.0001);
			}
			return false;
		}
		if (Camera.CameraZoneMode == EFightCameraZoneMode.Character)
		{
			CharacterActorComponent? characterActorComponent = CharacterActorComponent;
			if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
			{
				MathUtils instance = MathUtils.Instance;
				Vector? safeActorVelocityProxy = CharacterActorComponent.SafeActorVelocityProxy;
				if (!instance.IsNearlyZero((safeActorVelocityProxy != null) ? safeActorVelocityProxy.Size() : 0.0, (double?)5.0))
				{
					return !MathUtils.Instance.IsNearlyZero(InputVector.Y, (double?)0.0001);
				}
				return false;
			}
		}
		return !MathUtils.Instance.IsNearlyZero(InputVector.Y, (double?)0.0001);
	}

	public void Lock(object control)
	{
		BlockSet.Add(control);
	}

	public void Unlock(object control)
	{
		BlockSet.Remove(control);
	}

	private bool IsVehicleValid()
	{
		return VehicleEntityHandle?.Valid ?? false;
	}

	[Conditional("DEBUG")]
	public void DebugDrawZone()
	{
	}

	[Conditional("DEBUG")]
	private void DebugDrawYawSoftZone(float leftAngle, float rightAngle, float playerPitch, float playerYaw, FLinearColor color)
	{
	}

	[Conditional("DEBUG")]
	private void DrawCamera()
	{
	}

	public void Clear()
	{
		Camera = null;
		CharacterEntityHandle = null;
		CharacterInputComponent = null;
		CharacterActorComponent = null;
		CharacterGlideComponent = null;
		CharacterJetFlightComponent = null;
		IsMecha = false;
		CharacterFlowerFlyingComponent = null;
		InputVector.Reset();
		YawInputTime = 0f;
		PitchInputTime = 0f;
		YawRollbackTime = 0f;
		PitchRollbackTime = 0f;
		YawMovementRollbackTime = 0f;
		PitchMovementRollbackTime = 0f;
		CharacterAnimationComponent = null;
		VehicleEntityHandle = null;
		VehicleActorComponent = null;
		VehicleTagComponent = null;
	}

	private bool CheckFlowerValid()
	{
		CharacterFlowerFlyingComponent? characterFlowerFlyingComponent = CharacterFlowerFlyingComponent;
		if (characterFlowerFlyingComponent != null && ((EntityComponent)characterFlowerFlyingComponent).Valid)
		{
			return CharacterFlowerFlyingComponent.FlowerFlyingExtension != null;
		}
		return false;
	}

	private float GetTargetFlowerPitch(float actorPitch, float cameraPitch, float deltaPitch, float deltaTime)
	{
		CameraPitchZoneState = GetFlowerPitchZoneState(deltaPitch);
		float num = MathUtils.Instance.Lerp(Camera.PitchZoneSpeedMin, Camera.PitchZoneSpeedMax, MathUtils.Instance.Clamp(Math.Abs(deltaPitch) / PitchSoftZoneMax, 0f, 1f));
		float targetDeltaPitch = deltaTime * num;
		float num2 = cameraPitch;
		if (CameraPitchZoneState != ECameraZoneState.Standby && CameraPitchZoneState != ECameraZoneState.InDeadZone)
		{
			num2 = GetTargetPitchTransitionToForward(cameraPitch, actorPitch, targetDeltaPitch, deltaPitch);
			CameraPitchZoneState = GetFlowerPitchZoneState(MathUtils.Instance.WrapAngle(actorPitch - num2));
		}
		_ = EnableDebug;
		return ClampAxisAngle(CameraPitchZoneState == ECameraZoneState.InSoftZone || CameraPitchZoneState == ECameraZoneState.TransitionToForwardWithSoftZone, actorPitch, num2, PitchSoftZoneMin, PitchSoftZoneMax, PitchDeadZoneMin, PitchDeadZoneMax);
	}

	private float GetTargetFlowerYaw(float deltaTime)
	{
		float yaw = Camera.PlayerRotatorInGravity.Yaw;
		float yawInGravity = CameraUtility.GetYawInGravity(Camera.DesiredCamera.ArmRotation);
		float deltaYaw = MathUtils.Instance.WrapAngle(yaw - yawInGravity);
		CameraYawZoneState = GetFlowerYawZoneState(deltaYaw);
		float targetDeltaYaw = deltaTime * GetFlowerYawSpeed(deltaYaw);
		float num = yawInGravity;
		if (CameraYawZoneState == ECameraZoneState.InSoftZone)
		{
			num = GetTargetFlowerYawInSoftZone(yawInGravity, targetDeltaYaw);
		}
		else if (CameraYawZoneState == ECameraZoneState.DeadZoneTransitionToSoftZone)
		{
			num = GetTargetFlowerYawDeadZoneTransitionToSoftZone(yawInGravity, targetDeltaYaw, deltaYaw);
			CameraYawZoneState = GetFlowerYawZoneState(MathUtils.Instance.WrapAngle(yaw - num));
		}
		else if (CameraYawZoneState == ECameraZoneState.TransitionToForwardWithSoftZone)
		{
			num = GetTargetYawTransitionToForward(yawInGravity, yaw, targetDeltaYaw, deltaYaw);
		}
		_ = EnableDebug;
		num = ClampAxisAngle(CameraYawZoneState == ECameraZoneState.InSoftZone || CameraYawZoneState == ECameraZoneState.TransitionToForwardWithSoftZone, yaw, num, YawSoftZoneMin, YawSoftZoneMax, YawDeadZoneMin, YawDeadZoneMax);
		_ = EnableDebug;
		return num;
	}

	private float GetTargetFlowerYawInSoftZone(float cameraYaw, float targetDeltaYaw)
	{
		if (MathUtils.Instance.IsNearlyZero(InputVector.Y, (double?)0.0001))
		{
			return cameraYaw;
		}
		float num = targetDeltaYaw * Camera.YawSoftZoneSpeedRatio;
		return MathUtils.Instance.WrapAngle(cameraYaw + ((InputVector.Y > 0.0) ? num : (0f - num)));
	}

	private float GetTargetFlowerYawDeadZoneTransitionToSoftZone(float cameraYaw, float targetDeltaYaw, float deltaYaw)
	{
		float num = MathUtils.Instance.WrapAngle(deltaYaw - YawSoftZoneMin);
		float num2 = MathUtils.Instance.WrapAngle(deltaYaw - YawSoftZoneMax);
		float num3 = ((Math.Abs(num) < Math.Abs(num2)) ? num : num2);
		float num4 = Math.Max(0f, targetDeltaYaw * Camera.YawDeadZoneTransToSoftZoneSpeedRatio);
		return MathUtils.Instance.WrapAngle(cameraYaw + MathUtils.Instance.Clamp(num3, 0f - num4, num4));
	}

	private float GetFlowerYawSpeed(float deltaYaw)
	{
		float val = ((CameraYawZoneState == ECameraZoneState.InSoftZone || CameraYawZoneState == ECameraZoneState.TransitionToForwardWithSoftZone) ? YawSoftZoneMax : YawDeadZoneMax);
		val = Math.Max(0.0001f, val);
		return MathUtils.Instance.Lerp(Camera.YawZoneSpeedMin, Camera.YawZoneSpeedMax, MathUtils.Instance.Clamp(Math.Abs(deltaYaw) / val, 0f, 1f));
	}

	private ECameraZoneState GetFlowerPitchZoneState(float deltaPitch)
	{
		float item = CharacterInputComponent.GetCameraInput().Item2;
		return GetFlowerZoneState(CameraPitchZoneState, deltaPitch, PitchSoftZoneMin, PitchSoftZoneMax, PitchRollbackTime, PitchMovementRollbackTime, Camera.PitchRollbackEnableTime, Camera.PitchRollbackEnableTime, !MathUtils.Instance.IsNearlyZero((double)item, (double?)0.0001));
	}

	private ECameraZoneState GetFlowerYawZoneState(float deltaYaw)
	{
		float item = CharacterInputComponent.GetCameraInput().Item1;
		return GetFlowerZoneState(CameraYawZoneState, deltaYaw, YawSoftZoneMin, YawSoftZoneMax, YawRollbackTime, YawMovementRollbackTime, Camera.YawRollbackEnableTime, Camera.YawSoftZoneRollbackEnableTime, !MathUtils.Instance.IsNearlyZero((double)item, (double?)0.0001));
	}

	private ECameraZoneState GetFlowerZoneState(ECameraZoneState currentState, float deltaAngle, float softZoneMin, float softZoneMax, float rollbackTime, float movementRollbackTime, float rollbackEnableTime, float movementRollbackEnableTime, bool hasCameraInput)
	{
		if (hasCameraInput || BlockSet.Count > 0)
		{
			return ECameraZoneState.InDeadZone;
		}
		if (rollbackTime < rollbackEnableTime)
		{
			return ECameraZoneState.Standby;
		}
		if (currentState != ECameraZoneState.InSoftZone && currentState != ECameraZoneState.TransitionToForwardWithSoftZone && ((double)deltaAngle < (double)softZoneMin - 0.0001 || (double)deltaAngle > (double)softZoneMax + 0.0001))
		{
			return ECameraZoneState.DeadZoneTransitionToSoftZone;
		}
		if (!(movementRollbackTime >= movementRollbackEnableTime))
		{
			return ECameraZoneState.InSoftZone;
		}
		return ECameraZoneState.TransitionToForwardWithSoftZone;
	}

	private bool IsHasFlowerPitchMovement()
	{
		return !MathUtils.Instance.IsNearlyZero(InputVector.X, (double?)0.0001);
	}

	private bool IsHasFlowerPitchUpMovement()
	{
		return InputVector.X > 0.0;
	}

	private bool IsHasFlowerPitchHorizontalMovement()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UKuroCustomMovementFlowerFlying? obj = CharacterFlowerFlyingComponent?.FlowerFlyingExtension;
		float value = ((obj != null) ? obj.GetDirectionInput().X : 0f);
		float value2 = ((obj != null) ? obj.GetCurrentPitch() : 0f);
		if (MathUtils.Instance.IsNearlyZero((double)Math.Abs(value), (double?)0.0010000000474974513))
		{
			return MathUtils.Instance.IsNearlyZero((double)Math.Abs(value2), (double?)0.0010000000474974513);
		}
		return false;
	}
}
