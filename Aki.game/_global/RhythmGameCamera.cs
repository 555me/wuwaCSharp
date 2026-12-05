using System;
using AkiClient.Game.Aki.Data.Gameplay.RhythmGame;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class RhythmGameCamera : ISpecialGameplayCamera
{
	private const float CameraInterpolationDuration = 1f;

	private ACameraActor? CameraActor;

	private ICameraInterpolationState? InterpolationState;

	private ICameraPhaseState? PhaseState;

	private IFreeCameraState? FreeState;

	private int LastConfigIndex = -1;

	private UKuroRhythmGameShipController? ShipController;

	public void OnInit(ACameraActor camera, CameraModelInstance cameraModel)
	{
		CameraActor = camera;
		ShipController = RhythmGameController.Instance.GetRhythmGameShipController();
		InitializeInterpolationState();
		UKuroGameBudgetAllocatorCSharpInterface.AddAssistantActor((AActor)(object)CameraActor);
		EventSystem.Instance.Add<RhythmGamePerformanceCameraConfig>(EEventName.OnRhythmGameStartPhase, OnRhythmGameStartPhase);
		EventSystem.Instance.Add<RhythmGamePerformanceCameraConfig>(EEventName.OnRhythmGameEndPhase, OnRhythmGameEndPhase);
		EventSystem.Instance.Add<bool>(EEventName.OnRhythmGameFreePhase, OnRhythmGameFreePhase);
	}

	private void InitializeInterpolationState()
	{
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		CameraInterpolationState interpolationState = new CameraInterpolationState
		{
			StartPos = Vector.Create(0.0, 0.0, 0.0),
			StartRot = Rotator.Create(0f, 0f, 0f),
			StartFov = 90f,
			TargetPos = Vector.Create(0.0, 0.0, 0.0),
			TargetRot = Rotator.Create(0f, 0f, 0f),
			TargetFov = 90f,
			CurrentPos = Vector.Create(0.0, 0.0, 0.0),
			CurrentRot = Rotator.Create(0f, 0f, 0f),
			CurrentFov = 90f,
			IsInterpolating = false,
			InterpolationDuration = 0.5f,
			ElapsedTime = 0f,
			PrevConfig = null
		};
		InterpolationState = interpolationState;
		CameraPhaseState phaseState = new CameraPhaseState
		{
			PhaseType = ECameraPhaseType.Normal,
			StartPos = Vector.Create(0.0, 0.0, 0.0),
			StartRot = Rotator.Create(0f, 0f, 0f),
			StartFov = 90f,
			TargetPos = Vector.Create(0.0, 0.0, 0.0),
			TargetRot = Rotator.Create(0f, 0f, 0f),
			TargetFov = 90f,
			Duration = 0f,
			ElapsedTime = 0f,
			PerformancePos = new FVectorDouble(),
			PerformanceRot = new FRotator(),
			PerformanceFov = 90f
		};
		PhaseState = phaseState;
	}

	private float LerpFloat(float start, float end, float alpha)
	{
		return start + (end - start) * alpha;
	}

	private void UpdateInterpolation(float deltaTime)
	{
		if (InterpolationState == null || !InterpolationState.IsInterpolating)
		{
			return;
		}
		InterpolationState.ElapsedTime += deltaTime;
		float num = Math.Min(InterpolationState.ElapsedTime / InterpolationState.InterpolationDuration, 1f);
		Vector.Lerp(InterpolationState.StartPos, InterpolationState.TargetPos, (double)num, InterpolationState.CurrentPos);
		Quat val = InterpolationState.StartRot.Quaternion((Quat)null);
		Quat val2 = InterpolationState.TargetRot.Quaternion((Quat)null);
		Quat val3 = Quat.Create(0.0, 0.0, 0.0, 1.0);
		Quat.Slerp(val, val2, num, val3);
		val3.Rotator(InterpolationState.CurrentRot);
		InterpolationState.CurrentFov = LerpFloat(InterpolationState.StartFov, InterpolationState.TargetFov, num);
		if (!(num >= 1f))
		{
			return;
		}
		InterpolationState.CurrentPos.DeepCopy(InterpolationState.TargetPos);
		InterpolationState.CurrentRot.DeepCopy(InterpolationState.TargetRot);
		InterpolationState.CurrentFov = InterpolationState.TargetFov;
		InterpolationState.IsInterpolating = false;
		IFreeCameraState? freeState = FreeState;
		if (freeState != null && freeState.IsExiting == true)
		{
			int curSpeedLevelConfigIndex = RhythmGameModel.Instance.CurSpeedLevelConfigIndex;
			LastConfigIndex = curSpeedLevelConfigIndex;
			RhythmGameSpeedLevelConfig currentSpeedLevelConfig = RhythmGameModel.Instance.GetCurrentSpeedLevelConfig();
			if ((UnrealScriptStructProxy)(object)currentSpeedLevelConfig != (UnrealScriptStructProxy)null)
			{
				RhythmGameController.Instance.SetShipSpeed(currentSpeedLevelConfig.Speed);
			}
			PhaseState.PhaseType = ECameraPhaseType.Normal;
			FreeState = null;
			InterpolationState.PrevConfig = null;
		}
	}

	private void UpdateTargetValues(Vector targetPos, Rotator targetRot, float targetFov)
	{
		if (InterpolationState != null)
		{
			InterpolationState.TargetPos.DeepCopy(targetPos);
			InterpolationState.TargetRot.DeepCopy(targetRot);
			InterpolationState.TargetFov = targetFov;
		}
	}

	private void StartInterpolation(Vector targetPos, Rotator targetRot, float targetFov, RhythmGameSpeedLevelConfig prevConfig, float duration = 0.5f)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (InterpolationState != null)
		{
			Vector startPos = InterpolationState.StartPos;
			FVector val = ((AActor)CameraActor).K2_GetActorLocation();
			startPos.FromUeVector(ref val);
			Rotator startRot = InterpolationState.StartRot;
			FRotator val2 = ((AActor)CameraActor).K2_GetActorRotation();
			startRot.FromUeRotator(ref val2);
			InterpolationState.StartFov = CameraActor.CameraComponent.FieldOfView;
			InterpolationState.CurrentPos.DeepCopy(InterpolationState.StartPos);
			InterpolationState.CurrentRot.DeepCopy(InterpolationState.StartRot);
			InterpolationState.CurrentFov = InterpolationState.StartFov;
			InterpolationState.PrevConfig = prevConfig;
			UpdateTargetValues(targetPos, targetRot, targetFov);
			InterpolationState.InterpolationDuration = duration;
			InterpolationState.ElapsedTime = 0f;
			InterpolationState.IsInterpolating = true;
		}
	}

	private void EnterStartPhase(FVectorDouble targetPos, FRotator targetRot, float targetFov, float duration)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (PhaseState == null || InterpolationState == null)
		{
			return;
		}
		PhaseState.PerformancePos = targetPos;
		PhaseState.PerformanceRot = targetRot;
		PhaseState.PerformanceFov = targetFov;
		Rotator shipRotation = Rotator.Create((IRotator)(object)ShipController.GetShipRotation());
		Vector shipLocation = Vector.Create((IVector)(object)ShipController.GetShipPosition());
		Vector val = Vector.Create();
		Rotator val2 = Rotator.Create();
		RhythmGameSpeedLevelConfig rhythmGameSpeedLevelConfig = new RhythmGameSpeedLevelConfig();
		rhythmGameSpeedLevelConfig.Pos = targetPos;
		rhythmGameSpeedLevelConfig.Rot = targetRot;
		rhythmGameSpeedLevelConfig.Fov = targetFov;
		CalculateCameraTransform(shipLocation, shipRotation, rhythmGameSpeedLevelConfig, val, val2);
		FHitResult val3 = new FHitResult();
		ACameraActor? cameraActor = CameraActor;
		FVectorDouble val4 = val.ToUeVector(false);
		((AActor)cameraActor).K2_SetActorLocationAndRotation(FVectorDouble.op_Implicit(ref val4), val2.ToUeRotator(), false, ref val3, false);
		CameraActor.CameraComponent.SetFieldOfView(targetFov);
		InterpolationState.CurrentPos.DeepCopy(val);
		InterpolationState.CurrentRot.DeepCopy(val2);
		InterpolationState.CurrentFov = targetFov;
		Vector val5 = Vector.Create();
		Rotator val6 = Rotator.Create();
		RhythmGameSpeedLevelConfig currentSpeedLevelConfig = RhythmGameModel.Instance.GetCurrentSpeedLevelConfig();
		if (!((UnrealScriptStructProxy)(object)currentSpeedLevelConfig == (UnrealScriptStructProxy)null))
		{
			LastConfigIndex = RhythmGameModel.Instance.CurSpeedLevelConfigIndex;
			float targetFov2 = CalculateCameraTransform(shipLocation, shipRotation, currentSpeedLevelConfig, val5, val6);
			PhaseState.StartPos.DeepCopy(val);
			PhaseState.StartRot.DeepCopy(val2);
			PhaseState.StartFov = targetFov;
			PhaseState.TargetPos.DeepCopy(val5);
			PhaseState.TargetRot.DeepCopy(val6);
			PhaseState.TargetFov = targetFov2;
			PhaseState.PhaseType = ECameraPhaseType.StartPhase;
			PhaseState.Duration = duration;
			PhaseState.ElapsedTime = 0f;
			if (InterpolationState != null)
			{
				InterpolationState.IsInterpolating = false;
			}
		}
	}

	private void EnterEndPhase(FVectorDouble targetPos, FRotator targetRot, float targetFov, float duration)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (PhaseState != null && InterpolationState != null)
		{
			PhaseState.PerformancePos = targetPos;
			PhaseState.PerformanceRot = targetRot;
			PhaseState.PerformanceFov = targetFov;
			Rotator shipRotation = Rotator.Create((IRotator)(object)ShipController.GetShipRotation());
			Vector shipLocation = Vector.Create((IVector)(object)ShipController.GetShipPosition());
			Vector val = Vector.Create();
			Rotator val2 = Rotator.Create();
			RhythmGameSpeedLevelConfig rhythmGameSpeedLevelConfig = new RhythmGameSpeedLevelConfig();
			rhythmGameSpeedLevelConfig.Pos = targetPos;
			rhythmGameSpeedLevelConfig.Rot = targetRot;
			rhythmGameSpeedLevelConfig.Fov = targetFov;
			CalculateCameraTransform(shipLocation, shipRotation, rhythmGameSpeedLevelConfig, val, val2);
			PhaseState.StartPos.DeepCopy(InterpolationState.CurrentPos);
			PhaseState.StartRot.DeepCopy(InterpolationState.CurrentRot);
			PhaseState.StartFov = InterpolationState.CurrentFov;
			PhaseState.TargetPos.DeepCopy(val);
			PhaseState.TargetRot.DeepCopy(val2);
			PhaseState.TargetFov = targetFov;
			PhaseState.PhaseType = ECameraPhaseType.EndPhase;
			PhaseState.Duration = duration;
			PhaseState.ElapsedTime = 0f;
			if (InterpolationState != null)
			{
				InterpolationState.IsInterpolating = false;
			}
		}
	}

	private void ExitPhase()
	{
		if (PhaseState != null)
		{
			PhaseState.PhaseType = ECameraPhaseType.Normal;
			PhaseState.ElapsedTime = 0f;
			LastConfigIndex = RhythmGameModel.Instance.CurSpeedLevelConfigIndex;
			EventSystem.Instance.Emit(EEventName.OnRhythmGameStartNormalPhase);
		}
	}

	private void UpdatePhase(float deltaTime)
	{
		if (PhaseState != null)
		{
			switch (PhaseState.PhaseType)
			{
			case ECameraPhaseType.Free:
				UpdateFreePhase(deltaTime);
				break;
			case ECameraPhaseType.StartPhase:
			case ECameraPhaseType.EndPhase:
				UpdatePerformancePhase(deltaTime);
				break;
			}
		}
	}

	private void UpdatePerformancePhase(float deltaTime)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (PhaseState == null)
		{
			return;
		}
		Rotator shipRotation = Rotator.Create((IRotator)(object)ShipController.GetShipRotation());
		Vector shipLocation = Vector.Create((IVector)(object)ShipController.GetShipPosition());
		Vector val = Vector.Create();
		Rotator val2 = Rotator.Create();
		RhythmGameSpeedLevelConfig rhythmGameSpeedLevelConfig = new RhythmGameSpeedLevelConfig();
		rhythmGameSpeedLevelConfig.Pos = PhaseState.PerformancePos;
		rhythmGameSpeedLevelConfig.Rot = PhaseState.PerformanceRot;
		rhythmGameSpeedLevelConfig.Fov = PhaseState.PerformanceFov;
		CalculateCameraTransform(shipLocation, shipRotation, rhythmGameSpeedLevelConfig, val, val2);
		Vector val3 = Vector.Create();
		Rotator val4 = Rotator.Create();
		RhythmGameSpeedLevelConfig currentSpeedLevelConfig = RhythmGameModel.Instance.GetCurrentSpeedLevelConfig();
		if ((UnrealScriptStructProxy)(object)currentSpeedLevelConfig == (UnrealScriptStructProxy)null)
		{
			return;
		}
		float num = CalculateCameraTransform(shipLocation, shipRotation, currentSpeedLevelConfig, val3, val4);
		if (PhaseState.PhaseType == ECameraPhaseType.StartPhase)
		{
			PhaseState.StartPos.DeepCopy(val);
			PhaseState.StartRot.DeepCopy(val2);
			PhaseState.StartFov = PhaseState.PerformanceFov;
			PhaseState.TargetPos.DeepCopy(val3);
			PhaseState.TargetRot.DeepCopy(val4);
			PhaseState.TargetFov = num;
		}
		else if (PhaseState.PhaseType == ECameraPhaseType.EndPhase)
		{
			PhaseState.StartPos.DeepCopy(val3);
			PhaseState.StartRot.DeepCopy(val4);
			PhaseState.StartFov = num;
			PhaseState.TargetPos.DeepCopy(val);
			PhaseState.TargetRot.DeepCopy(val2);
			PhaseState.TargetFov = PhaseState.PerformanceFov;
		}
		PhaseState.ElapsedTime += deltaTime;
		float num2 = Math.Min(PhaseState.ElapsedTime / PhaseState.Duration, 1f);
		Vector.Lerp(PhaseState.StartPos, PhaseState.TargetPos, (double)num2, InterpolationState.CurrentPos);
		Quat val5 = PhaseState.StartRot.Quaternion((Quat)null);
		Quat val6 = PhaseState.TargetRot.Quaternion((Quat)null);
		Quat val7 = Quat.Create(0.0, 0.0, 0.0, 1.0);
		Quat.Slerp(val5, val6, num2, val7);
		val7.Rotator(InterpolationState.CurrentRot);
		InterpolationState.CurrentFov = LerpFloat(PhaseState.StartFov, PhaseState.TargetFov, num2);
		if (num2 >= 1f)
		{
			if (PhaseState.PhaseType == ECameraPhaseType.StartPhase)
			{
				ExitPhase();
			}
			else if (PhaseState.PhaseType == ECameraPhaseType.EndPhase)
			{
				PhaseState.ElapsedTime = PhaseState.Duration;
			}
		}
	}

	private void EnterFreePhase(IFreeCameraConfig config, float? interpDuration = null)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (PhaseState != null && InterpolationState != null)
		{
			PhaseState.PhaseType = ECameraPhaseType.Free;
			FreeState = new FreeCameraState
			{
				Config = config,
				Timer = 0f,
				LastDirection = 1,
				IsInterpolating = false,
				InterpolationElapsedTime = 0f,
				StartDirection = 1,
				TargetDirection = 1
			};
			Rotator val = Rotator.Create((IRotator)(object)ShipController.GetShipRotation());
			Vector shipLocation = Vector.Create((IVector)(object)ShipController.GetShipPosition());
			RhythmGameSpeedLevelConfig rhythmGameSpeedLevelConfig = new RhythmGameSpeedLevelConfig();
			rhythmGameSpeedLevelConfig.Pos = config.Pos;
			rhythmGameSpeedLevelConfig.Rot = config.Rot;
			rhythmGameSpeedLevelConfig.Fov = config.Fov;
			Vector val2 = Vector.Create();
			Rotator val3 = Rotator.Create();
			CalculateCameraTransform(shipLocation, val, rhythmGameSpeedLevelConfig, val2, val3);
			Quat val4 = val.Quaternion((Quat)null);
			Vector val5 = Vector.Create(0.0, 1.0, 0.0);
			val4.RotateVector(val5, val5);
			Vector val6 = Vector.Create((IVector)(object)val2);
			Vector val7 = Vector.Create((IVector)(object)val5);
			val7.MultiplyEqual((double)config.Radius);
			val6.AdditionEqual(val7);
			Rotator val8 = Rotator.Create((IRotator)(object)val3);
			RhythmGameSpeedLevelConfig currentSpeedLevelConfig = RhythmGameModel.Instance.GetCurrentSpeedLevelConfig();
			if ((UnrealScriptStructProxy)(object)currentSpeedLevelConfig != (UnrealScriptStructProxy)null)
			{
				StartInterpolation(val6, val8, config.Fov, currentSpeedLevelConfig, interpDuration ?? 0.5f);
			}
			PhaseState.StartPos.DeepCopy(val6);
			PhaseState.StartRot.DeepCopy(val8);
			PhaseState.StartFov = config.Fov;
			PhaseState.TargetPos.DeepCopy(val6);
			PhaseState.TargetRot.DeepCopy(val8);
			PhaseState.TargetFov = config.Fov;
			PhaseState.Duration = 0f;
			PhaseState.ElapsedTime = 0f;
		}
	}

	private void ExitFreePhase(float interpDuration = 0.5f)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		ICameraPhaseState? phaseState = PhaseState;
		if (phaseState != null && phaseState.PhaseType == ECameraPhaseType.Free && PhaseState != null && InterpolationState != null)
		{
			FreeState.IsExiting = true;
			Vector val = Vector.Create();
			FVector val2 = ((AActor)CameraActor).K2_GetActorLocation();
			val.FromUeVector(ref val2);
			Vector val3 = Vector.Create((IVector)(object)ShipController.GetShipPosition());
			Quat val4 = Rotator.Create((IRotator)(object)ShipController.GetShipRotation()).Quaternion((Quat)null);
			Vector val5 = Vector.Create();
			val.Subtraction(val3, val5);
			FreeState.ExitRelativePos = Vector.Create();
			val4.UnRotateVector(val5, FreeState.ExitRelativePos);
			Quat val6 = Rotator.Create((IRotator)(object)((AActor)CameraActor).K2_GetActorRotation()).Quaternion((Quat)null);
			Quat val7 = Quat.Create(0.0, 0.0, 0.0, 1.0);
			val4.Inverse(val7);
			Quat val8 = Quat.Create(0.0, 0.0, 0.0, 1.0);
			val7.Multiply(val6, val8);
			FreeState.ExitRelativeRot = Rotator.Create();
			val8.Rotator(FreeState.ExitRelativeRot);
			int curSpeedLevelConfigIndex = RhythmGameModel.Instance.CurSpeedLevelConfigIndex;
			RhythmGameSpeedLevelConfig currentSpeedLevelConfig = RhythmGameModel.Instance.GetCurrentSpeedLevelConfig();
			FreeState.ExitFollowConfigIndex = curSpeedLevelConfigIndex;
			if ((UnrealScriptStructProxy)(object)currentSpeedLevelConfig != (UnrealScriptStructProxy)null)
			{
				Rotator shipRotation = Rotator.Create((IRotator)(object)ShipController.GetShipRotation());
				Vector shipLocation = Vector.Create((IVector)(object)ShipController.GetShipPosition());
				Vector val9 = Vector.Create();
				Rotator val10 = Rotator.Create();
				float targetFov = CalculateCameraTransform(shipLocation, shipRotation, currentSpeedLevelConfig, val9, val10);
				StartInterpolation(val9, val10, targetFov, currentSpeedLevelConfig, interpDuration);
				RhythmGameController.Instance.SetShipSpeed(currentSpeedLevelConfig.Speed);
			}
			LastConfigIndex = curSpeedLevelConfigIndex;
		}
	}

	private void UpdateFreePhase(float deltaTime)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		if (FreeState == null || InterpolationState == null)
		{
			return;
		}
		Rotator val = Rotator.Create((IRotator)(object)ShipController.GetShipRotation());
		Vector val2 = Vector.Create((IVector)(object)ShipController.GetShipPosition());
		if (InterpolationState.IsInterpolating)
		{
			if (FreeState.IsExiting == true)
			{
				int curSpeedLevelConfigIndex = RhythmGameModel.Instance.CurSpeedLevelConfigIndex;
				if (FreeState.ExitRelativePos != null && FreeState.ExitRelativeRot != null)
				{
					Vector val3 = Vector.Create();
					Quat val4 = val.Quaternion((Quat)null);
					val4.RotateVector(FreeState.ExitRelativePos, val3);
					Vector val5 = Vector.Create((IVector)(object)val2);
					val5.AdditionEqual(val3);
					InterpolationState.StartPos.DeepCopy(val5);
					Quat val6 = FreeState.ExitRelativeRot.Quaternion((Quat)null);
					Quat val7 = Quat.Create(0.0, 0.0, 0.0, 1.0);
					val4.Multiply(val6, val7);
					val7.Rotator(InterpolationState.StartRot);
				}
				RhythmGameSpeedLevelConfig currentSpeedLevelConfig = RhythmGameModel.Instance.GetCurrentSpeedLevelConfig();
				if ((UnrealScriptStructProxy)(object)currentSpeedLevelConfig != (UnrealScriptStructProxy)null)
				{
					if (FreeState.ExitFollowConfigIndex != curSpeedLevelConfigIndex)
					{
						FreeState.ExitFollowConfigIndex = curSpeedLevelConfigIndex;
						RhythmGameController.Instance.SetShipSpeed(currentSpeedLevelConfig.Speed);
						float interpolationDuration = Math.Max(0.01f, InterpolationState.InterpolationDuration - InterpolationState.ElapsedTime);
						InterpolationState.StartPos.DeepCopy(InterpolationState.CurrentPos);
						InterpolationState.StartRot.DeepCopy(InterpolationState.CurrentRot);
						InterpolationState.StartFov = InterpolationState.CurrentFov;
						InterpolationState.ElapsedTime = 0f;
						InterpolationState.InterpolationDuration = interpolationDuration;
						Vector val8 = Vector.Create();
						FVector val9 = ((AActor)CameraActor).K2_GetActorLocation();
						val8.FromUeVector(ref val9);
						Vector val10 = Vector.Create();
						val8.Subtraction(val2, val10);
						Quat val11 = val.Quaternion((Quat)null);
						FreeState.ExitRelativePos = Vector.Create();
						val11.UnRotateVector(val10, FreeState.ExitRelativePos);
						Quat val12 = Rotator.Create((IRotator)(object)((AActor)CameraActor).K2_GetActorRotation()).Quaternion((Quat)null);
						Quat val13 = Quat.Create(0.0, 0.0, 0.0, 1.0);
						val11.Inverse(val13);
						Quat val14 = Quat.Create(0.0, 0.0, 0.0, 1.0);
						val13.Multiply(val12, val14);
						FreeState.ExitRelativeRot = Rotator.Create();
						val14.Rotator(FreeState.ExitRelativeRot);
					}
					Vector val15 = Vector.Create();
					Rotator val16 = Rotator.Create();
					float targetFov = CalculateCameraTransform(val2, val, currentSpeedLevelConfig, val15, val16);
					UpdateTargetValues(val15, val16, targetFov);
				}
			}
			else
			{
				RhythmGameSpeedLevelConfig currentSpeedLevelConfig2 = RhythmGameModel.Instance.GetCurrentSpeedLevelConfig();
				if ((UnrealScriptStructProxy)(object)currentSpeedLevelConfig2 != (UnrealScriptStructProxy)null)
				{
					Vector val17 = Vector.Create();
					Rotator val18 = Rotator.Create();
					CalculateCameraTransform(val2, val, currentSpeedLevelConfig2, val17, val18);
					InterpolationState.StartPos.DeepCopy(val17);
					InterpolationState.StartRot.DeepCopy(val18);
				}
				RhythmGameSpeedLevelConfig rhythmGameSpeedLevelConfig = new RhythmGameSpeedLevelConfig();
				rhythmGameSpeedLevelConfig.Pos = FreeState.Config.Pos;
				rhythmGameSpeedLevelConfig.Rot = FreeState.Config.Rot;
				rhythmGameSpeedLevelConfig.Fov = FreeState.Config.Fov;
				Vector val19 = Vector.Create();
				Rotator val20 = Rotator.Create();
				CalculateCameraTransform(val2, val, rhythmGameSpeedLevelConfig, val19, val20);
				Quat val21 = val.Quaternion((Quat)null);
				Vector val22 = Vector.Create(0.0, 1.0, 0.0);
				val21.RotateVector(val22, val22);
				Vector val23 = Vector.Create((IVector)(object)val19);
				Vector val24 = Vector.Create((IVector)(object)val22);
				val24.MultiplyEqual((double)FreeState.Config.Radius);
				val23.AdditionEqual(val24);
				Rotator targetRot = Rotator.Create((IRotator)(object)val20);
				UpdateTargetValues(val23, targetRot, FreeState.Config.Fov);
			}
			return;
		}
		if (!FreeState.IsInterpolating)
		{
			FreeState.Timer += deltaTime;
			if (FreeState.Timer >= FreeState.Config.Interval)
			{
				FreeState.Timer = 0f;
				int num = -FreeState.LastDirection;
				FreeState.StartDirection = FreeState.LastDirection;
				FreeState.TargetDirection = num;
				FreeState.LastDirection = num;
				FreeState.IsInterpolating = true;
				FreeState.InterpolationElapsedTime = 0f;
			}
		}
		RhythmGameSpeedLevelConfig rhythmGameSpeedLevelConfig2 = new RhythmGameSpeedLevelConfig();
		rhythmGameSpeedLevelConfig2.Pos = FreeState.Config.Pos;
		rhythmGameSpeedLevelConfig2.Rot = FreeState.Config.Rot;
		rhythmGameSpeedLevelConfig2.Fov = FreeState.Config.Fov;
		Vector val25 = Vector.Create();
		Rotator val26 = Rotator.Create();
		CalculateCameraTransform(val2, val, rhythmGameSpeedLevelConfig2, val25, val26);
		Quat val27 = val.Quaternion((Quat)null);
		Vector val28 = Vector.Create(0.0, 1.0, 0.0);
		val27.RotateVector(val28, val28);
		Vector val29 = Vector.Create((IVector)(object)val25);
		Vector val30 = Vector.Create((IVector)(object)val28);
		val30.MultiplyEqual((double)((float)FreeState.StartDirection * FreeState.Config.Radius));
		val29.AdditionEqual(val30);
		Rotator val31 = Rotator.Create((IRotator)(object)val26);
		Vector val32 = Vector.Create((IVector)(object)val25);
		Vector val33 = Vector.Create((IVector)(object)val28);
		val33.MultiplyEqual((double)((float)FreeState.TargetDirection * FreeState.Config.Radius));
		val32.AdditionEqual(val33);
		Rotator val34 = Rotator.Create((IRotator)(object)val26);
		if (FreeState.IsInterpolating)
		{
			FreeState.InterpolationElapsedTime += deltaTime;
			float num2 = Math.Min(FreeState.InterpolationElapsedTime / FreeState.Config.InterpDuration, 1f);
			Vector.Lerp(val29, val32, (double)num2, InterpolationState.CurrentPos);
			Quat val35 = val31.Quaternion((Quat)null);
			Quat val36 = val34.Quaternion((Quat)null);
			Quat val37 = Quat.Create(0.0, 0.0, 0.0, 1.0);
			Quat.Slerp(val35, val36, num2, val37);
			val37.Rotator(InterpolationState.CurrentRot);
			InterpolationState.CurrentFov = LerpFloat(FreeState.Config.Fov, FreeState.Config.Fov, num2);
			if (num2 >= 1f)
			{
				FreeState.IsInterpolating = false;
				FreeState.InterpolationElapsedTime = 0f;
				FreeState.StartDirection = FreeState.TargetDirection;
			}
		}
		else
		{
			FreeState.StartDirection = FreeState.LastDirection;
			InterpolationState.CurrentPos.DeepCopy(val32);
			InterpolationState.CurrentRot.DeepCopy(val34);
			InterpolationState.CurrentFov = FreeState.Config.Fov;
		}
	}

	private float CalculateCameraTransform(Vector shipLocation, Rotator shipRotation, RhythmGameSpeedLevelConfig config, Vector outPos, Rotator outRot)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Quat val = shipRotation.Quaternion((Quat)null);
		Vector val2 = Vector.Create((IVector)(object)config.Pos);
		val.RotateVector(val2, val2);
		shipLocation.Addition(val2, outPos);
		Quat val3 = Rotator.Create((IRotator)(object)config.Rot).Quaternion((Quat)null);
		Quat val4 = Quat.Create(0.0, 0.0, 0.0, 1.0);
		val.Multiply(val3, val4);
		val4.Rotator(outRot);
		return config.Fov;
	}

	public void Update(float deltaTime)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected Obj, but got Unknown
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		if (RhythmGameController.Instance.GetIsPause())
		{
			return;
		}
		Rotator shipRotation = Rotator.Create((IRotator)(object)ShipController.GetShipRotation());
		Vector shipLocation = Vector.Create((IVector)(object)ShipController.GetShipPosition());
		RhythmGameSpeedLevelConfig currentSpeedLevelConfig = RhythmGameModel.Instance.GetCurrentSpeedLevelConfig();
		if ((UnrealScriptStructProxy)(object)currentSpeedLevelConfig == (UnrealScriptStructProxy)null || InterpolationState == null || PhaseState == null)
		{
			return;
		}
		ECameraPhaseType phaseType = PhaseState.PhaseType;
		if (PhaseState.PhaseType != ECameraPhaseType.Normal)
		{
			UpdatePhase(deltaTime);
			UpdateInterpolation(deltaTime);
		}
		if (PhaseState.PhaseType == ECameraPhaseType.Normal && phaseType == ECameraPhaseType.Normal)
		{
			Vector val = Vector.Create();
			Rotator val2 = Rotator.Create();
			float num = CalculateCameraTransform(shipLocation, shipRotation, currentSpeedLevelConfig, val, val2);
			int curSpeedLevelConfigIndex = RhythmGameModel.Instance.CurSpeedLevelConfigIndex;
			if (curSpeedLevelConfigIndex != LastConfigIndex)
			{
				RhythmGameSpeedLevelConfig speedLevelConfigByIndex = RhythmGameModel.Instance.GetSpeedLevelConfigByIndex(LastConfigIndex);
				LastConfigIndex = curSpeedLevelConfigIndex;
				if ((UnrealScriptStructProxy)(object)speedLevelConfigByIndex != (UnrealScriptStructProxy)null)
				{
					StartInterpolation(val, val2, num, speedLevelConfigByIndex, 1f);
				}
				RhythmGameController.Instance.SetShipSpeed(currentSpeedLevelConfig.Speed);
			}
			if (InterpolationState.IsInterpolating && (UnrealScriptStructProxy)(object)InterpolationState.PrevConfig != (UnrealScriptStructProxy)null)
			{
				Vector val3 = Vector.Create();
				Rotator val4 = Rotator.Create();
				CalculateCameraTransform(shipLocation, shipRotation, InterpolationState.PrevConfig, val3, val4);
				InterpolationState.StartPos.DeepCopy(val3);
				InterpolationState.StartRot.DeepCopy(val4);
				UpdateTargetValues(val, val2, num);
				UpdateInterpolation(deltaTime);
			}
			else if (!InterpolationState.IsInterpolating)
			{
				InterpolationState.CurrentPos.DeepCopy(val);
				InterpolationState.CurrentRot.DeepCopy(val2);
				InterpolationState.CurrentFov = num;
			}
		}
		FHitResult val5 = new FHitResult();
		ACameraActor? cameraActor = CameraActor;
		FVectorDouble val6 = InterpolationState.CurrentPos.ToUeVector(false);
		((AActor)cameraActor).K2_SetActorLocationAndRotation(FVectorDouble.op_Implicit(ref val6), InterpolationState.CurrentRot.ToUeRotator(), false, ref val5, false);
		CameraActor.CameraComponent.SetFieldOfView(InterpolationState.CurrentFov);
	}

	private void OnRhythmGameStartPhase(RhythmGamePerformanceCameraConfig config)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (config.Time > 0.02f)
		{
			EnterStartPhase(config.TargetLoc, config.TargetRot, config.Fov, config.Time);
		}
	}

	private void OnRhythmGameEndPhase(RhythmGamePerformanceCameraConfig config)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (config.Time > 0.02f)
		{
			EnterEndPhase(config.TargetLoc, config.TargetRot, config.Fov, config.Time);
		}
	}

	private void OnRhythmGameFreePhase(bool isEnter)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		RhythmGameFreeFlyCameraConfig freeFlyCameraConfig = RhythmGameModel.Instance.RhythmGameConfig.FreeFlyCameraConfig;
		RhythmGameSpeedLevelConfig currentSpeedLevelConfig = RhythmGameModel.Instance.GetCurrentSpeedLevelConfig();
		if (!((UnrealScriptStructProxy)(object)freeFlyCameraConfig == (UnrealScriptStructProxy)null) && !((UnrealScriptStructProxy)(object)currentSpeedLevelConfig == (UnrealScriptStructProxy)null))
		{
			FreeCameraConfig config = new FreeCameraConfig
			{
				Pos = freeFlyCameraConfig.TargetLoc,
				Rot = freeFlyCameraConfig.TargetRot,
				Fov = currentSpeedLevelConfig.Fov,
				Radius = freeFlyCameraConfig.Radius,
				Interval = freeFlyCameraConfig.ChangeInterval,
				InterpDuration = freeFlyCameraConfig.InterpDuration
			};
			if (isEnter)
			{
				EnterFreePhase(config, freeFlyCameraConfig.EnterTime);
			}
			else
			{
				ExitFreePhase(freeFlyCameraConfig.ExitTime);
			}
		}
	}

	public void OnDestroy()
	{
		if (CameraActor != null && ((UnrealObject)CameraActor).IsValid())
		{
			UKuroGameBudgetAllocatorCSharpInterface.RemoveAssistantActor((AActor)(object)CameraActor);
		}
		CameraActor = null;
		InterpolationState = null;
		FreeState = null;
		EventSystem.Instance.Remove<RhythmGamePerformanceCameraConfig>(EEventName.OnRhythmGameStartPhase, OnRhythmGameStartPhase);
		EventSystem.Instance.Remove<RhythmGamePerformanceCameraConfig>(EEventName.OnRhythmGameEndPhase, OnRhythmGameEndPhase);
		EventSystem.Instance.Remove<bool>(EEventName.OnRhythmGameFreePhase, OnRhythmGameFreePhase);
	}
}
