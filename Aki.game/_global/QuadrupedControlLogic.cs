using System;
using UnrealEngine;

public sealed class QuadrupedControlLogic
{
	private const float MAX_DELTA_SECONDS = 0.08f;

	private const float INPUT_ANGLE_INTERP_SPEED = 8f;

	private const float INPUT_ANGLE_DEAD_ZONE = 0.01f;

	private const float SPEED_RECOVER_INTERP_SPEED = 5f;

	private const float TURN_START_ANGLE_THRESHOLD = 0.6f;

	private const float LEAN_TURN_INTERP_SPEED = 6f;

	private const float LEAN_RECOVER_INTERP_SPEED = 10f;

	private const float LEAN_INTERP_TOLERANCE = 0.01f;

	private const float PATH_LINE_MIN_INPUT_COS = 0.707f;

	private readonly CharacterActorComponent ActorComp;

	private readonly CharacterMoveComponent MoveComp;

	private readonly CharacterUnifiedStateComponent StateComp;

	private readonly CharacterAnimationComponent? AnimComp;

	private readonly BaseTagComponent? TagComp;

	private readonly CharacterSplineMoveComponent? SplineComp;

	private readonly Vector IntentDirection = Vector.Create();

	private readonly Vector EffectiveDirection = Vector.Create();

	private readonly Vector PlanarForward = Vector.Create();

	private readonly InputAngleRange[] WalkRanges = new InputAngleRange[1];

	private readonly InputAngleRange[] RunRanges = new InputAngleRange[2];

	private FQuadrupedControlConfig Config;

	private bool Active;

	private bool HasSample;

	private bool Turning;

	private float FrontAngleDeg;

	private float SpeedRatio = 1f;

	private int LastUpdateFrame = -1;

	public bool HasMoveIntent { get; private set; }

	public bool CanTurnAround { get; private set; }

	public float FrontTurnAngle { get; private set; }

	public float DesiredTurnAngleDeg { get; private set; }

	public float SmoothedTurnAngle { get; private set; }

	public float RawTurnAngleNormalized { get; private set; }

	public float TurnStartAngle { get; private set; }

	public float LeanAlpha { get; private set; }

	public bool ControlsInputRanges => Active;

	public InputAngleRange[]? InputRanges
	{
		get
		{
			if (!Turning)
			{
				if (!StateComp.IsWalkMode)
				{
					return RunRanges;
				}
				return WalkRanges;
			}
			return null;
		}
	}

	public QuadrupedControlLogic(CharacterActorComponent actorComp, CharacterMoveComponent moveComp, CharacterUnifiedStateComponent stateComp, FQuadrupedControlConfig config)
	{
		ActorComp = actorComp;
		MoveComp = moveComp;
		StateComp = stateComp;
		TagComp = ((EntityComponent)actorComp).Entity.GetComponent<BaseTagComponent>();
		AnimComp = ((EntityComponent)actorComp).Entity.GetComponent<CharacterAnimationComponent>();
		SplineComp = ((EntityComponent)actorComp).Entity.GetComponent<CharacterSplineMoveComponent>();
		Configure(config);
	}

	public static bool IsValidConfig(FQuadrupedControlConfig config)
	{
		if (InRange(config.WalkInputHalfAngle, 0f, 180f) && InRange(config.RunInputHalfAngle, 0f, 180f) && InRange(config.BackwardInputThreshold, 90f, 179f) && config.RunInputHalfAngle <= config.BackwardInputThreshold && InRange(config.BackwardInputHalfAngle, 0f, 180f - config.BackwardInputThreshold) && InRange(config.FrontAngleScale, 0f, 1f) && float.IsFinite(config.FrontTurnSpeed) && config.FrontTurnSpeed > 0f && float.IsFinite(config.FrontReturnSpeed) && config.FrontReturnSpeed > 0f && float.IsFinite(config.FrontNormalizeAngle) && config.FrontNormalizeAngle > 0f && float.IsFinite(config.MinTurnSpeed) && config.MinTurnSpeed >= 0f && InRange(config.SlowdownStartAngle, 0f, 179f))
		{
			return InRange(config.MinSpeedRatio, 0.01f, 1f);
		}
		return false;
	}

	private static bool InRange(float value, float min, float max)
	{
		if (float.IsFinite(value) && value >= min)
		{
			return value <= max;
		}
		return false;
	}

