using System;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

public static class DartsAimSimulator
{
	private const float TWO_PI = (float)Math.PI * 2f;

	private const float DEGREES_TO_RADIANS = (float)Math.PI / 180f;

	private const float INPUT_EPSILON = 0.0001f;

	private const float STICK_RESPONSE_BASE_RATE_PER_SECOND = 24f;

	private const float STICK_RESPONSE_TAIL_START_DISTANCE_RATIO = 0.1f;

	private const float STICK_RESPONSE_TAIL_RATE_MULTIPLIER = 2f;

	private const float STICK_RESPONSE_MIN_ARRIVAL_DISTANCE_MM = 0.01f;

	private const int MAX_SIMULATION_STEPS_PER_TICK = 8;

	public static DartsAimState CreateInitialState(int randomState, EDartsInputDevice device, DartsMotionQteRuntimeConfig config, float boardRadiusMm)
	{
		int sequence = 0;
		float x = NextRandom01(randomState, ref sequence) * ((float)Math.PI * 2f);
		float randomInitialRadiusMinMm = config.RandomInitialRadiusMinMm;
		float randomInitialRadiusMaxMm = config.RandomInitialRadiusMaxMm;
		float num = MathF.Sqrt(randomInitialRadiusMinMm * randomInitialRadiusMinMm + NextRandom01(randomState, ref sequence) * (randomInitialRadiusMaxMm * randomInitialRadiusMaxMm - randomInitialRadiusMinMm * randomInitialRadiusMinMm));
		DartsVector2 dartsVector = DartsAimMathUtil.ClampToCircle(new DartsVector2(MathF.Cos(x) * num, MathF.Sin(x) * num), boardRadiusMm);
		DartsVector2 direction = SampleUnitDirection(randomState, ref sequence);
		DartsVector2 desiredDirection = SampleDirectionNear(direction, config.RandomDirectionMaxChangeDegrees, randomState, ref sequence);
		float directionRemainSeconds = SampleDirectionInterval(config, randomState, ref sequence);
		DartsAimState dartsAimState = new DartsAimState
		{
			CurrentLocal = default,
			RandomLocal = default,
			InputPointLocal = default,
			RandomDirection = default,
			RandomDesiredDirection = default,
			RandomDirectionRemainSeconds = 0f,
			MouseIntentRemainSeconds = 0f,
			Device = device,
			HadAimIntent = false,
			RandomState = randomState,
			RandomSequence = 0,
			SimulationAccumulatorSeconds = 0f,
			PendingMouseDeltaX = 0f,
			PendingMouseDeltaY = 0f,
			IsSnapping = false,
			EffectiveInputWeight = 0f,
			StickBoundaryDistanceMm = 0f
		};
		ApplyState(dartsAimState, dartsVector, dartsVector, dartsVector, direction, desiredDirection, directionRemainSeconds, 0f, device, hadAimIntent: false, randomState, sequence, 0f, 0f, 0f, device != EDartsInputDevice.KeyboardMouse, 0f, 0f);
		return dartsAimState;
	}

	public static void TickInPlace(float deltaSeconds, DartsAimInputFrame input, DartsAimState state, DartsMotionQteRuntimeConfig config, in DartsResolvedDartConfig dartConfig, float boardRadiusMm)
	{
		TickMutable(deltaSeconds, input, state, config, in dartConfig, boardRadiusMm);
	}

