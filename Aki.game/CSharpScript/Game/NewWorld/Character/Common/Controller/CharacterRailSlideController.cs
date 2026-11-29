using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Level.RailSlideFollower;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Controller;

[Controller(0)]
public class CharacterRailSlideController : ControllerBase
{
	private interface IActiveFollowerState
	{
		RailSlideFollowerParams Params { get; set; }

		float LastDist { get; set; }

		bool CurrentSide { get; set; }

		float RadVelocity { get; set; }

		float SmoothedLeaderRad { get; set; }
	}

	private class ActiveFollowerState : IActiveFollowerState
	{
		public RailSlideFollowerParams Params { get; set; }

		public float LastDist { get; set; }

		public bool CurrentSide { get; set; }

		public float RadVelocity { get; set; }

		public float SmoothedLeaderRad { get; set; }
	}

	private class RailFollowerEntry
	{
		public int PbDataId;

		public RailSlideFollowerParams Params;

		public string DaPath;

		public int RailId;
	}

	private const float MS_TO_SECOUND = 0.001f;

	private const float CENTIMETER_TO_METER = 0.01f;

	private const float GRAVITY_ACCELERATION = 980f;

	private const float GRAVITY_ACCELERATION_RECIPROCAL = 0.0010204081f;

	private const float MIN_EFFECTIVE_RADIUS = 1f;

	private const float FOLLOWER_TOLERANCE_DIST = 20f;

	private const float SAFE_DISTANCE = 80f;

	private const float DEBUG_DRAW_RADIUS = 20f;

	private const float DEBUG_DRAW_DURATION = 15f;

	private const int DEBUG_DRAW_SEGMENTS = 10;

	private const float MIN_ENTER_RAIL_DISTANCE = 100f;

	private readonly Dictionary<int, int> EntityRailMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> RailToEntityMap = new Dictionary<int, int>();

	private readonly Dictionary<int, IActiveFollowerState> ActiveFollowerMap = new Dictionary<int, IActiveFollowerState>();

	private readonly Dictionary<int, List<RailFollowerEntry>> RailFollowerMap = new Dictionary<int, List<RailFollowerEntry>>();

	private static CharacterRailSlideController? _Instance;

	public static CharacterRailSlideController Instance => _Instance;

	public void SetEntityRail(int entityId, int railId)
	{
		if (EntityRailMap.TryGetValue(entityId, out var value) && value != railId && RailToEntityMap.TryGetValue(value, out var value2) && value2 == entityId)
		{
			RailToEntityMap.Remove(value);
		}
		EntityRailMap[entityId] = railId;
		RailToEntityMap[railId] = entityId;
		TriggerFollowers(railId);
	}

	public void RemoveEntityRail(int entityId)
	{
		if (EntityRailMap.TryGetValue(entityId, out var value))
		{
			EntityRailMap.Remove(entityId);
			if (RailToEntityMap.TryGetValue(value, out var value2) && value2 == entityId)
			{
				RailToEntityMap.Remove(value);
			}
		}
	}

	public int? GetEntityRailId(int entityId)
	{
		if (!EntityRailMap.TryGetValue(entityId, out var value))
		{
			return null;
		}
		return value;
	}