	public void Configure(FQuadrupedControlConfig config)
	{
		Config = config;
		WalkRanges[0] = new InputAngleRange
		{
			PassRangeStart = 0f,
			PassRangeEnd = 360f,
			ClampRangeStart = ((config.WalkInputHalfAngle == 180f) ? 0f : (360f - config.WalkInputHalfAngle)),
			ClampRangeEnd = ((config.WalkInputHalfAngle == 180f) ? 360f : config.WalkInputHalfAngle)
		};
		RunRanges[0] = new InputAngleRange
		{
			PassRangeStart = 360f - config.BackwardInputThreshold,
			PassRangeEnd = config.BackwardInputThreshold,
			ClampRangeStart = 360f - config.RunInputHalfAngle,
			ClampRangeEnd = config.RunInputHalfAngle
		};
		RunRanges[1] = new InputAngleRange
		{
			PassRangeStart = config.BackwardInputThreshold,
			PassRangeEnd = 360f - config.BackwardInputThreshold,
			ClampRangeStart = 180f - config.BackwardInputHalfAngle,
			ClampRangeEnd = 180f + config.BackwardInputHalfAngle
		};
	}

	public void BeginUpdate()
	{
		Turning = TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.转身中"]) ?? false;
		if (Turning)
		{
			CanTurnAround = false;
			SmoothedTurnAngle = 0f;
			RawTurnAngleNormalized = 0f;
			TurnStartAngle = 0f;
		}
		HasSample = false;
		IntentDirection.Reset();
		Active = ActorComp.IsAutonomousProxy && StateComp.PositionState == ECharPositionState.Ground && MoveComp.CanResponseInput() && !MoveComp.MoveController.IsMoving() && !ActorComp.UseControllerRotation;
		if (!Active || !MoveComp.CanUpdateMovingRotation())
		{
			Active = false;
			ResetOutput();
			MoveComp.SetQuadrupedSpeedRatio(1f);
		}
	}

	public void CaptureInput(Vector direction, EInputDirectSpace space)
	{
		if (Active && space == EInputDirectSpace.World)
		{
			IntentDirection.DeepCopy(direction);
			HasSample = true;
		}
	}

