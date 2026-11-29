using System;
using System.Collections.Generic;
using System.Diagnostics;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Camera.DynamicCamera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public sealed class DynamicCamera : ISpecialGameplayCamera
{
	private CameraModelInstance? CameraModel;

	private ACameraActor? CameraActor;

	private CharacterInputComponent? InputComp;

	private readonly Vector FollowPosition = Vector.Create();

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly HashSet<string> AppliedEventIds = new HashSet<string>();

	private bool HasCameraCenterPosition;

	public const float PitchLimit = 89.9f;

	public CameraState LastCameraState = new CameraState();

	public CameraState CurrentCameraState = new CameraState();

	public CameraState DesiredCameraState = new CameraState();

	public CameraState CandidateCameraState = new CameraState();

	private readonly Rotator TmpConfigRotator = Rotator.Create();

	private float FadeDuration;

	private float FadeElapsedTime;

	private bool IsFading;

	private bool ResetAngleBase;

	private readonly List<ParameterTransition> TransitionConfigs = new List<ParameterTransition>();

	private readonly Rotator LastFadeRotation = Rotator.Create();

	private readonly Rotator DesiredFadeRotation = Rotator.Create();

	private readonly Vector CameraCenter = Vector.Create();

	private readonly Vector TmpArmCenter = Vector.Create();

	private readonly Vector TmpFollowInput = Vector.Create();

	private readonly Vector TmpRelativeVector = Vector.Create();

	private readonly Vector TmpNextRelativeVector = Vector.Create();

	private readonly Rotator TmpRotation = Rotator.Create();

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector TmpRotationAxis = Vector.Create();

	private float FollowIdleElapsed;

	private float FollowAngleReturnElapsed;

	private bool IsReturningFollowAngle;

	private readonly Rotator FollowAngleReturnStart = Rotator.Create();

	public const double ConfirmSampleTimes = 3.0;

	public const double SingleFrameSampleMaxTimeSec = 0.05;

	public const double ConfirmSampleMaxTimeSec = 0.02;

	private readonly Vector PredictionSearchOrigin = Vector.Create();

	private readonly Vector PredictionScratch1 = Vector.Create();

	private readonly Vector PredictionScratch2 = Vector.Create();

	private readonly Vector PredictionScratch3 = Vector.Create();

	private readonly Quat PredictionQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly List<PredictionSource> PredictionSources = new List<PredictionSource>();

	private readonly Dictionary<EntityHandle, PredictionSource> PredictionSourceCache = new Dictionary<EntityHandle, PredictionSource>();

	private readonly List<EntityHandle> PredictionCandidates = new List<EntityHandle>();

	private readonly Vector PredictionInputDirection = Vector.Create();

	private readonly Vector PredictionFacingVelocity = Vector.Create();

	private readonly Vector PredictionMotionPosition = Vector.Create();

	private readonly Vector PredictionRawVelocity = Vector.Create();

	private bool HasPredictionMotionPosition;

	private readonly PredictionSignalFilter InputFilter = new PredictionSignalFilter();

	private readonly PredictionSignalFilter VelocityFilter = new PredictionSignalFilter();

	private readonly Vector PredictionRouteOffset = Vector.Create();

	private readonly Vector PredictionRouteEndOffset = Vector.Create();

	private bool HasPredictionRoute;

	private bool HasPredictionRouteEndpoint;

	private RouteEdge? PredictionEndpointEdge;

	private int PredictionEndpointDirection = 1;

	private int PredictionEndpointCandidate;

	private double PredictionEndpointElapsed;

	private int PredictionEndpointSamples;

	private readonly Vector PredictionCenter = Vector.Create();

	private readonly Vector PredictionOffset = Vector.Create();

	private readonly Vector PredictionTarget = Vector.Create();

	private readonly Vector PredictionFocus = Vector.Create();

	private readonly Vector PredictionInputOffset = Vector.Create();

	private readonly Vector PredictionVelocityOffset = Vector.Create();

	public CameraRouteGraph? RouteGraph;

	private readonly List<BP_DynamicCameraRoute_C> TempRoutes = new List<BP_DynamicCameraRoute_C>();

	private readonly Dictionary<int, RoutePoint> TempPoints = new Dictionary<int, RoutePoint>();

	public const float RouteTeleportDistance = 1000f;

	public const float RouteRelocateDistance = 500f;

	private const float RouteDirectionPenalty = 80f;

	private const double RouteSwitchAdvantage = 20.0;

	private const double RouteSwitchConfirmSec = 0.2;

	private const double RouteSampleDeltaLimit = 0.05;

	private readonly List<RouteLocation> RouteSearch = new List<RouteLocation>();

	private double RouteSwitchElaspedSec;

	private RouteLocation? RouteSwitchCandidate;

	private readonly Dictionary<RouteEdge, RouteLocation> RouteLocations = new Dictionary<RouteEdge, RouteLocation>();

	private readonly Vector RouteMovement = Vector.Create();

	private readonly Vector LastRoutePlayerPosition = Vector.Create();

	private readonly Vector TmpFollowPosition = Vector.Create();

	public RoutePoint? CurrentConfigPoint;

	public TsBaseCharacter? FollowTarget { get; private set; }

	public bool IsReady
	{
		get
		{
			TsBaseCharacter? followTarget = FollowTarget;
			if (followTarget == null)
			{
				return false;
			}
			return ((UnrealObject)followTarget).IsValid();
		}
	}

	public OffsetPredictionConfig PredictionSettings { get; private set; } = new OffsetPredictionConfig();

	public RouteLocation? CurrentRouteLocation { get; set; }

	public DynamicCamera()
	{
		InitTransitionConfigs();
	}

	public void OnInit(ACameraActor camera, CameraModelInstance cameraModel)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		ResetFollowIdle();
		CameraActor = camera;
		CameraModel = cameraModel;
		FightCameraLogicComponent logicComponent = cameraModel.FightCamera.LogicComponent;
		Vector position = CurrentCameraState.Position;
		FVectorDouble val = ((AActor)logicComponent.CameraActor).D_K2_GetActorLocation();
		position.FromUeVector(ref val);
		CurrentCameraState.ArmLength = logicComponent.CurrentCamera.ArmLength;
		CurrentCameraState.Offset.DeepCopy(logicComponent.CurrentCamera.CameraOffset);
		TmpRotator.DeepCopy(logicComponent.CurrentCamera.ArmRotation);
		TmpRotator.Pitch = Math.Clamp(TmpRotator.Pitch, -89.9f, 89.9f);
		TmpRotator.Quaternion(CurrentCameraState.Rotation);
		CurrentCameraState.Fov = logicComponent.CurrentCamera.Fov;
		CurrentCameraState.PredictionBaseYaw = TmpRotator.Yaw;
		CurrentCameraState.PredictionBasePitch = TmpRotator.Pitch;
		CopyCamera(DesiredCameraState, CurrentCameraState);
		UpdateCameraActor();
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		SetCharacter(Global.BaseCharacter);
		ResetPrediction();
	}

	public void SetCharacter(TsBaseCharacter? character)
	{
		if (FollowTarget != character)
		{
			InputComp?.SetUseScreenRelativeMoveInput(value: false);
			FollowTarget = character;
			object inputComp;
			if (character == null)
			{
				inputComp = null;
			}
			else
			{
				Entity? entityNoBlueprint = character.GetEntityNoBlueprint();
				inputComp = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterInputComponent>() : null);
			}
			InputComp = (CharacterInputComponent?)inputComp;
			InputComp?.SetUseScreenRelativeMoveInput(value: true);
			HasCameraCenterPosition = false;
			ResetFollowIdle();
			ResetRouteLocation();
			ResetPrediction();
			PredictionSources.Clear();
			PredictionSourceCache.Clear();
			PredictionCandidates.Clear();
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		SetCharacter(CharacterController.Instance.GetActor(newEntity) as TsBaseCharacter);
	}

	public bool RegisterEvent(string eventId)
	{
		return AppliedEventIds.Add(eventId);
	}

	public void OnDestroy()
	{
		ResetFollowIdle();
		ResetPrediction();
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		SetCharacter(null);
		IsFading = false;
		AppliedEventIds.Clear();
		RouteGraph = null;
		ResetRouteLocation();
		CameraActor = null;
		CameraModel = null;
	}

	private void PreUpdate(float deltaTime)
	{
		UpdatePredictionMotion(deltaTime);
		UpdateRoute(deltaTime);
		UpdateFade(deltaTime);
		UpdateFollowPosition();
		if (!HasCameraCenterPosition)
		{
			CameraCenter.DeepCopy(FollowPosition);
			HasCameraCenterPosition = true;
		}
		UpdatePrediction(deltaTime);
	}

	public void Update(float deltaTime)
	{
		if (IsReady && !(deltaTime <= 0f))
		{
			PreUpdate(deltaTime);
			CopyCamera(CandidateCameraState, CurrentCameraState);
			UpdateFollowCamera(CandidateCameraState, CameraCenter, FollowPosition, PredictionCenter, deltaTime);
			SaveAndOutputCamera();
		}
	}

	private void UpdateFollowPosition()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Vector followPosition = FollowPosition;
		FVectorDouble val = ((USceneComponent)((ACharacter)FollowTarget).Mesh).D_GetSocketLocation(CurrentCameraState.SocketName);
		followPosition.FromUeVector(ref val);
	}

	private void SaveAndOutputCamera()
	{
		CopyCamera(CurrentCameraState, CandidateCameraState);
		if (!IsFading)
		{
			CopyCamera(DesiredCameraState, CurrentCameraState);
		}
		UpdateCameraActor();
	}

	private void UpdateCameraActor()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		CurrentCameraState.Rotation.Rotator(TmpRotator);
		((AActor)CameraActor).D_K2_SetActorLocationAndRotation(CurrentCameraState.Position.ToUeVector(false), TmpRotator.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
		UCameraComponent cameraComponent = CameraActor.CameraComponent;
		cameraComponent.SetFieldOfView(CurrentCameraState.Fov);
		cameraComponent.SetProjectionMode((ECameraProjectionMode)0);
	}

	public static void CopyCamera(CameraState target, CameraState source)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		target.SocketName = source.SocketName;
		target.Position.DeepCopy(source.Position);
		target.Offset.DeepCopy(source.Offset);
		target.Rotation.DeepCopy(source.Rotation);
		target.Fov = source.Fov;
		target.ArmLength = source.ArmLength;
		target.RotationFirst = source.RotationFirst;
		target.YawMin = source.YawMin;
		target.YawMax = source.YawMax;
		target.FollowYawSpeedMax = source.FollowYawSpeedMax;
		target.PitchMin = source.PitchMin;
		target.PitchMax = source.PitchMax;
		target.FollowPitchSpeedMax = source.FollowPitchSpeedMax;
		target.OverheadYawDisablePitchDeg = source.OverheadYawDisablePitchDeg;
		target.FollowIdleDelaySec = source.FollowIdleDelaySec;
		target.FollowAngleReturnSec = source.FollowAngleReturnSec;
		target.PredictionBaseYaw = source.PredictionBaseYaw;
		target.PredictionBasePitch = source.PredictionBasePitch;
		target.FollowAxisConfigs[0] = source.FollowAxisConfigs[0];
		target.FollowAxisConfigs[1] = source.FollowAxisConfigs[1];
		target.FollowAxisConfigs[2] = source.FollowAxisConfigs[2];
	}

	public bool SetFollowConfig(BP_DynamicCameraFollowConfig_C config)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)config).IsValid())
		{
			return false;
		}
		ResetFollowIdle();
		DesiredCameraState.SocketName = FNameUtil.GetDynamicFName(config.SocketName) ?? FName.NAME_None;
		DesiredCameraState.OverheadYawDisablePitchDeg = config.OverheadYawDisablePitchDeg;
		DesiredCameraState.RotationFirst = config.RotationFirstEnabled;
		DesiredCameraState.YawMin = config.YawCorrectionMin;
		DesiredCameraState.YawMax = config.YawCorrectionMax;
		DesiredCameraState.FollowYawSpeedMax = config.FollowYawSpeedMax;
		DesiredCameraState.PitchMin = config.PitchCorrectionMin;
		DesiredCameraState.PitchMax = config.PitchCorrectionMax;
		DesiredCameraState.FollowPitchSpeedMax = config.FollowPitchSpeedMax;
		FollowAxisConfig value = DesiredCameraState.FollowAxisConfigs[0];
		value.SetConfig(config.ForwardEdgeMin, config.ForwardEdgeMax, config.ForwardDeadZoneMin, config.ForwardDeadZoneMax, config.ForwardSpeed);
		FollowAxisConfig value2 = DesiredCameraState.FollowAxisConfigs[1];
		value2.SetConfig(config.RightEdgeMin, config.RightEdgeMax, config.RightDeadZoneMin, config.RightDeadZoneMax, config.RightSpeed);
		FollowAxisConfig value3 = DesiredCameraState.FollowAxisConfigs[2];
		value3.SetConfig(config.UpEdgeMin, config.UpEdgeMax, config.UpDeadZoneMin, config.UpDeadZoneMax, config.UpSpeed);
		DesiredCameraState.FollowAxisConfigs[0] = value;
		DesiredCameraState.FollowAxisConfigs[1] = value2;
		DesiredCameraState.FollowAxisConfigs[2] = value3;
		ApplyFollowConfig(DesiredCameraState);
		return true;
	}

	public void SetConfig(BP_DynamicCameraConfig_C config, bool immediate = false)
	{
		DesiredCameraState.FollowIdleDelaySec = (float.IsFinite(config.FollowIdleDelaySec) ? Math.Max(0f, config.FollowIdleDelaySec) : 0.5f);
		DesiredCameraState.FollowAngleReturnSec = (float.IsFinite(config.FollowAngleReturnSec) ? Math.Max(0f, config.FollowAngleReturnSec) : 0.5f);
		DesiredCameraState.Fov = config.Fov;
		DesiredCameraState.ArmLength = config.ArmLength;
		TmpConfigRotator.Set(Math.Clamp(config.PitchDeg, -89.9f, 89.9f), config.WorldYawDeg, config.RollDeg);
		TmpConfigRotator.Quaternion(DesiredCameraState.Rotation);
		DesiredCameraState.Offset.Set((double)config.CameraOffsetX, (double)config.CameraOffsetY, (double)config.CameraOffsetZ);
		ResetAngleBase = true;
		SetDefaultTransitions(config.FadeInTime, CurveUtils.CreateCurveByStruct(config.FadeCurve));
		TransitionConfigs[1].SetConfig(config.FovTransition);
		TransitionConfigs[2].SetConfig(config.ArmLengthTransition);
		TransitionConfigs[3].SetConfig(config.YawTransition);
		TransitionConfigs[4].SetConfig(config.PitchTransition);
		TransitionConfigs[5].SetConfig(config.RollTransition);
		TransitionConfigs[6].SetConfig(config.OffsetXTransition);
		TransitionConfigs[7].SetConfig(config.OffsetYTransition);
		TransitionConfigs[8].SetConfig(config.OffsetZTransition);
		StartFade(immediate);
	}

	public void SetShot(BP_DynamicCameraShot_C shot, bool immediate = false)
	{
		SetDefaultTransitions(shot.DurationSec, CurveUtils.CreateCurveByStruct(shot.FadeCurve));
		if (shot.OverrideFov)
		{
			DesiredCameraState.Fov = shot.Fov;
			TransitionConfigs[1].SetConfig(shot.FovTransition);
		}
		if (shot.OverrideArmLength)
		{
			DesiredCameraState.ArmLength = shot.ArmLength;
			TransitionConfigs[2].SetConfig(shot.ArmLengthTransition);
		}
		if (shot.OverrideCameraOffsetX)
		{
			DesiredCameraState.Offset.X = shot.CameraOffsetX;
			TransitionConfigs[6].SetConfig(shot.OffsetXTransition);
		}
		if (shot.OverrideCameraOffsetY)
		{
			DesiredCameraState.Offset.Y = shot.CameraOffsetY;
			TransitionConfigs[7].SetConfig(shot.OffsetYTransition);
		}
		if (shot.OverrideCameraOffsetZ)
		{
			DesiredCameraState.Offset.Z = shot.CameraOffsetZ;
			TransitionConfigs[8].SetConfig(shot.OffsetZTransition);
		}
		if (shot.OverrideWorldYawDeg || shot.OverridePitchDeg || shot.OverrideRollDeg)
		{
			DesiredCameraState.Rotation.Rotator(TmpConfigRotator);
			if (shot.OverrideWorldYawDeg)
			{
				TmpConfigRotator.Yaw = shot.WorldYawDeg;
				TransitionConfigs[3].SetConfig(shot.YawTransition);
			}
			if (shot.OverridePitchDeg)
			{
				TmpConfigRotator.Pitch = shot.PitchDeg;
				TransitionConfigs[4].SetConfig(shot.PitchTransition);
			}
			if (shot.OverrideRollDeg)
			{
				TmpConfigRotator.Roll = shot.RollDeg;
				TransitionConfigs[5].SetConfig(shot.RollTransition);
			}
			TmpConfigRotator.Pitch = Math.Clamp(TmpConfigRotator.Pitch, -89.9f, 89.9f);
			TmpConfigRotator.Quaternion(DesiredCameraState.Rotation);
			ResetAngleBase = true;
		}
		StartFade(immediate);
	}

	private void InitTransitionConfigs()
	{
		TransitionConfigs.Clear();
		for (int i = 0; i < 9; i++)
		{
			TransitionConfigs.Add(new ParameterTransition());
		}
	}

	private ParameterTransition GetTransition(TransitionChannel channel)
	{
		return TransitionConfigs[(int)channel];
	}

	private void SetDefaultTransitions(float duration, CurveBase curve)
	{
		foreach (ParameterTransition transitionConfig in TransitionConfigs)
		{
			transitionConfig.Duration = Math.Max(0f, duration);
			transitionConfig.Curve = curve;
			transitionConfig.UseAbsoluteValue = false;
			transitionConfig.AbsoluteCurve = null;
		}
	}

	private void StartFade(bool immediate = false)
	{
		ResetFollowIdle();
		CopyCamera(LastCameraState, CurrentCameraState);
		LastCameraState.Rotation.Rotator(LastFadeRotation);
		DesiredCameraState.Rotation.Rotator(DesiredFadeRotation);
		DesiredFadeRotation.Yaw = LastFadeRotation.Yaw + Rotator.NormalizeAxis(DesiredFadeRotation.Yaw - LastFadeRotation.Yaw);
		DesiredFadeRotation.Roll = LastFadeRotation.Roll + Rotator.NormalizeAxis(DesiredFadeRotation.Roll - LastFadeRotation.Roll);
		ParameterTransition transition = GetTransition(TransitionChannel.Fov);
		if (transition.UseAbsoluteValue)
		{
			UCurveFloat? absoluteCurve = transition.AbsoluteCurve;
			if (absoluteCurve != null && ((UnrealObject)absoluteCurve).IsValid())
			{
				DesiredCameraState.Fov = transition.GetAbsoluteEndValue();
			}
		}
		ParameterTransition transition2 = GetTransition(TransitionChannel.ArmLength);
		if (transition2.UseAbsoluteValue)
		{
			UCurveFloat? absoluteCurve2 = transition2.AbsoluteCurve;
			if (absoluteCurve2 != null && ((UnrealObject)absoluteCurve2).IsValid())
			{
				DesiredCameraState.ArmLength = transition2.GetAbsoluteEndValue();
			}
		}
		ParameterTransition transition3 = GetTransition(TransitionChannel.OffsetX);
		if (transition3.UseAbsoluteValue)
		{
			UCurveFloat? absoluteCurve3 = transition3.AbsoluteCurve;
			if (absoluteCurve3 != null && ((UnrealObject)absoluteCurve3).IsValid())
			{
				DesiredCameraState.Offset.X = transition3.GetAbsoluteEndValue();
			}
		}
		ParameterTransition transition4 = GetTransition(TransitionChannel.OffsetY);
		if (transition4.UseAbsoluteValue)
		{
			UCurveFloat? absoluteCurve4 = transition4.AbsoluteCurve;
			if (absoluteCurve4 != null && ((UnrealObject)absoluteCurve4).IsValid())
			{
				DesiredCameraState.Offset.Y = transition4.GetAbsoluteEndValue();
			}
		}
		ParameterTransition transition5 = GetTransition(TransitionChannel.OffsetZ);
		if (transition5.UseAbsoluteValue)
		{
			UCurveFloat? absoluteCurve5 = transition5.AbsoluteCurve;
			if (absoluteCurve5 != null && ((UnrealObject)absoluteCurve5).IsValid())
			{
				DesiredCameraState.Offset.Z = transition5.GetAbsoluteEndValue();
			}
		}
		ParameterTransition transition6 = GetTransition(TransitionChannel.Yaw);
		if (transition6.UseAbsoluteValue)
		{
			UCurveFloat? absoluteCurve6 = transition6.AbsoluteCurve;
			if (absoluteCurve6 != null && ((UnrealObject)absoluteCurve6).IsValid())
			{
				DesiredFadeRotation.Yaw = transition6.GetAbsoluteEndValue();
			}
		}
		ParameterTransition transition7 = GetTransition(TransitionChannel.Pitch);
		if (transition7.UseAbsoluteValue)
		{
			UCurveFloat? absoluteCurve7 = transition7.AbsoluteCurve;
			if (absoluteCurve7 != null && ((UnrealObject)absoluteCurve7).IsValid())
			{
				DesiredFadeRotation.Pitch = Math.Clamp(transition7.GetAbsoluteEndValue(), -89.9f, 89.9f);
			}
		}
		ParameterTransition transition8 = GetTransition(TransitionChannel.Roll);
		if (transition8.UseAbsoluteValue)
		{
			UCurveFloat? absoluteCurve8 = transition8.AbsoluteCurve;
			if (absoluteCurve8 != null && ((UnrealObject)absoluteCurve8).IsValid())
			{
				DesiredFadeRotation.Roll = transition8.GetAbsoluteEndValue();
			}
		}
		DesiredFadeRotation.Quaternion(DesiredCameraState.Rotation);
		FadeDuration = 0f;
		if (!immediate)
		{
			foreach (ParameterTransition transitionConfig in TransitionConfigs)
			{
				FadeDuration = Math.Max(FadeDuration, transitionConfig.Duration);
			}
		}
		FadeElapsedTime = 0f;
		IsFading = true;
		UpdateFade(0f);
	}

	private void UpdateFade(float deltaTime)
	{
		if (!IsFading)
		{
			return;
		}
		FadeElapsedTime += deltaTime;
		if (FadeElapsedTime >= FadeDuration)
		{
			IsFading = false;
			CopyCamera(CurrentCameraState, DesiredCameraState);
			if (ResetAngleBase)
			{
				CurrentCameraState.Rotation.Rotator(TmpConfigRotator);
				CurrentCameraState.PredictionBaseYaw = TmpConfigRotator.Yaw;
				CurrentCameraState.PredictionBasePitch = TmpConfigRotator.Pitch;
				ResetAngleBase = false;
			}
		}
		else
		{
			EvaluateFade(CurrentCameraState, FadeElapsedTime);
		}
	}

	private void EvaluateFade(CameraState result, float elapsedTime)
	{
		if (elapsedTime >= FadeDuration)
		{
			CopyCamera(result, DesiredCameraState);
			return;
		}
		result.Fov = GetTransition(TransitionChannel.Fov).GetValue(LastCameraState.Fov, DesiredCameraState.Fov, elapsedTime);
		result.ArmLength = GetTransition(TransitionChannel.ArmLength).GetValue(LastCameraState.ArmLength, DesiredCameraState.ArmLength, elapsedTime);
		result.Offset.X = GetTransition(TransitionChannel.OffsetX).GetValue((float)LastCameraState.Offset.X, (float)DesiredCameraState.Offset.X, elapsedTime);
		result.Offset.Y = GetTransition(TransitionChannel.OffsetY).GetValue((float)LastCameraState.Offset.Y, (float)DesiredCameraState.Offset.Y, elapsedTime);
		result.Offset.Z = GetTransition(TransitionChannel.OffsetZ).GetValue((float)LastCameraState.Offset.Z, (float)DesiredCameraState.Offset.Z, elapsedTime);
		TmpConfigRotator.Set(Math.Clamp(GetTransition(TransitionChannel.Pitch).GetValue(LastFadeRotation.Pitch, DesiredFadeRotation.Pitch, elapsedTime), -89.9f, 89.9f), GetTransition(TransitionChannel.Yaw).GetValue(LastFadeRotation.Yaw, DesiredFadeRotation.Yaw, elapsedTime), GetTransition(TransitionChannel.Roll).GetValue(LastFadeRotation.Roll, DesiredFadeRotation.Roll, elapsedTime));
		TmpConfigRotator.Quaternion(result.Rotation);
	}

	private void ApplyFollowConfig(CameraState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		CurrentCameraState.SocketName = state.SocketName;
		CurrentCameraState.RotationFirst = state.RotationFirst;
		CurrentCameraState.YawMin = state.YawMin;
		CurrentCameraState.YawMax = state.YawMax;
		CurrentCameraState.FollowYawSpeedMax = state.FollowYawSpeedMax;
		CurrentCameraState.PitchMin = state.PitchMin;
		CurrentCameraState.PitchMax = state.PitchMax;
		CurrentCameraState.FollowPitchSpeedMax = state.FollowPitchSpeedMax;
		CurrentCameraState.OverheadYawDisablePitchDeg = state.OverheadYawDisablePitchDeg;
		CurrentCameraState.FollowAxisConfigs[0] = state.FollowAxisConfigs[0];
		CurrentCameraState.FollowAxisConfigs[1] = state.FollowAxisConfigs[1];
		CurrentCameraState.FollowAxisConfigs[2] = state.FollowAxisConfigs[2];
	}

	[Conditional("DEBUG")]
	private void DrawDebug()
	{
	}

	private void ResetFollowIdle()
	{
		FollowIdleElapsed = 0f;
		FollowAngleReturnElapsed = 0f;
		IsReturningFollowAngle = false;
	}

	private bool UpdateIdleFollowRotation(CameraState camera, float deltaTime)
	{
		CharacterInputComponent? inputComp = InputComp;
		bool flag = inputComp != null && inputComp.TryGetManualWorldMoveDirection(TmpFollowInput) && !TmpFollowInput.IsNearlyZero(9.999999747378752E-05);
		if ((IsFading | flag) || !InputFilter.Value.IsNearlyZero(9.999999747378752E-05) || !VelocityFilter.Value.IsNearlyZero(9.999999747378752E-05) || deltaTime <= 0f)
		{
			ResetFollowIdle();
			return false;
		}
		FollowIdleElapsed = Math.Min(camera.FollowIdleDelaySec, FollowIdleElapsed + Math.Min(deltaTime, 0.05f));
		if (FollowIdleElapsed < camera.FollowIdleDelaySec)
		{
			return false;
		}
		if (!IsReturningFollowAngle)
		{
			camera.Rotation.Rotator(FollowAngleReturnStart);
			IsReturningFollowAngle = true;
		}
		else
		{
			FollowAngleReturnElapsed = Math.Min(camera.FollowAngleReturnSec, FollowAngleReturnElapsed + deltaTime);
		}
		float num = ((camera.FollowAngleReturnSec > 0f) ? (FollowAngleReturnElapsed / camera.FollowAngleReturnSec) : 1f);
		num = num * num * (3f - 2f * num);
		camera.Rotation.Rotator(TmpRotation);
		TmpRotation.Yaw = FollowAngleReturnStart.Yaw + Rotator.NormalizeAxis(camera.PredictionBaseYaw - FollowAngleReturnStart.Yaw) * num;
		TmpRotation.Pitch = MathUtils.Instance.Lerp(FollowAngleReturnStart.Pitch, camera.PredictionBasePitch, num);
		TmpRotation.Quaternion(camera.Rotation);
		return true;
	}

	private void UpdateFollowCamera(CameraState camera, Vector cameraCenter, Vector playerPosition, Vector anchorPrediction, float deltaTime)
	{
		bool returningToBase = UpdateIdleFollowRotation(camera, deltaTime);
		GetCameraArmOffset(camera, TmpArmCenter);
		cameraCenter.Addition(TmpArmCenter, camera.Position);
		UpdateFollowAxis(camera, anchorPrediction, deltaTime, returningToBase);
		GetCameraArmOffset(camera, TmpArmCenter);
		camera.Position.Subtraction(TmpArmCenter, cameraCenter);
	}

	private void UpdateFollowAxis(CameraState camera, Vector anchorPrediction, float deltaTime, bool returningToBase = false)
	{
		camera.Position.Subtraction(anchorPrediction, TmpRelativeVector);
		camera.Rotation.UnRotateVector(TmpRelativeVector, TmpRelativeVector);
		bool allowRotation = camera.RotationFirst && !IsFading && !returningToBase && deltaTime > 0f;
		UpdateRightAxis(camera, TmpRelativeVector, deltaTime, allowRotation);
		UpdateUpAxis(camera, TmpRelativeVector, deltaTime, allowRotation);
		UpdateForwardAxis(camera, TmpRelativeVector, deltaTime);
		for (int i = 0; i < 3; i++)
		{
			FollowAxisConfig followAxisConfig = camera.FollowAxisConfigs[i];
			double num = camera.Offset[i] - (double)((i == 0) ? camera.ArmLength : 0f);
			double value = TmpRelativeVector[i] - num;
			TmpRelativeVector[i] = num + Math.Clamp(value, followAxisConfig.EdgeMin, followAxisConfig.EdgeMax);
		}
		camera.Rotation.RotateVector(TmpRelativeVector, camera.Position);
		camera.Position.AdditionEqual(anchorPrediction);
	}

	private void GetCameraArmOffset(CameraState camera, Vector res)
	{
		res.Set(camera.Offset.X - (double)camera.ArmLength, camera.Offset.Y, camera.Offset.Z);
		camera.Rotation.RotateVector(res, res);
	}

	private void GetCameraLocalOffset(CameraState camera, Vector anchorPrediction, Vector res)
	{
		camera.Position.Subtraction(anchorPrediction, res);
		camera.Rotation.UnRotateVector(res, res);
		res.X -= camera.Offset.X - (double)camera.ArmLength;
		res.Y -= camera.Offset.Y;
		res.Z -= camera.Offset.Z;
	}

	private bool IsOverHeadYawDisabled(float basePitch, double threshold)
	{
		threshold = Math.Clamp(threshold, 0.0, 89.9000015258789);
		return (double)Math.Abs(basePitch) >= threshold;
	}

	private void UpdateRightAxis(CameraState camera, Vector relative, float deltaTime, bool allowRotation)
	{
		FollowAxisConfig config = camera.FollowAxisConfigs[1];
		float predictionBasePitch = camera.PredictionBasePitch;
		bool flag = false;
		allowRotation &= !IsOverHeadYawDisabled(predictionBasePitch, camera.OverheadYawDisablePitchDeg);
		if (allowRotation)
		{
			flag = RotateFollowYaw(camera, relative, config, deltaTime);
		}
		double error = relative.Y - camera.Offset.Y;
		float deltaTime2 = (flag ? 0f : deltaTime);
		double num = UpdateAxisFollow(error, config, deltaTime2);
		relative.Y = camera.Offset.Y + num;
	}

	private void UpdateUpAxis(CameraState camera, Vector relative, float deltaTime, bool allowRotation)
	{
		FollowAxisConfig config = camera.FollowAxisConfigs[2];
		bool flag = false;
		if (allowRotation)
		{
			flag = RotateFollowPitch(camera, relative, config, deltaTime);
		}
		double error = relative.Z - camera.Offset.Z;
		float deltaTime2 = (flag ? 0f : deltaTime);
		double num = UpdateAxisFollow(error, config, deltaTime2);
		relative.Z = camera.Offset.Z + num;
	}

	private void UpdateForwardAxis(CameraState camera, Vector relative, float deltaTime)
	{
		FollowAxisConfig config = camera.FollowAxisConfigs[0];
		double num = camera.Offset.X - (double)camera.ArmLength;
		double error = relative.X - num;
		double num2 = UpdateAxisFollow(error, config, deltaTime);
		relative.X = num + num2;
	}

	private bool RotateFollowYaw(CameraState camera, Vector relative, FollowAxisConfig config, float deltaTime)
	{
		double followYawSpeedMax = camera.FollowYawSpeedMax;
		double num = relative.Y - camera.Offset.Y;
		double num2 = Math.Clamp(num, config.DeadZoneMin, config.DeadZoneMax);
		double value = num - num2;
		if (Math.Abs(value) <= 0.0001 || followYawSpeedMax <= 0.0)
		{
			return false;
		}
		camera.Rotation.Rotator(TmpRotation);
		float predictionBaseYaw = camera.PredictionBaseYaw;
		float num3 = predictionBaseYaw + Rotator.NormalizeAxis(TmpRotation.Yaw - predictionBaseYaw);
		double num4 = (double)predictionBaseYaw + camera.YawMin;
		double num5 = (double)predictionBaseYaw + camera.YawMax;
		if (num4 > num5)
		{
			return false;
		}
		camera.Rotation.UnRotateVector(Vector.UpVectorProxy, TmpRotationAxis);
		double num6 = TmpRotationAxis.Y * TmpRotationAxis.DotProduct(relative);
		double cosine = relative.Y - num6;
		double sine = TmpRotationAxis.X * relative.Z - TmpRotationAxis.Z * relative.X;
		double boundaryRotation = GetBoundaryRotation(cosine, sine, camera.Offset.Y + num2 - num6, num4 - (double)num3, num5 - (double)num3);
		double num7 = Math.Clamp((double)num3 + boundaryRotation, num4, num5);
		double num8 = followYawSpeedMax * (double)deltaTime;
		double num9 = (double)num3 + Math.Clamp(num7 - (double)num3, 0.0 - num8, num8);
		if (Math.Abs(num9 - (double)num3) <= 0.0001)
		{
			return false;
		}
		TmpRotation.Yaw = (float)num9;
		TmpRotation.Quaternion(TmpQuat);
		camera.Rotation.RotateVector(relative, TmpNextRelativeVector);
		TmpQuat.UnRotateVector(TmpNextRelativeVector, TmpNextRelativeVector);
		double num10 = TmpNextRelativeVector.Y - camera.Offset.Y;
		double value2 = num10 - Math.Clamp(num10, config.DeadZoneMin, config.DeadZoneMax);
		if (Math.Abs(value2) >= Math.Abs(value) - 0.0001)
		{
			return false;
		}
		camera.Rotation.DeepCopy(TmpQuat);
		relative.DeepCopy(TmpNextRelativeVector);
		if (Math.Abs(value2) > 0.0001)
		{
			return Math.Abs(num7 - num9) > 0.0001;
		}
		return false;
	}

	private bool RotateFollowPitch(CameraState camera, Vector relative, FollowAxisConfig config, float deltaTime)
	{
		double followPitchSpeedMax = camera.FollowPitchSpeedMax;
		double num = relative.Z - camera.Offset.Z;
		double num2 = Math.Clamp(num, config.DeadZoneMin, config.DeadZoneMax);
		double value = num - num2;
		if (Math.Abs(value) <= 0.0001 || followPitchSpeedMax <= 0.0)
		{
			return false;
		}
		camera.Rotation.Rotator(TmpRotation);
		float predictionBasePitch = camera.PredictionBasePitch;
		float pitch = TmpRotation.Pitch;
		double num3 = Math.Clamp((double)predictionBasePitch + camera.PitchMin, -89.9000015258789, 89.9000015258789);
		double num4 = Math.Clamp((double)predictionBasePitch + camera.PitchMax, -89.9000015258789, 89.9000015258789);
		if (num3 > num4)
		{
			return false;
		}
		double num5 = (double)TmpRotation.Yaw * Math.PI / 180.0;
		TmpRotationAxis.Set(Math.Sin(num5), 0.0 - Math.Cos(num5), 0.0);
		camera.Rotation.UnRotateVector(TmpRotationAxis, TmpRotationAxis);
		double num6 = TmpRotationAxis.Z * TmpRotationAxis.DotProduct(relative);
		double cosine = relative.Z - num6;
		double sine = TmpRotationAxis.Y * relative.X - TmpRotationAxis.X * relative.Y;
		double boundaryRotation = GetBoundaryRotation(cosine, sine, camera.Offset.Z + num2 - num6, num3 - (double)pitch, num4 - (double)pitch);
		double num7 = Math.Clamp((double)pitch + boundaryRotation, num3, num4);
		double num8 = followPitchSpeedMax * (double)deltaTime;
		double num9 = (double)pitch + Math.Clamp(num7 - (double)pitch, 0.0 - num8, num8);
		if (Math.Abs(num9 - (double)pitch) <= 0.0001)
		{
			return false;
		}
		TmpRotation.Pitch = (float)num9;
		TmpRotation.Quaternion(TmpQuat);
		camera.Rotation.RotateVector(relative, TmpNextRelativeVector);
		TmpQuat.UnRotateVector(TmpNextRelativeVector, TmpNextRelativeVector);
		double num10 = TmpNextRelativeVector.Z - camera.Offset.Z;
		double value2 = num10 - Math.Clamp(num10, config.DeadZoneMin, config.DeadZoneMax);
		if (Math.Abs(value2) >= Math.Abs(value) - 0.0001)
		{
			return false;
		}
		camera.Rotation.DeepCopy(TmpQuat);
		relative.DeepCopy(TmpNextRelativeVector);
		if (Math.Abs(value2) > 0.0001)
		{
			return Math.Abs(num7 - num9) > 0.0001;
		}
		return false;
	}

	private double GetBoundaryRotation(double cosine, double sine, double target, double min, double max)
	{
		double num = Math.Sqrt(cosine * cosine + sine * sine);
		if (num <= 0.0001)
		{
			return 0.0;
		}
		double num2 = Math.Atan2(sine, cosine);
		double num3 = Math.Acos(Math.Clamp(target / num, -1.0, 1.0));
		double num4 = Rotator.NormalizeAxis((num2 - num3) * 180.0 / Math.PI);
		double num5 = Rotator.NormalizeAxis((num2 + num3) * 180.0 / Math.PI);
		if (!CanMove(num4))
		{
			if (!CanMove(num5))
			{
				return 0.0;
			}
			return num5;
		}
		if (!CanMove(num5))
		{
			return num4;
		}
		if (!(Math.Abs(num4) <= Math.Abs(num5)))
		{
			return num5;
		}
		return num4;
		bool CanMove(double delta)
		{
			if (!(delta > 0.0001))
			{
				if (delta < -0.0001)
				{
					return min < -0.0001;
				}
				return false;
			}
			return max > 0.0001;
		}
	}

	private double UpdateAxisFollow(double error, FollowAxisConfig config, float deltaTime)
	{
		error = Math.Clamp(error, config.EdgeMin, config.EdgeMax);
		if (MathUtils.Instance.IsNearlyEqual(config.EdgeMin, config.EdgeMax, (double?)null))
		{
			return error;
		}
		double num = Math.Clamp(error, config.DeadZoneMin, config.DeadZoneMax);
		double num2 = error - num;
		if (num2 == 0.0)
		{
			return error;
		}
		double x = Math.Min(Math.Abs(num2), config.Speed * (double)deltaTime);
		return Math.Clamp(error - Math.CopySign(x, num2), config.EdgeMin, config.EdgeMax);
	}

	public bool SetPredictionConfig(BP_DynamicCameraOffsetPrediction_C? config = null)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (config == null)
		{
			PredictionSettings = new OffsetPredictionConfig();
			return true;
		}
		if (!((UnrealObject)config).IsValid())
		{
			return false;
		}
		List<int> list = new List<int>();
		Enumerator<FGameplayTag> enumerator = config.PoiTags.GameplayTags.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				FGameplayTag current = enumerator.Current;
				if (GameplayTagDefine.EGameplayTagId.TryGetValue(((object)current.TagName/*cast due to constrained. prefix*/).ToString(), out var value))
				{
					list.Add(value);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		PredictionSettings = new OffsetPredictionConfig
		{
			PredictionSearchRangeCm = GetPredictionAxisLimit(config.PredictionSearchRangeCm),
			PoiTagIds = list,
			PredictionTimeSec = Math.Max(0.01, config.PredictionTimeSec),
			PredictionOffsetMaxForwardCm = GetPredictionAxisLimit(config.PredictionOffsetMaxForwardCm),
			PredictionOffsetMaxRightCm = GetPredictionAxisLimit(config.PredictionOffsetMaxRightCm),
			PredictionOffsetMaxUpCm = GetPredictionAxisLimit(config.PredictionOffsetMaxUpCm),
			PredictionResponseSec = Math.Max(0.001, config.PredictionResponseSec),
			MotionWeightScale = Math.Max(0f, config.MotionWeightScale),
			VelocityWeightScale = Math.Max(0f, config.VelocityWeightScale),
			InputPredictionDistanceCm = Math.Max(0f, config.InputPredictionDistanceCm),
			ThreatWeightScale = Math.Max(0f, config.ThreatWeightScale),
			PoiWeightScale = Math.Max(0f, config.PoiWeightScale),
			RouteWeightScale = Math.Max(0f, config.RouteWeightScale),
			FocusInfluence = Math.Clamp(config.FocusInfluence, 0f, 1f),
			MotionConfirmSec = Math.Max(0.02, config.MotionConfirmSec),
			RouteEndWeightScale = Math.Max(0f, config.RouteEndWeightScale)
		};
		return true;
	}

	private static double GetPredictionAxisLimit(double value)
	{
		if (!double.IsFinite(value))
		{
			return 0.0;
		}
		return Math.Max(0.0, value);
	}

	private void GetPredictionOffsetLimits(Vector limits)
	{
		limits.Set(GetPredictionAxisLimit(PredictionSettings.PredictionOffsetMaxForwardCm), GetPredictionAxisLimit(PredictionSettings.PredictionOffsetMaxRightCm), GetPredictionAxisLimit(PredictionSettings.PredictionOffsetMaxUpCm));
	}

	private void CapturePredictionSources()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		PredictionCandidates.Clear();
		double predictionSearchRangeCm = PredictionSettings.PredictionSearchRangeCm;
		TsBaseCharacter? followTarget = FollowTarget;
		if (followTarget == null || !((UnrealObject)followTarget).IsValid() || (!double.IsFinite(predictionSearchRangeCm) | (predictionSearchRangeCm <= 0.0)))
		{
			PredictionSources.Clear();
			PredictionSourceCache.Clear();
			return;
		}
		Vector predictionSearchOrigin = PredictionSearchOrigin;
		FVectorDouble val = ((AActor)FollowTarget).D_K2_GetActorLocation();
		predictionSearchOrigin.FromUeVector(ref val);
		CreatureModel.Instance.GetEntitiesInRangeWithLocation(PredictionSearchOrigin, (float)Math.Min(predictionSearchRangeCm, 3.4028234663852886E+38), (EEntityTypeQuery)511, PredictionCandidates);
		foreach (PredictionSource predictionSource2 in PredictionSources)
		{
			predictionSource2.Captured = false;
		}
		ECamp camp = FollowTarget.Camp;
		foreach (EntityHandle predictionCandidate in PredictionCandidates)
		{
			if (!predictionCandidate.Valid || !predictionCandidate.IsInit)
			{
				continue;
			}
			WorldEntity entity = predictionCandidate.Entity;
			CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
			BaseActorComponent component2 = ((Entity)entity).GetComponent<BaseActorComponent>();
			BaseTagComponent component3 = ((Entity)entity).GetComponent<BaseTagComponent>();
			if (component == null || component2 == null || component3 == null || (object)component2.Owner == FollowTarget)
			{
				continue;
			}
			Vector actorLocationProxy = component2.ActorLocationProxy;
			bool flag = PredictionSettings.PoiTagIds.Count != 0 && component3.HasAnyTag(PredictionSettings.PoiTagIds);
			CharacterActorComponent component4 = ((Entity)entity).GetComponent<CharacterActorComponent>();
			bool flag2 = ((Entity)entity).GetComponent<BaseDeathComponent>()?.IsDeadOrDying() ?? false;
			bool flag3 = component.IsMonster() && component4 != null && ((EntityComponent)component4).Valid && CampUtils.GetCampRelationship(camp, component4.Actor.Camp) == ERelation.Enemy && !flag2;
			if (flag || flag3)
			{
				if (!PredictionSourceCache.TryGetValue(predictionCandidate, out PredictionSource value))
				{
					value = new PredictionSource
					{
						Handle = predictionCandidate
					};
					PredictionSourceCache.Add(predictionCandidate, value);
					PredictionSources.Add(value);
				}
				value.Type = GetSourceType(flag3, flag);
				value.Captured = value.Type != EPredictionSourceType.None;
				value.Position.DeepCopy(actorLocationProxy);
			}
		}
		for (int num = PredictionSources.Count - 1; num >= 0; num--)
		{
			PredictionSource predictionSource = PredictionSources[num];
			if (!predictionSource.Captured)
			{
				PredictionSources.RemoveAt(num);
				PredictionSourceCache.Remove(predictionSource.Handle);
			}
		}
	}

	private EPredictionSourceType GetSourceType(bool isThreat, bool isPoi)
	{
		if (isPoi)
		{
			return EPredictionSourceType.Poi;
		}
		if (isThreat)
		{
			return EPredictionSourceType.Threat;
		}
		return EPredictionSourceType.None;
	}

	private void UpdatePredictionMotion(float deltaTime)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		Vector val = FollowTarget.CharacterActorComponent?.SafeActorVelocityProxy;
		PredictionRawVelocity.DeepCopy(val ?? Vector.ZeroVectorProxy);
		Vector predictionSearchOrigin = PredictionSearchOrigin;
		FVectorDouble val2 = ((AActor)FollowTarget).D_K2_GetActorLocation();
		predictionSearchOrigin.FromUeVector(ref val2);
		double num = (HasPredictionMotionPosition ? Vector.Dist(PredictionSearchOrigin, PredictionMotionPosition) : 0.0);
		double measuredSpeed = ((num > 1000.0) ? 0.0 : (num / (double)deltaTime));
		PredictionMotionPosition.DeepCopy(PredictionSearchOrigin);
		HasPredictionMotionPosition = true;
		CharacterInputComponent? inputComp = InputComp;
		bool valid = inputComp != null && inputComp.TryGetManualWorldMoveDirection(PredictionScratch1) && PredictionScratch1.Normalize(9.99999993922529E-09);
		InputFilter.Update(PredictionScratch1, valid, deltaTime, PredictionSettings.MotionConfirmSec);
		PredictionInputDirection.DeepCopy(InputFilter.Value);
		Vector predictionScratch = PredictionScratch1;
		val2 = ((AActor)FollowTarget).D_GetActorForwardVector();
		predictionScratch.FromUeVector(ref val2);
		UpdatePredictionVelocity(PredictionScratch1, measuredSpeed, deltaTime);
	}

	private void UpdatePredictionVelocity(Vector facing, double measuredSpeed, float deltaTime)
	{
		PredictionScratch2.DeepCopy(facing);
		bool flag = PredictionScratch2.Normalize(9.99999993922529E-09);
		if (!double.IsFinite(PredictionScratch2.SizeSquared()) || !flag)
		{
			PredictionScratch2.DeepCopy(PredictionInputDirection);
		}
		flag = PredictionScratch2.Normalize(9.99999993922529E-09);
		double num = PredictionRawVelocity.Size();
		bool flag2 = (num >= 10.0 && measuredSpeed >= 10.0) & flag;
		if (flag2)
		{
			PredictionScratch2.MultiplyEqual(Math.Min(num, measuredSpeed));
		}
		VelocityFilter.Update(PredictionScratch2, flag2, deltaTime, PredictionSettings.MotionConfirmSec);
		PredictionFacingVelocity.DeepCopy(VelocityFilter.Value);
	}

	private void CollectPredictionRouteFocus(Vector player)
	{
		PredictionRouteOffset.Set(0.0, 0.0, 0.0);
		HasPredictionRoute = false;
		RouteLocation currentRouteLocation = CurrentRouteLocation;
		if (currentRouteLocation != null)
		{
			currentRouteLocation.Position.Subtraction(player, PredictionRouteOffset);
			Vector predictionRouteOffset = PredictionRouteOffset;
			predictionRouteOffset.Z += FollowPosition.Z - currentRouteLocation.Position.Z;
			HasPredictionRoute = true;
		}
	}

	private void CollectPredictionRouteEndFocus(Vector player)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		PredictionRouteEndOffset.Set(0.0, 0.0, 0.0);
		HasPredictionRouteEndpoint = false;
		RouteLocation currentRouteLocation = CurrentRouteLocation;
		RouteEdge predictionEndpointEdge = PredictionEndpointEdge;
		if (currentRouteLocation != null && predictionEndpointEdge != null)
		{
			float num = ((PredictionEndpointDirection > 0) ? predictionEndpointEdge.Length : 0f);
			Vector predictionRouteEndOffset = PredictionRouteEndOffset;
			FVectorDouble val = predictionEndpointEdge.Spline.D_GetLocationAtDistanceAlongSpline(num, (ESplineCoordinateSpace)1);
			predictionRouteEndOffset.FromUeVector(ref val);
			PredictionRouteEndOffset.SubtractionEqual(player);
			Vector predictionRouteEndOffset2 = PredictionRouteEndOffset;
			predictionRouteEndOffset2.Z += FollowPosition.Z - currentRouteLocation.Position.Z;
			HasPredictionRouteEndpoint = true;
		}
	}

	private void ResetPredictionEndpointCandidate()
	{
		PredictionEndpointCandidate = 0;
		PredictionEndpointElapsed = 0.0;
		PredictionEndpointSamples = 0;
	}

	private int GetPredictionAlongDirection(Vector signal, Vector tangent)
	{
		PredictionScratch3.DeepCopy(signal);
		if (!PredictionScratch3.Normalize(9.99999993922529E-09))
		{
			return 0;
		}
		double num = PredictionScratch3.DotProduct(tangent);
		if (!(Math.Abs(num) > 0.35))
		{
			return 0;
		}
		if (!(num > 0.0))
		{
			return -1;
		}
		return 1;
	}

	private void UpdatePredictionEndpointDirection(float deltaTime)
	{
		RouteLocation currentRouteLocation = CurrentRouteLocation;
		if (currentRouteLocation == null)
		{
			return;
		}
		if (PredictionEndpointEdge != currentRouteLocation.Edge)
		{
			RouteEdge predictionEndpointEdge = PredictionEndpointEdge;
			RoutePoint routePoint;
			if (predictionEndpointEdge == null)
			{
				routePoint = null;
			}
			else
			{
				routePoint = ((PredictionEndpointDirection > 0) ? predictionEndpointEdge.EndPoint : predictionEndpointEdge.StartPoint);
			}
			PredictionEndpointEdge = currentRouteLocation.Edge;
			if (predictionEndpointEdge?.StartPoint != currentRouteLocation.Edge.StartPoint || predictionEndpointEdge?.EndPoint != currentRouteLocation.Edge.EndPoint)
			{
				if (predictionEndpointEdge?.StartPoint == currentRouteLocation.Edge.EndPoint && predictionEndpointEdge.EndPoint == currentRouteLocation.Edge.StartPoint)
				{
					PredictionEndpointDirection = -PredictionEndpointDirection;
				}
				else
				{
					PredictionEndpointDirection = ((routePoint == currentRouteLocation.Edge.StartPoint) ? 1 : ((routePoint == currentRouteLocation.Edge.EndPoint) ? (-1) : currentRouteLocation.Direction));
				}
			}
			ResetPredictionEndpointCandidate();
		}
		int predictionAlongDirection = GetPredictionAlongDirection(PredictionInputDirection, currentRouteLocation.Tangent);
		if (predictionAlongDirection == 0 || predictionAlongDirection == PredictionEndpointDirection || deltaTime <= 0f)
		{
			ResetPredictionEndpointCandidate();
			return;
		}
		if (PredictionEndpointCandidate != predictionAlongDirection)
		{
			ResetPredictionEndpointCandidate();
			PredictionEndpointCandidate = predictionAlongDirection;
		}
		PredictionEndpointElapsed += Math.Min(deltaTime, 0.05);
		PredictionEndpointSamples++;
		if ((double)PredictionEndpointSamples >= 3.0 && PredictionEndpointElapsed >= Math.Max(0.02, PredictionSettings.MotionConfirmSec))
		{
			PredictionEndpointDirection = predictionAlongDirection;
			ResetPredictionEndpointCandidate();
		}
	}

	private void ResetPrediction()
	{
		PredictionOffset.Clear();
		PredictionInputOffset.Clear();
		PredictionVelocityOffset.Clear();
		PredictionRouteOffset.Clear();
		PredictionRouteEndOffset.Clear();
		HasPredictionRoute = false;
		HasPredictionRouteEndpoint = false;
		InputFilter.Reset();
		VelocityFilter.Reset();
		PredictionEndpointEdge = null;
		PredictionEndpointDirection = 1;
		ResetPredictionEndpointCandidate();
		HasPredictionMotionPosition = false;
		PredictionTarget.Clear();
		PredictionInputDirection.Clear();
		PredictionFacingVelocity.Clear();
	}

	private void UpdatePrediction(float deltaTime)
	{
		UpdatePredictionEndpointDirection(deltaTime);
		CapturePredictionSources();
		GetPredictionFocus(FollowPosition, PredictionFocus, PredictionTarget);
		RespondPrediction(PredictionOffset, PredictionTarget, deltaTime, PredictionSettings.PredictionResponseSec);
		ClampPredictionOffset(PredictionOffset);
		FollowPosition.Addition(PredictionOffset, PredictionCenter);
	}

	private void GetPredictionFocus(Vector player, Vector focus, Vector target)
	{
		CollectPredictionFocus(player);
		AccumulatePredictionFocus(focus);
		ResolvePredictionFocus(player, focus, target);
	}

	private void CollectPredictionFocus(Vector player)
	{
		CollectPredictionInputFocus();
		CollectPredictionVelocityFocus();
		CollectPredictionRouteFocus(player);
		CollectPredictionRouteEndFocus(player);
		CollectPredictionSourceFocus(player);
	}

	private void CollectPredictionInputFocus()
	{
		PredictionInputOffset.Set(0.0, 0.0, 0.0);
		if (PredictionInputDirection.SizeSquared() > 0.0)
		{
			PredictionInputDirection.Multiply(PredictionSettings.InputPredictionDistanceCm, PredictionInputOffset);
		}
	}

	private void CollectPredictionVelocityFocus()
	{
		PredictionVelocityOffset.Set(0.0, 0.0, 0.0);
		if (PredictionFacingVelocity.SizeSquared() > 0.0)
		{
			PredictionFacingVelocity.Multiply(PredictionSettings.PredictionTimeSec, PredictionVelocityOffset);
		}
	}

	private void CollectPredictionSourceFocus(Vector player)
	{
		foreach (PredictionSource predictionSource in PredictionSources)
		{
			switch (predictionSource.Type)
			{
			case EPredictionSourceType.Poi:
				predictionSource.Position.Subtraction(player, predictionSource.FocusOffset);
				predictionSource.BaseWeight = PredictionSettings.PoiWeightScale;
				break;
			case EPredictionSourceType.Threat:
				predictionSource.Position.Subtraction(player, predictionSource.FocusOffset);
				predictionSource.BaseWeight = PredictionSettings.ThreatWeightScale;
				break;
			default:
				predictionSource.BaseWeight = 0.0;
				break;
			}
		}
	}

	private void AccumulatePredictionFocus(Vector focus)
	{
		focus.Set(0.0, 0.0, 0.0);
		OffsetPredictionConfig predictionSettings = PredictionSettings;
		if (PredictionInputDirection.SizeSquared() > 0.0)
		{
			AddPredictionFocus(PredictionInputOffset, predictionSettings.MotionWeightScale, focus);
		}
		if (PredictionFacingVelocity.SizeSquared() > 0.0)
		{
			AddPredictionFocus(PredictionVelocityOffset, predictionSettings.VelocityWeightScale, focus);
		}
		if (HasPredictionRoute)
		{
			AddPredictionFocus(PredictionRouteOffset, predictionSettings.RouteWeightScale, focus);
		}
		if (HasPredictionRouteEndpoint)
		{
			AddPredictionFocus(PredictionRouteEndOffset, predictionSettings.RouteEndWeightScale, focus);
		}
		foreach (PredictionSource predictionSource in PredictionSources)
		{
			AddPredictionFocus(predictionSource.FocusOffset, predictionSource.BaseWeight, focus);
		}
	}

	private void ResolvePredictionFocus(Vector player, Vector focus, Vector target)
	{
		focus.Multiply(Math.Clamp(PredictionSettings.FocusInfluence, 0.0, 1.0), target);
		ClampPredictionOffset(target);
		focus.AdditionEqual(player);
	}

	private static void AddPredictionFocus(Vector offset, double weight, Vector sum)
	{
		if (!(weight <= 0.0) && double.IsFinite(weight) && double.IsFinite(offset.SizeSquared()))
		{
			sum.X += offset.X * weight;
			sum.Y += offset.Y * weight;
			sum.Z += offset.Z * weight;
		}
	}

	private void RespondPrediction(Vector current, Vector target, double dt, double response)
	{
		double num = 1.0 - Math.Exp((0.0 - dt) / Math.Max(0.0001, response));
		Vector.Lerp(current, target, num, PredictionScratch1);
		if (MathUtils.Instance.IsNearlyZero(target.SizeSquared(), (double?)null) && MathUtils.Instance.IsNearlyZero(PredictionScratch1.SizeSquared(), (double?)null))
		{
			PredictionScratch1.Set(0.0, 0.0, 0.0);
		}
		current.DeepCopy(PredictionScratch1);
	}

	private void ClampPredictionOffset(Vector offset)
	{
		GetPredictionBoundsRotation(PredictionQuat);
		PredictionQuat.UnRotateVector(offset, PredictionScratch2);
		GetPredictionOffsetLimits(PredictionScratch1);
		double num = 1.0;
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			double num2 = PredictionScratch1[i];
			if (num2 == 0.0)
			{
				PredictionScratch2[i] = 0.0;
				flag = true;
				continue;
			}
			double num3 = Math.Abs(PredictionScratch2[i]);
			if (num3 > num2)
			{
				num = Math.Min(num, num2 / num3);
			}
		}
		if (flag)
		{
			PredictionQuat.RotateVector(PredictionScratch2, offset);
		}
		offset.MultiplyEqual(num);
	}

	private void GetPredictionBoundsRotation(Quat result)
	{
		Rotator val = Rotator.Create();
		CurrentCameraState.Rotation.Rotator(val);
		if (!IsFading)
		{
			val.Yaw = CurrentCameraState.PredictionBaseYaw;
			val.Pitch = CurrentCameraState.PredictionBasePitch;
		}
		val.Quaternion(result);
	}

	private CameraRouteGraph BuildRouteGraph(BP_DynamicCameraRoute_C entry)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		TempRoutes.Clear();
		TempPoints.Clear();
		CameraRouteGraph cameraRouteGraph = new CameraRouteGraph();
		if (!((UnrealObject)entry).IsValid())
		{
			return cameraRouteGraph;
		}
		Dictionary<BP_DynamicCameraRoute_C, int> dictionary = new Dictionary<BP_DynamicCameraRoute_C, int>();
		dictionary.Add(entry, 0);
		TempRoutes.Add(entry);
		for (int i = 0; i < TempRoutes.Count; i++)
		{
			BP_DynamicCameraRoute_C bP_DynamicCameraRoute_C = TempRoutes[i];
			Enumerator<BP_DynamicCameraRoute_C> enumerator = bP_DynamicCameraRoute_C.Last.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					BP_DynamicCameraRoute_C current = enumerator.Current;
					if (((UnrealObject)current).IsValid() && dictionary.TryAdd(current, TempRoutes.Count))
					{
						TempRoutes.Add(current);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			enumerator = bP_DynamicCameraRoute_C.Next.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					BP_DynamicCameraRoute_C current2 = enumerator.Current;
					if (((UnrealObject)current2).IsValid() && dictionary.TryAdd(current2, TempRoutes.Count))
					{
						TempRoutes.Add(current2);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		List<int> list = new List<int>();
		List<USplineComponent> list2 = new List<USplineComponent>();
		for (int j = 0; j < TempRoutes.Count; j++)
		{
			list.Add(j * 2);
			list.Add(j * 2 + 1);
			UActorComponent componentByClass = ((AActor)TempRoutes[j]).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USplineComponent.StaticClass()));
			USplineComponent val = (USplineComponent)(object)((componentByClass is USplineComponent) ? componentByClass : null);
			list2.Add((val != null && ((UnrealObject)val).IsValid() && val.GetNumberOfSplinePoints() >= 2 && val.GetSplineLength() > 0f) ? val : null);
		}
		for (int k = 0; k < TempRoutes.Count; k++)
		{
			BP_DynamicCameraRoute_C bP_DynamicCameraRoute_C2 = TempRoutes[k];
			Enumerator<BP_DynamicCameraRoute_C> enumerator = bP_DynamicCameraRoute_C2.Next.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					BP_DynamicCameraRoute_C current3 = enumerator.Current;
					if (((UnrealObject)current3).IsValid() && dictionary.TryGetValue(current3, out var value))
					{
						MergeParent(list, k * 2 + 1, value * 2);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			enumerator = bP_DynamicCameraRoute_C2.Last.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					BP_DynamicCameraRoute_C current4 = enumerator.Current;
					if (((UnrealObject)current4).IsValid() && dictionary.TryGetValue(current4, out var value2))
					{
						MergeParent(list, k * 2, value2 * 2 + 1);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			if (list2[k] == null && bP_DynamicCameraRoute_C2.Next.Num() == 0)
			{
				MergeParent(list, k * 2 + 1, k * 2);
			}
		}
		for (int l = 0; l < TempRoutes.Count; l++)
		{
			BP_DynamicCameraRoute_C bP_DynamicCameraRoute_C3 = TempRoutes[l];
			USplineComponent val2 = list2[l];
			RoutePoint point = GetPoint(list, l * 2, cameraRouteGraph);
			RoutePoint point2 = GetPoint(list, l * 2 + 1, cameraRouteGraph);
			point.IsStart |= bP_DynamicCameraRoute_C3.Last.Num() == 0;
			point2.IsEnd |= bP_DynamicCameraRoute_C3.Next.Num() == 0;
			if (IsRouteHasConfig(bP_DynamicCameraRoute_C3))
			{
				if (point.ConfigOwner == null)
				{
					point.ConfigOwner = bP_DynamicCameraRoute_C3;
				}
				else
				{
					BP_DynamicCameraRoute_C configOwner = point.ConfigOwner;
					if (IsRouteHasConfig(bP_DynamicCameraRoute_C3) && IsRouteHasConfig(configOwner))
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("Point", point.Id);
						buffer[1] = ("Routes", ((UnrealUObject)configOwner).GetPathName() + ", " + ((UnrealUObject)bP_DynamicCameraRoute_C3).GetPathName());
						instance.Error((ELogModule)28, (ELogAuthor)104, "[CameraRoute] 共享 Point 存在多个配置持有者，请检查配置是否合理，已忽略后续配置。", (ReadOnlySpan<(string, object)>)buffer);
					}
				}
			}
			if (val2 != null)
			{
				RouteEdge item = new RouteEdge
				{
					Id = cameraRouteGraph.Edges.Count,
					Length = val2.GetSplineLength(),
					ArrivalRatio = Math.Clamp(bP_DynamicCameraRoute_C3.ArrivalRatio, 0f, 1f),
					BoundaryHysteresis = Math.Max(0f, bP_DynamicCameraRoute_C3.BoundaryHysteresis),
					Spline = val2,
					StartPoint = point,
					EndPoint = point2
				};
				cameraRouteGraph.Edges.Add(item);
				point.Edges.Add(item);
				if (point != point2)
				{
					point2.Edges.Add(item);
				}
			}
		}
		return cameraRouteGraph;
	}

	private bool IsRouteHasConfig(BP_DynamicCameraRoute_C route)
	{
		BP_DynamicCameraFollowConfig_C? cameraFollowConfig = route.CameraFollowConfig;
		if (cameraFollowConfig == null || !((UnrealObject)cameraFollowConfig).IsValid())
		{
			BP_DynamicCameraConfig_C? cameraConfig = route.CameraConfig;
			if (cameraConfig == null || !((UnrealObject)cameraConfig).IsValid())
			{
				BP_DynamicCameraShot_C? cameraShot = route.CameraShot;
				if (cameraShot == null)
				{
					return false;
				}
				return ((UnrealObject)cameraShot).IsValid();
			}
		}
		return true;
	}

	private int FindParent(List<int> parents, int index)
	{
		if (parents[index] != index)
		{
			parents[index] = FindParent(parents, parents[index]);
		}
		return parents[index];
	}

	private void MergeParent(List<int> parents, int index1, int index2)
	{
		int num = FindParent(parents, index1);
		int num2 = FindParent(parents, index2);
		if (num != num2)
		{
			parents[num2] = num;
		}
	}

	private RoutePoint GetPoint(List<int> parents, int endPoint, CameraRouteGraph graph)
	{
		int key = FindParent(parents, endPoint);
		if (!TempPoints.TryGetValue(key, out RoutePoint value))
		{
			value = new RoutePoint
			{
				Id = graph.Points.Count
			};
			TempPoints.Add(key, value);
			graph.Points.Add(value);
		}
		return value;
	}

	private void ResetRouteLocation()
	{
		CurrentRouteLocation = null;
		RouteSwitchCandidate = null;
		RouteSwitchElaspedSec = 0.0;
		LastRoutePlayerPosition.Set(0.0, 0.0, 0.0);
		RouteMovement.Set(0.0, 0.0, 0.0);
		CurrentConfigPoint = null;
		foreach (RouteLocation value in RouteLocations.Values)
		{
			value.HasProjection = false;
		}
	}

	private void UpdateRoute(float deltaTime = 0f)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter? followTarget = FollowTarget;
		if (followTarget != null && ((UnrealObject)followTarget).IsValid())
		{
			RouteMovement.DeepCopy(InputFilter.Value);
			RouteMovement.Normalize(9.99999993922529E-09);
			Vector tmpFollowPosition = TmpFollowPosition;
			FVectorDouble val = ((AActor)FollowTarget).D_K2_GetActorLocation();
			tmpFollowPosition.DeepCopy(ref val);
			LocateRoute(TmpFollowPosition, deltaTime);
		}
	}

	private void LocateRoute(Vector position, float deltaTime = 0f)
	{
		CameraRouteGraph routeGraph = RouteGraph;
		if (routeGraph == null || routeGraph.Edges.Count == 0)
		{
			return;
		}
		bool flag = Vector.Distance(position, LastRoutePlayerPosition) > 1000.0 || CurrentRouteLocation == null;
		LastRoutePlayerPosition.DeepCopy(position);
		RouteSearch.Clear();
		if (!flag)
		{
			ProjectRoute(CurrentRouteLocation.Edge, position, totalSearch: false, null);
			flag = CurrentRouteLocation.Deviation > 500.0;
		}
		if (flag)
		{
			foreach (RouteEdge edge2 in routeGraph.Edges)
			{
				ProjectRoute(edge2, position, totalSearch: true, null);
				RouteSearch.Add(GetRouteLocation(edge2));
			}
		}
		else
		{
			RouteLocation currentRouteLocation = CurrentRouteLocation;
			RouteSearch.Add(currentRouteLocation);
			RouteEdge edge = CurrentRouteLocation.Edge;
			RoutePoint junction = ((currentRouteLocation.Direction > 0) ? edge.StartPoint : edge.EndPoint);
			RoutePoint junction2 = ((currentRouteLocation.Direction > 0) ? edge.EndPoint : edge.StartPoint);
			AddAdjacentEdges(junction, position);
			AddAdjacentEdges(junction2, position);
		}
		if (RouteSearch.Count == 0)
		{
			return;
		}
		RouteLocation routeLocation = (flag ? RouteSearch[0] : CurrentRouteLocation);
		foreach (RouteLocation item in RouteSearch)
		{
			if (item.Score < routeLocation.Score)
			{
				routeLocation = item;
			}
		}
		routeLocation = (CurrentRouteLocation = SelectContinuousRoute(routeLocation, flag, deltaTime));
		RoutePoint routeConfigPoint = GetRouteConfigPoint(routeLocation);
		ApplyRoutePoint(routeConfigPoint);
	}

	private void ProjectRoute(RouteEdge edge, Vector playerPosition, bool totalSearch, RoutePoint? junction)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		RouteLocation routeLocation = GetRouteLocation(edge);
		USplineComponent spline = edge.Spline;
		float num;
		FVectorDouble val;
		if (totalSearch)
		{
			val = playerPosition.ToUeVector(false);
			num = spline.D_FindInputKeyClosestToWorldLocationByPartition(ref val, 1000f);
		}
		else
		{
			float num2 = (routeLocation.HasProjection ? routeLocation.InputKey : ((float)((junction == edge.EndPoint) ? (spline.GetNumberOfSplinePoints() - 1) : 0)));
			int num3 = Math.Max(0, (int)Math.Floor(num2) - 1);
			int num4 = Math.Min(spline.GetNumberOfSplinePoints() - 1, (int)Math.Floor(num2) + 2);
			val = playerPosition.ToUeVector(false);
			num = spline.D_FindInputKeyClosestToWorldLocationInRange(ref val, num3, num4);
		}
		routeLocation.InputKey = num;
		routeLocation.Distance = spline.GetDistanceAlongSplineAtSplineInputKey(num);
		Vector position = routeLocation.Position;
		val = spline.D_GetLocationAtSplineInputKey(num, (ESplineCoordinateSpace)1);
		position.FromUeVector(ref val);
		Vector tangent = routeLocation.Tangent;
		val = spline.D_GetDirectionAtSplineInputKey(num, (ESplineCoordinateSpace)1);
		tangent.FromUeVector(ref val);
		routeLocation.Deviation = Vector.Distance(routeLocation.Position, playerPosition);
		routeLocation.HasProjection = true;
		bool flag = RouteMovement.SizeSquared() > 0.0;
		double num5 = (flag ? RouteMovement.DotProduct(routeLocation.Tangent) : 0.0);
		if (routeLocation == CurrentRouteLocation)
		{
			if (Math.Abs(num5) > 0.10000000149011612)
			{
				routeLocation.Direction = ((num5 > 0.0) ? 1 : (-1));
			}
		}
		else
		{
			routeLocation.Direction = ((junction != null) ? ((junction == edge.StartPoint) ? 1 : (-1)) : ((!(num5 < 0.0)) ? 1 : (-1)));
		}
		routeLocation.Score = routeLocation.Deviation + (flag ? ((1.0 - num5 * (double)routeLocation.Direction) * 80.0) : 0.0);
	}

	private RouteLocation GetRouteLocation(RouteEdge edge)
	{
		if (!RouteLocations.TryGetValue(edge, out RouteLocation value))
		{
			value = new RouteLocation
			{
				Edge = edge
			};
			RouteLocations.Add(edge, value);
		}
		return value;
	}

	private void AddAdjacentEdges(RoutePoint junction, Vector playerPosition)
	{
		foreach (RouteEdge edge in junction.Edges)
		{
			USplineComponent spline = edge.Spline;
			if (spline != null && ((UnrealObject)spline).IsValid() && !(edge.Length <= 0f))
			{
				RouteLocation routeLocation = GetRouteLocation(edge);
				if (!RouteSearch.Contains(routeLocation))
				{
					ProjectRoute(edge, playerPosition, totalSearch: true, junction);
					RouteSearch.Add(routeLocation);
				}
			}
		}
	}

	private RouteLocation SelectContinuousRoute(RouteLocation best, bool global, float deltaTime)
	{
		RouteLocation currentRouteLocation = CurrentRouteLocation;
		if (global || currentRouteLocation == null)
		{
			RouteSwitchCandidate = null;
			RouteSwitchElaspedSec = 0.0;
			return best;
		}
		if (best == currentRouteLocation || deltaTime <= 0f || currentRouteLocation.Deviation < best.Deviation + 20.0 || currentRouteLocation.Score < best.Score + 20.0)
		{
			RouteSwitchCandidate = null;
			RouteSwitchElaspedSec = 0.0;
			return currentRouteLocation;
		}
		if (RouteSwitchCandidate != best)
		{
			RouteSwitchCandidate = best;
			RouteSwitchElaspedSec = 0.0;
		}
		RouteSwitchElaspedSec += Math.Min(deltaTime, 0.05);
		if (RouteSwitchElaspedSec < 0.2)
		{
			return currentRouteLocation;
		}
		RouteSwitchCandidate = null;
		RouteSwitchElaspedSec = 0.0;
		return best;
	}

	private RoutePoint GetRouteConfigPoint(RouteLocation location)
	{
		RouteEdge edge = location.Edge;
		float arrivalRatio = edge.ArrivalRatio;
		if (CurrentConfigPoint == edge.EndPoint)
		{
			if (!(location.Ratio < edge.ReturnRatio))
			{
				return edge.EndPoint;
			}
			return edge.StartPoint;
		}
		if (!(location.Ratio >= arrivalRatio))
		{
			return edge.StartPoint;
		}
		return edge.EndPoint;
	}

	private void ApplyRoutePoint(RoutePoint point)
	{
		if (CurrentConfigPoint == point)
		{
			return;
		}
		CurrentConfigPoint = point;
		BP_DynamicCameraRoute_C configOwner = point.ConfigOwner;
		if (configOwner != null && ((UnrealObject)configOwner).IsValid())
		{
			BP_DynamicCameraFollowConfig_C? cameraFollowConfig = configOwner.CameraFollowConfig;
			if (cameraFollowConfig != null && ((UnrealObject)cameraFollowConfig).IsValid())
			{
				SetFollowConfig(configOwner.CameraFollowConfig);
			}
			BP_DynamicCameraConfig_C? cameraConfig = configOwner.CameraConfig;
			if (cameraConfig != null && ((UnrealObject)cameraConfig).IsValid())
			{
				SetConfig(configOwner.CameraConfig);
			}
			BP_DynamicCameraShot_C? cameraShot = configOwner.CameraShot;
			if (cameraShot != null && ((UnrealObject)cameraShot).IsValid())
			{
				SetShot(configOwner.CameraShot);
			}
		}
	}
}