	private static void TickMutable(float deltaSeconds, DartsAimInputFrame input, DartsAimState state, DartsMotionQteRuntimeConfig config, in DartsResolvedDartConfig dartConfig, float boardRadiusMm)
	{
		DartsVector2 dartsVector = ToVector(state.CurrentLocal);
		DartsVector2 randomLocal = ToVector(state.RandomLocal);
		DartsVector2 dartsVector2 = ToVector(state.InputPointLocal);
		DartsVector2 direction = state.RandomDirection;
		DartsVector2 desiredDirection = state.RandomDesiredDirection;
		float directionRemainSeconds = state.RandomDirectionRemainSeconds;
		float num = state.MouseIntentRemainSeconds;
		bool flag = state.HadAimIntent;
		int sequence = state.RandomSequence;
		float num2 = state.SimulationAccumulatorSeconds + MathF.Max(0f, deltaSeconds);
		float num3 = state.PendingMouseDeltaX + input.MouseDeltaX;
		float num4 = state.PendingMouseDeltaY + input.MouseDeltaY;
		bool isSnapping = state.IsSnapping;
		float num5 = state.EffectiveInputWeight;
		float num6 = state.StickBoundaryDistanceMm;
		bool flag2 = input.DeviceChangedThisFrame || input.Device != state.Device;
		bool flag3 = flag2;
		float axisX = input.AxisX;
		float axisY = input.AxisY;
		float randomMoveSpeedMmPerSecond = ((input.Device == EDartsInputDevice.KeyboardMouse) ? dartConfig.RandomMoveSpeedMouseMmPerSecond : dartConfig.RandomMoveSpeedJoystickMmPerSecond);
		if (flag2)
		{
			randomLocal = dartsVector;
			direction = SampleUnitDirection(state.RandomState, ref sequence);
			desiredDirection = SampleDirectionNear(direction, config.RandomDirectionMaxChangeDegrees, state.RandomState, ref sequence);
			directionRemainSeconds = SampleDirectionInterval(config, state.RandomState, ref sequence);
			num = 0f;
			flag = false;
			num3 = 0f;
			num4 = 0f;
			axisX = 0f;
			axisY = 0f;
			isSnapping = input.Device != EDartsInputDevice.KeyboardMouse;
			num5 = 0f;
			num6 = 0f;
		}
		float aimSimulationStepSeconds = config.AimSimulationStepSeconds;
		int num7 = Math.Min(8, (int)MathF.Floor(num2 / aimSimulationStepSeconds));
		if (num7 == 0)
		{
			ApplyState(state, dartsVector, randomLocal, dartsVector2, direction, desiredDirection, directionRemainSeconds, num, input.Device, flag, state.RandomState, sequence, num2, num3, num4, isSnapping, num5, num6);
		}
		float num8 = num3 / (float)num7;
		float num9 = num4 / (float)num7;
		num3 = 0f;
		num4 = 0f;
		for (int i = 0; i < num7; i++)
		{
			TickRandomPoint(aimSimulationStepSeconds, config, state.RandomState, ref sequence, ref randomLocal, ref direction, ref desiredDirection, ref directionRemainSeconds, randomMoveSpeedMmPerSecond, boardRadiusMm);
			if (flag3)
			{
				dartsVector2 = dartsVector;
				num = 0f;
				flag = false;
				isSnapping = input.Device != EDartsInputDevice.KeyboardMouse;
				num5 = 0f;
				num6 = 0f;
				flag3 = false;
				flag2 = false;
				continue;
			}
			bool flag4 = false;
			DartsVector2 direction2;
			float normalizedMagnitude;
			if (input.Device == EDartsInputDevice.KeyboardMouse)
			{
				bool flag5 = MathF.Abs(num8) + MathF.Abs(num9) > 0.0001f;
				num = (flag5 ? config.MouseIntentHoldSeconds : MathF.Max(0f, num - aimSimulationStepSeconds));
				flag4 = flag5 || num > 0f;
				if (flag5)
				{
					randomLocal = dartsVector;
				}
				dartsVector2 = DartsAimMathUtil.ClampToCircle(new DartsVector2(dartsVector.X + num8 * config.MouseDeltaSensitivityMm, dartsVector.Y + num9 * config.MouseDeltaSensitivityMm), boardRadiusMm);
				num5 = config.MouseInputWeight;
				dartsVector = DartsAimMathUtil.ClampToCircle(DartsAimMathUtil.Lerp(randomLocal, dartsVector2, num5), boardRadiusMm);
				if (flag5)
				{
					randomLocal = dartsVector;
				}
				isSnapping = false;
				num6 = 0f;
			}
			else if (DartsAimMathUtil.ApplyRadialDeadZone(axisX, axisY, config.AimDeadZone, out direction2, out normalizedMagnitude))
			{
				flag4 = true;
				float num10 = ((input.Device == EDartsInputDevice.Mobile) ? config.MobileAimScale : config.GamepadAimScale);
				float num11 = ((normalizedMagnitude >= 0.9999f) ? 1f : Math.Clamp(normalizedMagnitude * num10, 0f, 1f));
				num6 = DartsAimMathUtil.DistanceToCircleBoundary(randomLocal, direction2, boardRadiusMm);
				dartsVector2 = new DartsVector2(randomLocal.X + direction2.X * num6 * num11, randomLocal.Y + direction2.Y * num6 * num11);
				float num12 = ((input.Device == EDartsInputDevice.Mobile) ? config.MobileInputWeight : config.GamepadInputWeight);
				float num13 = DartsAimMathUtil.SmoothStep(config.FullPullBlendStart, 1f, normalizedMagnitude);
				num5 = num12 + (1f - num12) * num13;
				DartsVector2 dartsVector3 = DartsAimMathUtil.ClampToCircle(DartsAimMathUtil.Lerp(randomLocal, dartsVector2, num5), boardRadiusMm);
				float value = MathF.Sqrt(DistanceSquared(dartsVector, dartsVector3));
				float edgeEnd = boardRadiusMm * 0.1f;
				float num14 = 1f - DartsAimMathUtil.SmoothStep(0f, edgeEnd, value);
				float num15 = 1f + 1f * num14;
				float num16 = 24f * num15 / MathF.Max(config.StickResponseExponent, 0.0001f);
				float weight = 1f - MathF.Exp((0f - num16) * aimSimulationStepSeconds);
				DartsVector2 dartsVector4 = DartsAimMathUtil.Lerp(dartsVector, dartsVector3, weight);
				float num17 = MathF.Max(config.SnapDistanceEpsilonMm, 0.01f);
				dartsVector = ((DistanceSquared(dartsVector4, dartsVector3) <= num17 * num17) ? dartsVector3 : dartsVector4);
				isSnapping = false;
			}
			else
			{
				dartsVector2 = dartsVector;
				num5 = 0f;
				num6 = 0f;
				isSnapping = true;
				float maxDistance = config.SnapToRandomSpeedMmPerSecond * aimSimulationStepSeconds;
				dartsVector = ((DistanceSquared(dartsVector, randomLocal) <= config.SnapDistanceEpsilonMm * config.SnapDistanceEpsilonMm) ? randomLocal : DartsAimMathUtil.MoveToward(dartsVector, randomLocal, maxDistance));
				dartsVector2 = dartsVector;
			}
			if ((!flag2 & flag4) && !flag)
			{
				randomLocal = dartsVector;
				desiredDirection = SampleDirectionNear(direction, config.RandomDirectionMaxChangeDegrees, state.RandomState, ref sequence);
				directionRemainSeconds = SampleDirectionInterval(config, state.RandomState, ref sequence);
			}
			flag = flag4;
			flag2 = false;
		}
		num2 -= (float)num7 * aimSimulationStepSeconds;
		if (num7 == 8 && num2 >= aimSimulationStepSeconds)
		{
			num2 %= aimSimulationStepSeconds;
		}
		ApplyState(state, dartsVector, randomLocal, dartsVector2, direction, desiredDirection, directionRemainSeconds, num, input.Device, flag, state.RandomState, sequence, num2, num3, num4, isSnapping, num5, num6);
	}