	public void AddRailFollower(int pbDataId, int railId, string followerDaPath, string daPath)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		RailSlideFollowerParams railSlideFollowerParams = InitRailSlideFollowerParams(followerDaPath, pbDataId);
		if (railSlideFollowerParams == null)
		{
			return;
		}
		if (!RailFollowerMap.TryGetValue(railId, out List<RailFollowerEntry> value))
		{
			value = new List<RailFollowerEntry>();
			RailFollowerMap[railId] = value;
		}
		RailFollowerEntry railFollowerEntry = value.Find((RailFollowerEntry f) => f.PbDataId == pbDataId && f.RailId == railId);
		if (railFollowerEntry != null)
		{
			railFollowerEntry.Params = railSlideFollowerParams;
		}
		else
		{
			value.Add(new RailFollowerEntry
			{
				PbDataId = pbDataId,
				Params = railSlideFollowerParams,
				DaPath = daPath,
				RailId = railId
			});
		}
		if (GetRailActiveEntity(railId) == 0)
		{
			return;
		}
		if (railSlideFollowerParams.DelayStartFollow > 20f)
		{
			TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float delta) =>
			{
				TriggerFollowers(railId);
			}), MathUtils.Instance.Clamp(railSlideFollowerParams.DelayStartFollow, 20f, 180000f), (Stat)null, (string)null, true, 1f);
		}
		else
		{
			TriggerFollowers(railId);
		}
	}

	private int GetRailActiveEntity(int railId)
	{
		if (!RailToEntityMap.TryGetValue(railId, out var value))
		{
			return 0;
		}
		return value;
	}

	private void TriggerFollowers(int railId)
	{
		if (!RailFollowerMap.TryGetValue(railId, out List<RailFollowerEntry> value) || value.Count == 0)
		{
			return;
		}
		List<RailFollowerEntry> list = new List<RailFollowerEntry>(value);
		value.Clear();
		RailFollowerMap.Remove(railId);
		foreach (RailFollowerEntry item in list)
		{
			WorldEntity capturedEntity;
			RailFollowerEntry capturedFollower;
			int capturedRailId;
			if (!ActiveFollowerMap.ContainsKey(item.PbDataId))
			{
				WorldEntity worldEntity = CreatureModel.Instance?.GetEntityByPbDataId(item.PbDataId)?.Entity;
				if (worldEntity != null && !((Entity)worldEntity).IsInit)
				{
					capturedEntity = worldEntity;
					capturedFollower = item;
					capturedRailId = railId;
					EventSystem.Instance.AddWithTarget<int>(worldEntity, EEventName.CharBornFinished, Handler);
					continue;
				}
				CharacterRailSlideComponent characterRailSlideComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterRailSlideComponent>() : null);
				ActiveFollowerMap[item.PbDataId] = new ActiveFollowerState
				{
					Params = item.Params,
					LastDist = (characterRailSlideComponent?.GetCurrentRailDistance() ?? 0f),
					CurrentSide = item.Params.FollowOnRight,
					RadVelocity = 0f,
					SmoothedLeaderRad = 0f
				};
				characterRailSlideComponent?.StartFollowerRailSlide(railId, item.DaPath);
			}
			void Handler(int entityId)
			{
				EventSystem.Instance.RemoveWithTarget<int>(capturedEntity, EEventName.CharBornFinished, Handler);
				if (!ActiveFollowerMap.ContainsKey(capturedFollower.PbDataId))
				{
					CharacterRailSlideComponent component = ((Entity)capturedEntity).GetComponent<CharacterRailSlideComponent>();
					ActiveFollowerMap[capturedFollower.PbDataId] = new ActiveFollowerState
					{
						Params = capturedFollower.Params,
						LastDist = (component?.GetCurrentRailDistance() ?? 0f),
						CurrentSide = capturedFollower.Params.FollowOnRight,
						RadVelocity = 0f,
						SmoothedLeaderRad = 0f
					};
					component?.StartFollowerRailSlide(capturedRailId, capturedFollower.DaPath);
				}
			}
		}
	}

	private RailSlideFollowerParams InitRailSlideFollowerParams(string daPath, int pbDataId)
	{
		BP_RailSlideFollowerConfig_C bP_RailSlideFollowerConfig_C = ResourceSystem.Instance.Load<BP_RailSlideFollowerConfig_C>(daPath, "js_undefined");
		if (bP_RailSlideFollowerConfig_C == null || !((UnrealObject)bP_RailSlideFollowerConfig_C).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", pbDataId);
			buffer[1] = ("DaPath", daPath);
			instance.Error((ELogModule)85, (ELogAuthor)43, "[RailSlide] 获取Follower参数DA失败", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return new RailSlideFollowerParams(bP_RailSlideFollowerConfig_C);
	}

	public float GetRailSlideFollowerDist(int pbDataId, int railId, float followerCurrentDist, float splineLength, float deltaMs)
	{
		if (!ActiveFollowerMap.TryGetValue(pbDataId, out IActiveFollowerState value))
		{
			return followerCurrentDist;
		}
		int railActiveEntity = GetRailActiveEntity(railId);
		if (railActiveEntity == 0)
		{
			return followerCurrentDist;
		}
		WorldEntity? worldEntity = CreatureModel.Instance?.GetEntityById(railActiveEntity)?.Entity;
		CharacterRailSlideComponent characterRailSlideComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterRailSlideComponent>() : null);
		if (characterRailSlideComponent == null)
		{
			return followerCurrentDist;
		}
		float num = Math.Min(characterRailSlideComponent.GetCurrentRailDistance() + value.Params.FrontDistance, splineLength - 1f);
		float num2 = num - followerCurrentDist;
		float num3 = deltaMs * 0.001f;
		float val = value.Params.FollowerLerpSpeed * num3;
		float value2 = num2 * (1f - (float)Math.Exp((0f - value.Params.FollowSpeedStepRate) * num3));
		float num4 = (float)Math.Sign(num2) * Math.Min(Math.Abs(value2), val);
		float num5 = ((Math.Abs(num2) <= Math.Max(Math.Abs(num4), 20f)) ? num : (followerCurrentDist + num4));
		return value.LastDist = num5;
	}

	public float GetFollowerTargetRad(int followerPbDataId, int railId, float followerCurrentRad, float followerRadius, float deltaMs, float effectiveMaxLinearVelocity)
	{
		if (!ActiveFollowerMap.TryGetValue(followerPbDataId, out IActiveFollowerState value) || followerRadius <= 0f)
		{
			return followerCurrentRad;
		}
		RailSlideFollowerParams railSlideFollowerParams = value.Params;
		int railActiveEntity = GetRailActiveEntity(railId);
		if (railActiveEntity == 0)
		{
			return followerCurrentRad;
		}
		WorldEntity? worldEntity = CreatureModel.Instance?.GetEntityById(railActiveEntity)?.Entity;
		CharacterRailSlideComponent characterRailSlideComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterRailSlideComponent>() : null);
		if (characterRailSlideComponent == null)
		{
			return followerCurrentRad;
		}
		float currentRad = characterRailSlideComponent.GetCurrentRad();
		float num = deltaMs * 0.001f;
		float num2 = 1f;
		value.SmoothedLeaderRad += (currentRad - value.SmoothedLeaderRad) * (1f - (float)Math.Exp((0f - num2) * num));
		bool flag = value.CurrentSide;
		if (railSlideFollowerParams.AutoChangeSide && railSlideFollowerParams.DynamicDistance > 0f && Math.Abs(currentRad * followerRadius) > railSlideFollowerParams.DynamicDistance && currentRad > 0f == flag)
		{
			flag = (value.CurrentSide = !flag);
		}
		float num3 = (flag ? value.Params.SideDistance.Item2 : value.Params.SideDistance.Item1) / followerRadius;
		float num4 = value.SmoothedLeaderRad + (flag ? num3 : (0f - num3));
		float num5 = Math.Abs(value.LastDist - characterRailSlideComponent.GetCurrentRailDistance());
		float num6 = 80f;
		if (num5 < num6)
		{
			float num7 = num6 / followerRadius;
			if (Math.Abs(num4 - value.SmoothedLeaderRad) < num7)
			{
				num4 = value.SmoothedLeaderRad + (flag ? num7 : (0f - num7));
			}
		}
		float maxAngVel = effectiveMaxLinearVelocity / followerRadius;
		float num8 = StepFollowerApproach(followerCurrentRad, num4, followerRadius, num, maxAngVel, railSlideFollowerParams.ToleranceDistance, value);
		if (num5 < num6)
		{
			float num9 = num6 / followerRadius;
			if (Math.Abs(num8 - currentRad) < num9)
			{
				num8 = currentRad + (flag ? num9 : (0f - num9));
				value.RadVelocity = 0f;
			}
		}
		return num8;
	}

	private float StepFollowerApproach(float current, float target, float radius, float dt, float maxAngVel, float toleranceDist, IActiveFollowerState activeData)
	{
		float value = target - current;
		float num = Math.Abs(value) * radius;
		bool flag = Math.Abs(activeData.RadVelocity) < 0.001f;
		float num2 = 3f;
		float num3 = 5f;
		float num4 = 0f;
		if (flag && num < toleranceDist)
		{
			num4 = 0f;
		}
		else
		{
			num4 = ((flag || !(num < toleranceDist * 0.5f)) ? ((float)Math.Sign(value) * Math.Min(maxAngVel, Math.Abs(value) * num2)) : 0f);
		}
		float num5 = maxAngVel * num3;
		float value2 = num4 - activeData.RadVelocity;
		float num6 = num5 * dt;
		if (Math.Abs(value2) > num6)
		{
			activeData.RadVelocity += (float)Math.Sign(value2) * num6;
		}
		else
		{
			activeData.RadVelocity = num4;
		}
		if (Math.Abs(activeData.RadVelocity) < 0.001f)
		{
			activeData.RadVelocity = 0f;
			return current;
		}
		float num7 = activeData.RadVelocity * dt;
		if (Math.Abs(num7) >= Math.Abs(value))
		{
			activeData.RadVelocity = 0f;
			return target;
		}
		return current + num7;
	}

	public void RemoveActiveFollower(int pbDataId)
	{
		ActiveFollowerMap.Remove(pbDataId);
	}

	public float CalcParabolicHeight(IJumpProjectileParams projectileParams, float rate)
	{
		float num = rate * projectileParams.Length;
		return projectileParams.ProjectileA * num * num + projectileParams.ProjectileB * num;
	}

	public IJumpProjectileParams CalcParabolicCoefficients(float h0, float linearDist, float splineLength, RailSlideParams config, float halfHeightOffset = 0f)
	{
		float num = (float)Math.Log10(Math.Max(1f, Math.Min(config.MaxJumpDistance, linearDist) * 0.01f)) * (float)config.MaxJumpHeight + (float)config.BaseJumpHeight + Math.Max(0f, h0) - halfHeightOffset;
		float num2 = (float)Math.Sqrt(num * (num - h0));
		float projectileB = 2f * (num + num2) / splineLength;
		float projectileA = -1f * (2f * num + 2f * num2 - h0) / (splineLength * splineLength);
		float allTime = (float)config.AllTimeForJump * 0.001f;
		return new JumpProjectileParams
		{
			Length = splineLength,
			Height0 = h0,
			AllTime = allTime,
			ProjectileA = projectileA,
			ProjectileB = projectileB
		};
	}

	public (float, float) CalcEnterRailDistance(float horSpeed, float verSpeed, float startDist, float splineLength, Vector startLocation, Vector nearestPoint, Vector direction, Vector gravityDirect, float halfHeight)
	{
		float height = Math.Max((float)Vector.PointPlaneDist(nearestPoint, startLocation, gravityDirect), halfHeight);
		float num = CalcHorizontalLandingDistance(horSpeed, verSpeed, height);
		float num2 = Math.Max(100f, num) + startDist;
		if (startDist == 0f)
		{
			float num3 = (float)Vector.PointPlaneDist(startLocation, nearestPoint, direction);
			if (num3 < 0f)
			{
				num2 = Math.Max(num2 + num3, 1f);
			}
		}
		if (num2 >= splineLength)
		{
			num2 = splineLength - 1f;
		}
		return (num2, num);
	}

	public SplineCurve BuildTwoPointSplineCurve(Vector start, Vector end, Vector startTangent = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		InterpCurvePointVector val = new InterpCurvePointVector((EInterpCurveMode)((startTangent != null) ? 5 : 0));
		((ICurvePoint<Vector>)(object)val).InVal = 0f;
		((ICurvePoint<Vector>)(object)val).OutVal.DeepCopy(start);
		if (startTangent != null)
		{
			((ICurvePoint<Vector>)(object)val).ArriveTangent.DeepCopy(startTangent);
			((ICurvePoint<Vector>)(object)val).LeaveTangent.DeepCopy(startTangent);
		}
		InterpCurvePointVector val2 = new InterpCurvePointVector((EInterpCurveMode)5);
		((ICurvePoint<Vector>)(object)val2).InVal = 1f;
		((ICurvePoint<Vector>)(object)val2).OutVal.DeepCopy(end);
		SplineCurve val3 = new SplineCurve(10);
		val3.InitPoints(new List<InterpCurvePointVector> { val, val2 }, (List<InterpCurvePointQuat>)null);
		return val3;
	}

	public (float, float) CalcJumpOffsetWithCorrection(float startDist, float speed, RailSlideParams config, Vector startLocation, Vector nearestPoint, Vector direction, bool addBlendDistance, float splineLength)
	{
		(float, float) tuple = CalcJumpOffsetDistance(startDist, speed, config, addBlendDistance);
		float item = tuple.Item1;
		float item2 = tuple.Item2;
		float num = item;
		if (startDist == 0f)
		{
			double num2 = Vector.PointPlaneDist(startLocation, nearestPoint, direction);
			if (num2 < 0.0)
			{
				num = Math.Max(100f, (float)((double)num + num2));
			}
		}
		if (num >= splineLength)
		{
			num = splineLength - 1f;
		}
		return (num, item2);
	}

	private float CalcHorizontalLandingDistance(float horSpeed, float verSpeed, float height)
	{
		float num = Math.Max(0f, height);
		float num2 = verSpeed * 0.0010204081f;
		return ((float)Math.Sqrt(num2 * num2 + 2f * num * 0.0010204081f) - num2) * horSpeed;
	}

	private (float, float) CalcJumpOffsetDistance(float startDist, float speed, RailSlideParams config, bool addBlendDistance)
	{
		int jumpAcceleration = config.JumpAcceleration;
		int targetSpeedForJump = config.TargetSpeedForJump;
		float num = (float)config.JumpBlendTime * 0.001f;
		float num2 = Math.Abs(((float)targetSpeedForJump - speed) / (float)jumpAcceleration);
		float num3 = 0f;
		float num4 = startDist;
		if (addBlendDistance)
		{
			num3 = ((!(num2 > num)) ? (speed * num2 + (float)jumpAcceleration * num2 * num2 * 0.5f + (float)targetSpeedForJump * (num - num2)) : (speed * num + (float)jumpAcceleration * num * num * 0.5f));
			num4 += num3;
		}
		num4 += (float)(targetSpeedForJump * config.AllTimeForJump) * 0.001f * config.BaseJumpDistanceRate;
		return (Math.Max(100f, num4), num3);
	}

	public (float, float) CalcSlopeAngle(Vector moveDirection, Vector gravityUp)
	{
		float num = (float)moveDirection.DotProduct(gravityUp);
		return (Math.Abs((float)Math.Acos(Math.Max(-1f, Math.Min(1f, num))) * 57.29578f - 90f), num);
	}

	public (float, float, float) DecomposeVelocity(Vector velocity, Vector tangentDirection, Vector gravityDirect, float fallbackHorSpeed)
	{
		bool flag = velocity.IsNearlyZero(9.999999747378752E-05);
		float num = (float)velocity.DotProduct(tangentDirection);
		float num2 = ((num > 0f && !flag) ? num : fallbackHorSpeed);
		float num3 = (float)velocity.DotProduct(gravityDirect);
		float num4 = ((num3 > 0f && !flag) ? num3 : 0f);
		float item = (float)Math.Sqrt(num2 * num2 + num4 * num4);
		return (num2, num4, item);
	}

	public float CalcSpeedStep(float currentSpeed, float targetSpeed, float acceleration, float deltaMs, float slopeAngle, float maxSlopeAngle)
	{
		float num = Math.Min(slopeAngle, maxSlopeAngle) / maxSlopeAngle;
		float num2 = deltaMs * Math.Min(Math.Abs(acceleration), Math.Abs(targetSpeed)) * 0.001f * ((slopeAngle > 1f) ? num : 1f);
		float num3 = currentSpeed - targetSpeed;
		if (Math.Abs(num3) > num2)
		{
			return currentSpeed + ((num3 > 0f) ? (0f - num2) : num2);
		}
		return targetSpeed;
	}

	public void StepDampedOscillator(IRailControlData data, float input, float deltaMs)
	{
		float num = deltaMs * 0.001f;
		float num2 = Math.Max(-1f, Math.Min(1f, input));
		float num3 = 1f;
		if (!data.IgnoreMaxAngle)
		{
			float num4 = Math.Abs(data.Rad) / data.MaxAngle;
			float num5 = Math.Max(0f, 1f - num4);
			num3 = ((num2 * data.Rad > 0f) ? (num5 * num5) : 1f);
		}
		float num6 = num2 * num3 * data.InputCoefficient - data.RegressionSpeed * data.Rad - data.Damping * data.AngularVelocity;
		float val = data.AngularVelocity + num6 * num;
		float num7 = ((data.Radius > 1f) ? Math.Min(data.GetLimitLinearVelocity() / data.Radius, data.MaxAngularVelocity) : data.MaxAngularVelocity);
		val = Math.Max(0f - num7, Math.Min(num7, val));
		float num8 = data.Rad + val * num;
		if (!data.IgnoreMaxAngle)
		{
			num8 = Math.Max(0f - data.MaxAngle, Math.Min(data.MaxAngle, num8));
			if ((num8 >= data.MaxAngle && val > 0f) || (num8 <= 0f - data.MaxAngle && val < 0f))
			{
				val = 0f;
			}
		}
		data.Rad = num8;
		data.AngularVelocity = val;
	}

	public void CalcCircularArcOffset(IRailControlData data, Vector outOffset, Rotator outRotator, Vector tmpVector)
	{
		float num = data.Rad * 57.29578f;
		outOffset.DeepCopy(data.ToCenterVector);
		outOffset.RotateAngleAxis((double)num, data.SplineForwardVector, outOffset);
		tmpVector.DeepCopy(outOffset);
		if (!data.InnerArc)
		{
			tmpVector.UnaryNegation(tmpVector);
		}
		MathUtils.Instance.LookRotationForwardFirst(data.SplineForwardVector, tmpVector, (object)outRotator);
		outRotator.Normalize(outRotator);
		outOffset.MultiplyEqual((double)(0f - data.Radius));
		outOffset.AdditionEqual(data.CenterLocation);
		tmpVector.MultiplyEqual((double)data.HalfHeight);
		outOffset.AdditionEqual(tmpVector);
		outOffset.SubtractionEqual(data.DefaultLocation);
	}

	public void DebugDrawSphere(bool debug, Vector location, FLinearColor color, float duration = 15f)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.IsPlayInEditor & debug)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, location.ToUeVector(false), 20f, 10, (Nullable)color, duration, 0f);
		}
	}

	public void DebugDrawArrow(bool debug, Vector start, Vector end, FLinearColor color)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.IsPlayInEditor & debug)
		{
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)GlobalData.World, start.ToUeVector(false), end.ToUeVector(false), 100f, color, 0f, 0f);
		}
	}

	public void DebugDrawCurve(bool debug, SplineCurve curve, Vector outVector, FLinearColor color)
	{
	}

	public static CharacterRailSlideController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new CharacterRailSlideController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CharacterRailSlideController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