	public void EndUpdate(float deltaMilliseconds)
	{
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		if (LastUpdateFrame == Time.Instance.Frame)
		{
			return;
		}
		LastUpdateFrame = Time.Instance.Frame;
		LeanAlpha = UKuroInteractionDistanceLib.SmoothInterpTo(LeanAlpha, (float)((!Turning) ? 1 : 0), Math.Max(deltaMilliseconds * 0.001f, 0f), Turning ? 6f : 10f, 0.01f);
		if (!Active)
		{
			return;
		}
		float num = Math.Clamp(deltaMilliseconds * 0.001f, 0f, 0.08f);
		Vector val = MoveComp.GravityUp ?? Vector.UpVectorProxy;
		EffectiveDirection.DeepCopy(IntentDirection);
		double num2 = EffectiveDirection.DotProduct(val);
		EffectiveDirection.Set(EffectiveDirection.X - val.X * num2, EffectiveDirection.Y - val.Y * num2, EffectiveDirection.Z - val.Z * num2);
		HasMoveIntent = HasSample && EffectiveDirection.Normalize(9.99999993922529E-09);
		bool flag = (SplineComp?.CurrentSplineMoveParams)?.OnlyForward ?? false;
		if (HasMoveIntent & flag)
		{
			Vector splineDirection = SplineComp.SplineDirection;
			if ((int)SplineComp.CurrentSplineMoveType == 0)
			{
				if (splineDirection.IsNearlyZero(9.999999747378752E-05) || EffectiveDirection.DotProduct(splineDirection) < 0.7070000171661377)
				{
					HasMoveIntent = false;
				}
				else
				{
					EffectiveDirection.DeepCopy(splineDirection);
				}
			}
			else
			{
				EffectiveDirection.DeepCopy(ActorComp.InputDirectProxy);
			}
		}
		num2 = EffectiveDirection.DotProduct(val);
		EffectiveDirection.Set(EffectiveDirection.X - val.X * num2, EffectiveDirection.Y - val.Y * num2, EffectiveDirection.Z - val.Z * num2);
		HasMoveIntent = HasMoveIntent && EffectiveDirection.Normalize(9.99999993922529E-09);
		PlanarForward.DeepCopy(ActorComp.ActorForwardProxy);
		num2 = PlanarForward.DotProduct(val);
		PlanarForward.Set(PlanarForward.X - val.X * num2, PlanarForward.Y - val.Y * num2, PlanarForward.Z - val.Z * num2);
		HasMoveIntent = HasMoveIntent && PlanarForward.Normalize(9.99999993922529E-09);
		DesiredTurnAngleDeg = (HasMoveIntent ? ((float)MathUtils.Instance.SignedAngleOnPlaneDeg((IVector)(object)PlanarForward, (IVector)(object)EffectiveDirection, (IVector)(object)val)) : 0f);
		CanTurnAround = HasMoveIntent && !flag && !Turning;
		RawTurnAngleNormalized = (CanTurnAround ? (DesiredTurnAngleDeg / 180f) : 0f);
		float rawTurnAngleNormalized = RawTurnAngleNormalized;
		if (!CanTurnAround)
		{
			SmoothedTurnAngle = 0f;
		}
		else
		{
			SmoothedTurnAngle = ((Math.Abs(rawTurnAngleNormalized) > Math.Abs(SmoothedTurnAngle)) ? rawTurnAngleNormalized : ((float)MathUtils.Instance.InterpTo((double)SmoothedTurnAngle, (double)rawTurnAngleNormalized, (double)num, 8.0)));
		}
		if (Math.Abs(SmoothedTurnAngle) < 0.01f)
		{
			SmoothedTurnAngle = 0f;
		}
		bool flag2 = StateComp.MoveState == ECharMoveState.Walk || StateComp.MoveState == ECharMoveState.WalkStop;
		TurnStartAngle = ((CanTurnAround && (flag2 || Math.Abs(SmoothedTurnAngle) >= 0.6f)) ? SmoothedTurnAngle : 0f);
		float num3 = ((HasMoveIntent && !Turning && MoveComp.Speed >= Config.MinTurnSpeed) ? (DesiredTurnAngleDeg * Config.FrontAngleScale) : 0f);
		float num4 = ((Math.Abs(num3) <= Math.Abs(FrontAngleDeg)) ? Config.FrontReturnSpeed : Config.FrontTurnSpeed);
		FrontAngleDeg = MathUtils.Instance.InterpConstantTo(FrontAngleDeg, num3, num, num4);
		FrontTurnAngle = Math.Clamp(FrontAngleDeg / Config.FrontNormalizeAngle, -0.5f, 0.5f);
		if (HasMoveIntent && !Turning)
		{
			CharacterAnimationComponent? animComp = AnimComp;
			if (animComp == null || !animComp.HasKuroRootMotion)
			{
				float num5 = Math.Clamp((Math.Abs(DesiredTurnAngleDeg) - Config.SlowdownStartAngle) / (180f - Config.SlowdownStartAngle), 0f, 1f);
				float num6 = 1f - (1f - Config.MinSpeedRatio) * num5;
				SpeedRatio = ((num6 < SpeedRatio) ? num6 : ((float)MathUtils.Instance.InterpTo((double)SpeedRatio, (double)num6, (double)num, 5.0)));
				goto IL_0571;
			}
		}
		SpeedRatio = 1f;
		goto IL_0571;
		IL_0571:
		MoveComp.SetQuadrupedSpeedRatio(SpeedRatio);
	}

	private void ResetOutput()
	{
		HasMoveIntent = false;
		CanTurnAround = false;
		FrontTurnAngle = 0f;
		DesiredTurnAngleDeg = 0f;
		SmoothedTurnAngle = 0f;
		RawTurnAngleNormalized = 0f;
		TurnStartAngle = 0f;
		FrontAngleDeg = 0f;
		SpeedRatio = 1f;
	}

	public void ResetRuntimeState()
	{
		Active = false;
		Turning = false;
		HasSample = false;
		IntentDirection.Reset();
		EffectiveDirection.Reset();
		PlanarForward.Reset();
		LastUpdateFrame = -1;
		LeanAlpha = 0f;
		ResetOutput();
		MoveComp.SetQuadrupedSpeedRatio(1f);
	}
}