	public static DartsBoardLocal ClampToBoardRadius(DartsBoardLocal local, float boardRadiusMm)
	{
		return ToBoardLocal(DartsAimMathUtil.ClampToCircle(ToVector(local), boardRadiusMm));
	}

	private static void TickRandomPoint(float stepSeconds, DartsMotionQteRuntimeConfig config, int randomState, ref int randomSequence, ref DartsVector2 randomLocal, ref DartsVector2 direction, ref DartsVector2 desiredDirection, ref float directionRemainSeconds, float randomMoveSpeedMmPerSecond, float boardRadiusMm)
	{
		directionRemainSeconds -= stepSeconds;
		if (directionRemainSeconds <= 0f)
		{
			desiredDirection = SampleDirectionNear(direction, config.RandomDirectionMaxChangeDegrees, randomState, ref randomSequence);
			directionRemainSeconds += SampleDirectionInterval(config, randomState, ref randomSequence);
		}
		DartsVector2 target = desiredDirection;
		float num = DartsAimMathUtil.Length(randomLocal);
		float num2 = boardRadiusMm - num;
		if (config.RandomBoundarySteerDistanceMm > 0f && num > 0.0001f && num2 < config.RandomBoundarySteerDistanceMm)
		{
			float weight = Math.Clamp(1f - num2 / config.RandomBoundarySteerDistanceMm, 0f, 1f);
			DartsVector2 dartsVector = new DartsVector2((0f - randomLocal.X) / num, (0f - randomLocal.Y) / num);
			target = DartsAimMathUtil.Normalize(DartsAimMathUtil.Lerp(desiredDirection, dartsVector, weight), dartsVector);
		}
		direction = DartsAimMathUtil.RotateTowards(direction, target, config.RandomTurnSpeedDegreesPerSecond * ((float)Math.PI / 180f) * stepSeconds);
		float num3 = randomMoveSpeedMmPerSecond * stepSeconds;
		DartsVector2 dartsVector2 = new DartsVector2(randomLocal.X + direction.X * num3, randomLocal.Y + direction.Y * num3);
		if (DartsAimMathUtil.Length(dartsVector2) > boardRadiusMm)
		{
			randomLocal = DartsAimMathUtil.ClampToCircle(dartsVector2, boardRadiusMm);
			DartsVector2 normal = DartsAimMathUtil.Normalize(randomLocal, new DartsVector2(1f, 0f));
			direction = DartsAimMathUtil.Reflect(direction, normal);
			desiredDirection = DartsAimMathUtil.Reflect(desiredDirection, normal);
		}
		else
		{
			randomLocal = dartsVector2;
		}
	}

