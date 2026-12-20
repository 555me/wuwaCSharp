using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public class MotorcycleAudioComponent : VehicleAudioComponent, IStaticVariableResetter
{
	private const int MATERIAL_ID_WAT = 6;

	private const int MATERIAL_ID_SHR = 14;

	private const double SPEED_TOLERANCE = 20.0;

	private const double ACC_CHANGE_TOLERANCE = 10.0;

	private const double STRENGTH_TOLERANCE = 5.0;

	private const float MS_TO_SECOND = 0.001f;

	private const float IN_AIR_MAX_DURATION = 10f;

	private const int LEAVE_MOTOR_TIME = 200;

	private const double HANG_CHANGE_SPEED_TOLERANCE = 25.0;

	private const int HANG_AUDIO_INTERVAL_TIME = 100;

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector MotorSpeedDirection = Vector.Create();

	private float FrontWheelHangG;

	private readonly Vector FrontWheelPulling = Vector.Create();

	private float RearWheelHangG;

	private readonly Vector RearWheelPulling = Vector.Create();

	private MotorcycleMoveComponent? MoveComp;

	private BaseTagComponent? TagComp;

	private MotorcycleWaterComponent? WaterComp;

	private readonly Dictionary<EMotorMoveAudioEvent, int> AudioEventHandleMap = new Dictionary<EMotorMoveAudioEvent, int>();

	private FHitResult? CacheHitResultInternal;

	private CharacterFootEffectComponent.EFootstepTexture LastTexture;

	private readonly Dictionary<EMotorMoveAudioEvent, string> AudioEventOverrideMap = new Dictionary<EMotorMoveAudioEvent, string>();

	private static Stat? StackStatInternal;

	private bool IsPlayerDriving;

	private bool HasEventListener;

	private float MotorStrength;

	private float MaxMotorStrength;

	private float LastMotorOnHitSpeed;

	private float LastMotorOnHitStrength;

	private float InAirDuration;

	private EMotorSubState LastMotorSubState = (EMotorSubState)6;

	private float LastMotorSpeed;

	private float LastEngineSpeed;

	private bool LastNitroInput;

	private bool LastNitroSprint;

	private double HangsAudioLastTime;

	private FHitResult CacheHitResult
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			if ((UnrealScriptStructProxy)(object)CacheHitResultInternal == (UnrealScriptStructProxy)null)
			{
				CacheHitResultInternal = new FHitResult();
			}
			return CacheHitResultInternal;
		}
		set
		{
			CacheHitResultInternal = value;
		}
	}

	private static Stat StackStat
	{
		get
		{
			if (StackStatInternal == null)
			{
				StackStatInternal = Stat.Create("MotorcycleAudioComponent.DetectFloorHandle", "", "");
			}
			return StackStatInternal;
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	static MotorcycleAudioComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		StackStatInternal = null;
	}

	protected override bool OnStart()
	{
		MoveComp = ((EntityComponent)this).Entity.GetComponent<MotorcycleMoveComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		WaterComp = ((EntityComponent)this).Entity.GetComponent<MotorcycleWaterComponent>();
		MotorcycleMoveComponent? moveComp = MoveComp;
		float? num;
		if (moveComp == null)
		{
			num = null;
		}
		else
		{
			UKuroVehicleMovementComponent? vehicleMovement = moveComp.VehicleMovement;
			num = ((vehicleMovement != null) ? new float?(vehicleMovement.MotorFrontWheelHang.GPerCm) : ((float?)null));
		}
		FrontWheelHangG = num ?? 0.07f;
		MotorcycleMoveComponent? moveComp2 = MoveComp;
		float? num2;
		if (moveComp2 == null)
		{
			num2 = null;
		}
		else
		{
			UKuroVehicleMovementComponent? vehicleMovement2 = moveComp2.VehicleMovement;
			num2 = ((vehicleMovement2 != null) ? new float?(vehicleMovement2.MotorBackWheelHang.GPerCm) : ((float?)null));
		}
		RearWheelHangG = num2 ?? 0.07f;
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (MoveComp != null && IsPlayerDriving)
		{
			int num = ((!(ActorComp.ActorVelocityProxy.DotProduct(ActorComp.ActorForwardProxy) < 0.0)) ? 1 : (-1));
			float speed = MoveComp.Speed * (float)num;
			UpdateMotorHangsAudio(delta);
			UpdateMotorWheelTexture();
			SetMotorAcceleration(delta, speed);
			SetMotorSpeed(delta, speed);
			SetMotorInAirDurationRtpc(delta);
		}
	}

	protected override bool OnEnd()
	{
		ChangeEventListener(remove: true);
		LeaveMotorClearAudio();
		IsPlayerDriving = false;
		return base.OnEnd();
	}

	protected override void OnVehicleBeenEntered(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsNpcPassenger())
		{
			GameAudioModel instance = GameAudioModel.Instance;
			if (instance != null && instance.CheckMotorState())
			{
				GameAudioModel.Instance?.PlayMotorPlotAudio((EGondolaVoiceTriggeredType)5);
			}
		}
		if (info.IsRolePassenger(control: true))
		{
			IsPlayerDriving = true;
			ChangeMoveAudioEvent(EMotorMoveAudioEvent.MotorEngine);
			ChangeEventListener();
			MotorStrength = FormationAttributeController.Instance.GetValue(EFormationAttributeId.MotorcycleStrength);
			MaxMotorStrength = FormationAttributeController.Instance.GetMax(EFormationAttributeId.MotorcycleStrength);
			SetMotorStrengthRtpc(MotorStrength, MaxMotorStrength);
		}
	}

	protected override void OnVehicleBeenLeaved(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsRolePassenger(control: true))
		{
			IsPlayerDriving = false;
			ChangeEventListener(remove: true);
			LeaveMotorClearAudio();
		}
	}

	private void ChangeEventListener(bool remove = false)
	{
		if (!remove && !HasEventListener)
		{
			HasEventListener = true;
			TagComp?.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.漂移"], MotorDriftingStateChange);
			TagComp?.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冲刺"], MotorNitroStateChange);
			TagComp?.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"], MotorGlideStateChange);
			TagComp?.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.翱翔冲刺"], MotorGlideStateChange);
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.MotorOnHit, (Delegate)new Action<EMotorPart, FHitResult>(MotorOnHit));
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.MotorSubStateModeChange, (Delegate)new Action<EMotorSubState, EMotorSubState>(MotorSubStateModeChange));
			FormationAttributeController.Instance.AddValueListener(EFormationAttributeId.MotorcycleStrength, OnStrengthChanged);
			FormationAttributeController.Instance.AddMaxListener(EFormationAttributeId.MotorcycleStrength, OnStrengthMaxChanged);
		}
		else if (remove && HasEventListener)
		{
			HasEventListener = false;
			TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.漂移"], MotorDriftingStateChange);
			TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冲刺"], MotorNitroStateChange);
			TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"], MotorGlideStateChange);
			TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.翱翔冲刺"], MotorGlideStateChange);
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.MotorOnHit, (Delegate)new Action<EMotorPart, FHitResult>(MotorOnHit));
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.MotorSubStateModeChange, (Delegate)new Action<EMotorSubState, EMotorSubState>(MotorSubStateModeChange));
			FormationAttributeController.Instance.RemoveValueListener(EFormationAttributeId.MotorcycleStrength, OnStrengthChanged);
			FormationAttributeController.Instance.RemoveMaxListener(EFormationAttributeId.MotorcycleStrength, OnStrengthMaxChanged);
		}
	}

	private void LeaveMotorClearAudio()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null)
		{
			AudioSystem.Instance.SetRtpcValue("motor_speed", 0f, (Nullable)new SetRtpcValueArgs
			{
				Actor = ActorComp.Owner,
				TransitionDuration = 200
			});
			AudioSystem.Instance.SetRtpcValue("motor_nos_energe", 0f, (Nullable)new SetRtpcValueArgs
			{
				Actor = ActorComp.Owner,
				TransitionDuration = 200
			});
			AudioSystem.Instance.SetRtpcValue("motor_nos_energe_percent", 0f, (Nullable)new SetRtpcValueArgs
			{
				Actor = ActorComp.Owner,
				TransitionDuration = 200
			});
			AudioSystem.Instance.SetRtpcValue("motor_engine_speed", 0f, (Nullable)new SetRtpcValueArgs
			{
				Actor = ActorComp.Owner,
				TransitionDuration = 200
			});
			AudioSystem.Instance.SetRtpcValue("motor_crash_strength", 0f, (Nullable)new SetRtpcValueArgs
			{
				Actor = ActorComp.Owner,
				TransitionDuration = 200
			});
			AudioSystem.Instance.SetRtpcValue("motor_air_land_time_seconds", 0f, (Nullable)new SetRtpcValueArgs
			{
				Actor = ActorComp.Owner,
				TransitionDuration = 200
			});
			ChangeMoveAudioEvent(EMotorMoveAudioEvent.NitroAcceleration, stop: true);
			ChangeMoveAudioEvent(EMotorMoveAudioEvent.MotorEngine, stop: true);
			ChangeMoveAudioEvent(EMotorMoveAudioEvent.WheelRoll, stop: true);
			ChangeMoveAudioEvent(EMotorMoveAudioEvent.BrakingTurn, stop: true);
			ChangeMoveAudioEvent(EMotorMoveAudioEvent.DriftingState, stop: true);
			ChangeMoveAudioEvent(EMotorMoveAudioEvent.Glide, stop: true);
			ChangeMoveAudioEvent(EMotorMoveAudioEvent.GlideSprint, stop: true);
		}
	}

	private void OnStrengthChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		if (!((double)Math.Abs(newValue - MotorStrength) < 5.0) || newValue == 0f)
		{
			if ((double)newValue < 5.0)
			{
				MotorStrength = 0f;
			}
			else
			{
				MotorStrength = newValue;
			}
			SetMotorStrengthRtpc(MotorStrength, MaxMotorStrength);
		}
	}

	private void OnStrengthMaxChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		MaxMotorStrength = newValue;
	}

	private void SetMotorStrengthRtpc(float value, float maxValue)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null && !(value > maxValue))
		{
			AudioSystem.Instance.SetRtpcValue("motor_nos_energe", value, (Nullable)new SetRtpcValueArgs
			{
				Actor = ActorComp.Owner
			});
			float num = value / maxValue;
			AudioSystem.Instance.SetRtpcValue("motor_nos_energe_percent", num, (Nullable)new SetRtpcValueArgs
			{
				Actor = ActorComp.Owner
			});
		}
	}

	private void MotorOnHit(EMotorPart part, FHitResult hitResult)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null && !((double)Math.Abs(LastMotorOnHitSpeed - LastMotorSpeed) < 20.0))
		{
			LastMotorOnHitSpeed = LastMotorSpeed;
			TempVector.DeepCopy((IVector)(object)hitResult.Normal);
			LastMotorOnHitStrength = (float)Math.Abs(MotorSpeedDirection.DotProduct(TempVector));
			AudioSystem.Instance.SetRtpcValue("motor_crash_strength", LastMotorOnHitStrength, (Nullable)new SetRtpcValueArgs
			{
				Actor = ActorComp.Owner
			});
			AudioSystem.Instance.PostEvent("play_sfx_motor_crash", ActorComp.Owner, (Nullable)null);
		}
	}

	private void MotorDriftingStateChange(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			ChangeMoveAudioEvent(EMotorMoveAudioEvent.DriftingState);
		}
		else
		{
			ChangeMoveAudioEvent(EMotorMoveAudioEvent.DriftingState, stop: true);
		}
	}

	private void MotorGlideStateChange(int tagId, bool tagExist)
	{
		if (ActorComp == null)
		{
			return;
		}
		if (tagId == GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"])
		{
			ChangeMoveAudioEvent(EMotorMoveAudioEvent.Glide, !tagExist);
			return;
		}
		ChangeMoveAudioEvent(EMotorMoveAudioEvent.GlideSprint, !tagExist);
		if (tagExist)
		{
			AudioSystem.Instance.PostEvent("play_sfx_motor_gliding_nos_start", ActorComp.Owner, (Nullable)null);
		}
		else
		{
			AudioSystem.Instance.PostEvent("play_sfx_motor_gliding_nos_end", ActorComp.Owner, (Nullable)null);
		}
	}

	private void MotorNitroStateChange(int tagId, bool tagExist)
	{
		MotorNitroAcceleration(tagExist);
	}

	private void MotorSubStateModeChange(EMotorSubState newValue, EMotorSubState oldValue)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null)
		{
			bool flag = CheckMotorAirState(oldValue);
			bool flag2 = CheckMotorAirState(newValue);
			if (!flag & flag2)
			{
				InAirDuration = 0f;
				AudioSystem.Instance.PostEvent("play_sfx_motor_takeoff", ActorComp.Owner, (Nullable)null);
			}
			if (flag && !flag2)
			{
				InAirDuration = 0f;
				AudioSystem.Instance.PostEvent("play_sfx_motor_touchdown", ActorComp.Owner, (Nullable)null);
			}
			if ((int)newValue == 4)
			{
				ChangeMoveAudioEvent(EMotorMoveAudioEvent.BrakingTurn);
			}
			if ((int)oldValue == 4)
			{
				ChangeMoveAudioEvent(EMotorMoveAudioEvent.BrakingTurn, stop: true);
			}
			LastMotorSubState = newValue;
		}
	}

	private void SetMotorInAirDurationRtpc(float delta)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null)
		{
			float num = MathUtils.Instance.Clamp(InAirDuration + delta * (float)(CheckMotorAirState(LastMotorSubState) ? 1 : (-1)) * 0.001f, -10f, 10f);
			if (InAirDuration != num)
			{
				InAirDuration = num;
				AudioSystem.Instance.SetRtpcValue("motor_air_land_time_seconds", InAirDuration, (Nullable)new SetRtpcValueArgs
				{
					Actor = ActorComp.Owner,
					TransitionDuration = (int)delta
				});
			}
		}
	}

	private void SetMotorSpeed(float delta, float speed)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp?.Owner != null && (speed != 0f || LastMotorSpeed != 0f) && (!((double)Math.Abs(LastMotorSpeed - speed) < 20.0) || LastMotorSpeed == 0f))
		{
			LastMotorSpeed = speed;
			MotorSpeedDirection.DeepCopy(ActorComp.ActorVelocityProxy);
			AudioSystem.Instance.SetRtpcValue("motor_speed", speed, (Nullable)new SetRtpcValueArgs
			{
				Actor = ActorComp.Owner,
				TransitionDuration = (int)delta
			});
			if ((double)Math.Abs(speed) < 20.0 || CheckMotorAirState(LastMotorSubState))
			{
				ChangeMoveAudioEvent(EMotorMoveAudioEvent.WheelRoll, stop: true);
			}
			else
			{
				ChangeMoveAudioEvent(EMotorMoveAudioEvent.WheelRoll);
			}
		}
	}

	private void SetMotorAcceleration(float delta, float speed)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		UKuroVehicleMovementComponent val = MoveComp?.VehicleMovement;
		if (ActorComp?.Owner != null && val != null)
		{
			float currentMotorPower = val.GetCurrentMotorPower();
			float toMax = val.MotorAccelConfig.PowerAccel.ToMax;
			float toMax2 = val.MotorAccelConfig.PowerAccel.ToMax;
			float num = (CheckMotorAirState(LastMotorSubState) ? 1.6f : 1f);
			float num2 = MathUtils.Instance.Clamp(Math.Abs(speed) / toMax2, 0f, 1f);
			float num3 = MathUtils.Instance.Clamp(-2500f * num2 * (num2 - 2f) + 3000f * (currentMotorPower / toMax) * num, 0f, 6000f);
			if ((num3 != 0f || LastEngineSpeed != 0f) && (!((double)Math.Abs(LastEngineSpeed - num3) < 10.0) || LastEngineSpeed == 0f))
			{
				LastEngineSpeed = num3;
				AudioSystem.Instance.SetRtpcValue("motor_engine_speed", num3, (Nullable)new SetRtpcValueArgs
				{
					Actor = ActorComp.Owner,
					TransitionDuration = (int)delta
				});
			}
		}
	}

	private void MotorNitroAcceleration(bool change)
	{
		if (ActorComp?.Owner == null)
		{
			return;
		}
		if (change)
		{
			AudioSystem.Instance.PostEvent("play_sfx_motor_nos_start", ActorComp.Owner, (Nullable)null);
			ChangeMoveAudioEvent(EMotorMoveAudioEvent.NitroAcceleration);
			return;
		}
		ChangeMoveAudioEvent(EMotorMoveAudioEvent.NitroAcceleration, stop: true);
		if (!MoveComp.BackBraking)
		{
			AudioSystem.Instance.PostEvent("play_sfx_motor_nos_end", ActorComp.Owner, (Nullable)null);
		}
	}

	public void MotorNitroAccelerationFailure(bool banned, bool sprint, bool input)
	{
		if (ActorComp?.Owner != null)
		{
			if (banned && (LastNitroSprint != sprint || (!LastNitroInput & input)))
			{
				AudioSystem.Instance.PostEvent("play_sfx_motor_nos_failed", ActorComp.Owner, (Nullable)null);
			}
			LastNitroInput = input;
			LastNitroSprint = sprint;
		}
	}

	private void UpdateMotorHangsAudio(double delta)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null && MoveComp?.VehicleMovement != null)
		{
			Vector tempVector = TempVector;
			FVector currentMotorFrontPulling = MoveComp.VehicleMovement.GetCurrentMotorFrontPulling();
			tempVector.FromUeVector(ref currentMotorFrontPulling);
			double num = FrontWheelPulling.SubtractionEqual(TempVector).Size() * (double)FrontWheelHangG / (delta * 0.0010000000474974513);
			FrontWheelPulling.DeepCopy(TempVector);
			Vector tempVector2 = TempVector;
			currentMotorFrontPulling = MoveComp.VehicleMovement.GetCurrentMotorRearPulling();
			tempVector2.FromUeVector(ref currentMotorFrontPulling);
			double num2 = RearWheelPulling.SubtractionEqual(TempVector).Size() * (double)RearWheelHangG / (delta * 0.0010000000474974513);
			RearWheelPulling.DeepCopy(TempVector);
			if ((num > 25.0 || num2 > 25.0) && Time.Instance.Now - HangsAudioLastTime > 100.0)
			{
				HangsAudioLastTime = Time.Instance.Now;
				AudioSystem.Instance.PostEvent("play_sfx_motor_suspension", ActorComp.Owner, (Nullable)null);
			}
		}
	}

	private void ChangeMoveAudioEvent(EMotorMoveAudioEvent eventType, bool stop = false)
	{
		if (ActorComp != null)
		{
			bool flag = AudioEventHandleMap.ContainsKey(eventType);
			if (!stop && !flag)
			{
				string text = (AudioEventOverrideMap.TryGetValue(eventType, out string value) ? value : eventType.Value);
				int value2 = AudioSystem.Instance.PostEvent(text, ActorComp.Owner, (Nullable)null);
				AudioEventHandleMap[eventType] = value2;
			}
			else if (stop & flag)
			{
				int num = AudioEventHandleMap[eventType];
				AudioSystem.Instance.ExecuteAction(num, (EAudioActionType)0, (Nullable)null);
				AudioEventHandleMap.Remove(eventType);
			}
		}
	}

	private string GetMoveAudioEventName(EMotorMoveAudioEvent eventType)
	{
		if (eventType == EMotorMoveAudioEvent.WheelRoll)
		{
			return "轮胎音效";
		}
		if (eventType == EMotorMoveAudioEvent.BrakingTurn)
		{
			return "烧胎音效";
		}
		if (eventType == EMotorMoveAudioEvent.DriftingState)
		{
			return "漂移音效";
		}
		if (eventType == EMotorMoveAudioEvent.MotorEngine)
		{
			return "引擎音效";
		}
		if (eventType == EMotorMoveAudioEvent.NitroAcceleration)
		{
			return "氮气音效";
		}
		if (eventType == EMotorMoveAudioEvent.Glide)
		{
			return "翱翔音效";
		}
		if (eventType == EMotorMoveAudioEvent.GlideSprint)
		{
			return "翱翔冲刺音效";
		}
		return "未知音效";
	}

	private void UpdateMotorWheelTexture()
	{
		if (ActorComp?.Owner != null)
		{
			CharacterFootEffectComponent.EFootstepTexture motorWheelTexture = GetMotorWheelTexture();
			if (LastTexture != motorWheelTexture)
			{
				LastTexture = motorWheelTexture;
				AudioSystem.Instance.SetSwitch("motor_wheel_texture", motorWheelTexture.ToEnumString(), ActorComp.Owner);
			}
		}
	}

	private CharacterFootEffectComponent.EFootstepTexture GetMotorWheelTexture()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		TsBaseVehicle tsBaseVehicle = ActorComp?.Actor;
		if (MoveComp?.VehicleMovement == null || tsBaseVehicle == null)
		{
			return CharacterFootEffectComponent.EFootstepTexture.DirtSurface;
		}
		if (CheckMotorAirState(LastMotorSubState))
		{
			return LastTexture;
		}
		MotorcycleWaterComponent? waterComp = WaterComp;
		if (waterComp != null && waterComp.InSwimArea)
		{
			return CheckWaterSurfaceType();
		}
		if (!GetHitResult())
		{
			return LastTexture;
		}
		TempVector.DeepCopy((IVector)(object)CacheHitResult.Location);
		FoliageAudioInfo foliageAudioInfo = AudioUtils.Instance.QueryFoliageAudioPhysicalMaterial(TempVector.ToUeVector(false), ((EntityComponent)this).Entity);
		if (foliageAudioInfo.IsHitFoliage && foliageAudioInfo.PhysicalMaterial != null)
		{
			return GetMaterialTexture(foliageAudioInfo.PhysicalMaterial);
		}
		TWeakObjectPtr<UPhysicalMaterial> physMaterial = CacheHitResult.PhysMaterial;
		return GetMaterialTexture(TWeakObjectPtr<UPhysicalMaterial>.op_Implicit(physMaterial));
	}

	private void CacheMotorHitResult(bool forward)
	{
		FHitResult cacheHitResult = CacheHitResult;
		if (forward)
		{
			MotorcycleMoveComponent? moveComp = MoveComp;
			if (moveComp != null)
			{
				UKuroVehicleMovementComponent? vehicleMovement = moveComp.VehicleMovement;
				if (vehicleMovement != null)
				{
					vehicleMovement.GetFrontMotorHitResult(ref cacheHitResult);
				}
			}
		}
		else
		{
			MotorcycleMoveComponent? moveComp2 = MoveComp;
			if (moveComp2 != null)
			{
				UKuroVehicleMovementComponent? vehicleMovement2 = moveComp2.VehicleMovement;
				if (vehicleMovement2 != null)
				{
					vehicleMovement2.GetBackMotorHitResult(ref cacheHitResult);
				}
			}
		}
		CacheHitResult = cacheHitResult;
	}

	private bool GetHitResult()
	{
		bool flag = ActorComp.ActorVelocityProxy.DotProduct(ActorComp.ActorForwardProxy) > 0.0;
		CacheMotorHitResult(flag);
		if (!CacheHitResult.bBlockingHit)
		{
			CacheMotorHitResult(!flag);
		}
		return CacheHitResult.bBlockingHit;
	}

	private CharacterFootEffectComponent.EFootstepTexture GetMaterialTexture(UPhysicalMaterial? material)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (material != null && ((UnrealObject)material).IsValid())
		{
			if (material.SurfaceType == TEnumAsByte<EPhysicalSurface>.op_Implicit((EPhysicalSurface)6) || material.SurfaceType == TEnumAsByte<EPhysicalSurface>.op_Implicit((EPhysicalSurface)14))
			{
				return CharacterFootEffectComponent.EFootstepTexture.DirtSurface;
			}
			string text = ((object)UKuroAudioMaterialSettings.GetFootstepTextureName(TEnumAsByte<EPhysicalSurface>.op_Implicit(material.SurfaceType))/*cast due to constrained. prefix*/).ToString();
			if (text.Length > 0 && Enum.TryParse<CharacterFootEffectComponent.EFootstepTexture>(text, out var result))
			{
				return result;
			}
		}
		return CharacterFootEffectComponent.EFootstepTexture.DirtSurface;
	}

	private CharacterFootEffectComponent.EFootstepTexture CheckWaterSurfaceType()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null)
		{
			return CharacterFootEffectComponent.EFootstepTexture.WaterSurface;
		}
		AActor owner = ActorComp.Owner;
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroEnviInteractionComponent.StaticClass())) : null);
		TWeakObjectPtr<UKuroEnviInteractionComponent> val = new TWeakObjectPtr<UKuroEnviInteractionComponent>((UKuroEnviInteractionComponent)(object)((obj is UKuroEnviInteractionComponent) ? obj : null));
		if (ActorComp.Owner != null)
		{
			UKuroInteractionEffectSystem kuroInteractionEffectSystem = UKuroInteractionEffectSystem.GetKuroInteractionEffectSystem(UObjectGlobals.GetWorld((UObject)(object)ActorComp.Owner));
			if (kuroInteractionEffectSystem != null)
			{
				FKuroEnviInteractionData val2 = kuroInteractionEffectSystem.EnviInteractionCollections.Get(val);
				if (val2 != null && val2.WaterType == 1)
				{
					return CharacterFootEffectComponent.EFootstepTexture.VoicelessSurface;
				}
			}
		}
		return CharacterFootEffectComponent.EFootstepTexture.WaterSurface;
	}

	private bool CheckMotorAirState(EMotorSubState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)state != 3)
		{
			return (int)state == 5;
		}
		return true;
	}

	public void SetAudioEventOverride(EMotorMoveAudioEvent eventType, string? eventName = null)
	{
		if (!string.IsNullOrEmpty(eventName))
		{
			AudioEventOverrideMap[eventType] = eventName;
		}
		else
		{
			AudioEventOverrideMap.Remove(eventType);
		}
		if (AudioEventHandleMap.TryGetValue(eventType, out var value) && ActorComp != null)
		{
			AudioSystem.Instance.ExecuteAction(value, (EAudioActionType)0, (Nullable)null);
			AudioEventHandleMap.Remove(eventType);
			string text = (AudioEventOverrideMap.TryGetValue(eventType, out string value2) ? value2 : eventType.Value);
			int value3 = AudioSystem.Instance.PostEvent(text, ActorComp.Owner, (Nullable)null);
			AudioEventHandleMap[eventType] = value3;
		}
	}

	public void ClearAudioEventOverrides()
	{
		AudioEventOverrideMap.Clear();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleAudioComponent motorcycleAudioComponent = (MotorcycleAudioComponent)(object)componentTemplate;
		if (motorcycleAudioComponent.TempVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (motorcycleAudioComponent.MotorSpeedDirection != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MotorSpeedDirection), "MotorSpeedDirection"))
		{
			return false;
		}
		FrontWheelHangG = motorcycleAudioComponent.FrontWheelHangG;
		if (motorcycleAudioComponent.FrontWheelPulling != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FrontWheelPulling), "FrontWheelPulling"))
		{
			return false;
		}
		RearWheelHangG = motorcycleAudioComponent.RearWheelHangG;
		if (motorcycleAudioComponent.RearWheelPulling != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RearWheelPulling), "RearWheelPulling"))
		{
			return false;
		}
		if (motorcycleAudioComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (motorcycleAudioComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (motorcycleAudioComponent.WaterComp == null)
		{
			WaterComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaterComp), "WaterComp"))
		{
			return false;
		}
		if (motorcycleAudioComponent.AudioEventHandleMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AudioEventHandleMap), "AudioEventHandleMap"))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)motorcycleAudioComponent.CacheHitResultInternal == (UnrealScriptStructProxy)null)
		{
			CacheHitResultInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheHitResultInternal), "CacheHitResultInternal"))
		{
			return false;
		}
		LastTexture = motorcycleAudioComponent.LastTexture;
		if (motorcycleAudioComponent.AudioEventOverrideMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AudioEventOverrideMap), "AudioEventOverrideMap"))
		{
			return false;
		}
		IsPlayerDriving = motorcycleAudioComponent.IsPlayerDriving;
		HasEventListener = motorcycleAudioComponent.HasEventListener;
		MotorStrength = motorcycleAudioComponent.MotorStrength;
		MaxMotorStrength = motorcycleAudioComponent.MaxMotorStrength;
		LastMotorOnHitSpeed = motorcycleAudioComponent.LastMotorOnHitSpeed;
		LastMotorOnHitStrength = motorcycleAudioComponent.LastMotorOnHitStrength;
		InAirDuration = motorcycleAudioComponent.InAirDuration;
		LastMotorSubState = motorcycleAudioComponent.LastMotorSubState;
		LastMotorSpeed = motorcycleAudioComponent.LastMotorSpeed;
		LastEngineSpeed = motorcycleAudioComponent.LastEngineSpeed;
		LastNitroInput = motorcycleAudioComponent.LastNitroInput;
		LastNitroSprint = motorcycleAudioComponent.LastNitroSprint;
		HangsAudioLastTime = motorcycleAudioComponent.HangsAudioLastTime;
		return true;
	}

	public MotorcycleAudioComponent()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
	}
}