	private static void ApplyState(DartsAimState state, DartsVector2 current, DartsVector2 randomLocal, DartsVector2 inputPoint, DartsVector2 direction, DartsVector2 desiredDirection, float directionRemainSeconds, float mouseIntentRemainSeconds, EDartsInputDevice device, bool hadAimIntent, int randomState, int randomSequence, float accumulatorSeconds, float pendingMouseDeltaX, float pendingMouseDeltaY, bool isSnapping, float effectiveInputWeight, float stickBoundaryDistanceMm)
	{
		state.CurrentLocal = ToBoardLocal(current);
		state.RandomLocal = ToBoardLocal(randomLocal);
		state.InputPointLocal = ToBoardLocal(inputPoint);
		state.RandomDirection = direction;
		state.RandomDesiredDirection = desiredDirection;
		state.RandomDirectionRemainSeconds = directionRemainSeconds;
		state.MouseIntentRemainSeconds = mouseIntentRemainSeconds;
		state.Device = device;
		state.HadAimIntent = hadAimIntent;
		state.RandomState = randomState;
		state.RandomSequence = randomSequence;
		state.SimulationAccumulatorSeconds = accumulatorSeconds;
		state.PendingMouseDeltaX = pendingMouseDeltaX;
		state.PendingMouseDeltaY = pendingMouseDeltaY;
		state.IsSnapping = isSnapping;
		state.EffectiveInputWeight = effectiveInputWeight;
		state.StickBoundaryDistanceMm = stickBoundaryDistanceMm;
	}

	private static DartsVector2 ToVector(DartsBoardLocal local)
	{
		return new DartsVector2(local.Xmm, local.Ymm);
	}

	private static DartsBoardLocal ToBoardLocal(DartsVector2 value)
	{
		return new DartsBoardLocal
		{
			Xmm = value.X,
			Ymm = value.Y
		};
	}

	private static DartsVector2 SampleUnitDirection(int randomState, ref int sequence)
	{
		float x = NextRandom01(randomState, ref sequence) * ((float)Math.PI * 2f);
		return new DartsVector2(MathF.Cos(x), MathF.Sin(x));
	}

	private static DartsVector2 SampleDirectionNear(DartsVector2 direction, float maxChangeDegrees, int randomState, ref int sequence)
	{
		float num = NextRandom01(randomState, ref sequence) * 2f - 1f;
		return DartsAimMathUtil.Rotate(direction, num * maxChangeDegrees * ((float)Math.PI / 180f));
	}

	private static float SampleDirectionInterval(DartsMotionQteRuntimeConfig config, int randomState, ref int sequence)
	{
		return config.RandomDirectionIntervalMinSeconds + NextRandom01(randomState, ref sequence) * (config.RandomDirectionIntervalMaxSeconds - config.RandomDirectionIntervalMinSeconds);
	}

	private static float NextRandom01(int randomState, ref int sequence)
	{
		int num = randomState + (sequence + 1) * -1640531527;
		sequence++;
		int num2 = num ^ (num << 13);
		int num3 = num2 ^ (num2 >>> 17);
		return (float)(uint)(num3 ^ (num3 << 5)) / 4.2949673E+09f;
	}

	private static float DistanceSquared(DartsVector2 left, DartsVector2 right)
	{
		float num = left.X - right.X;
		float num2 = left.Y - right.Y;
		return num * num + num2 * num2;
	}
}
