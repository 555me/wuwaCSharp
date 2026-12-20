using System;
using System.Collections.Generic;
using UnrealEngine;

public static class AiWaterHelper
{
	private const float DEFAULT_WATER_MARGIN = 20f;

	private const float LOOK_AHEAD_MARGIN = 500f;

	private const float RECOVERY_LOOK_AHEAD_MARGIN = 100f;

	public static bool IsInWater(in FVectorDouble point)
	{
		if (WaterUtils.TryGetWaterSurfaceAndBottomDeltaZ(in point, out var surfaceDeltaZ, out var bottomDeltaZ, out var _) && surfaceDeltaZ >= 0.0)
		{
			return bottomDeltaZ <= 0.0;
		}
		return false;
	}

	public static bool TryClampPoint(CharacterActorComponent character, ref FVectorDouble point, float waterSurfaceMargin)
	{
		if (!TryGetCenterBounds(character, in point, waterSurfaceMargin, out var minZ, out var maxZ))
		{
			return false;
		}
		point.Z = MathUtils.Instance.Clamp(point.Z, minZ, maxZ);
		return true;
	}

	public static bool TryClampMoveDirection(CharacterActorComponent character, ref FVectorDouble direction, float waterSurfaceMargin, bool allowReturnToSafePoint = true, bool extraAhead = false)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble point = character.ActorLocation;
		bool flag = TryGetCenterBounds(character, in point, waterSurfaceMargin, out var minZ, out var maxZ);
		MonsterWaterMoveComponent component = ((EntityComponent)character).Entity.GetComponent<MonsterWaterMoveComponent>();
		if (flag)
		{
			if (component != null)
			{
				FVectorDouble value = point;
				value.Z = MathUtils.Instance.Clamp(point.Z, minZ, maxZ);
				component.SafeWaterLocation = value;
			}
			double num = maxZ + GetEffectiveWaterMargin(character, waterSurfaceMargin);
			double num2 = minZ - (double)character.ScaledHalfHeight;
			bool flag2 = false;
			if (point.Z >= maxZ)
			{
				double num3 = ((point.Z > num) ? (-0.5) : 0.0);
				if (direction.Z > num3)
				{
					direction.Z = num3;
					flag2 = true;
				}
			}
			else if (point.Z <= minZ)
			{
				double num4 = ((point.Z < num2) ? 0.5 : 0.0);
				if (direction.Z < num4)
				{
					direction.Z = num4;
					flag2 = true;
				}
			}
			if (flag2)
			{
				if (direction.SizeSquared() <= 1E-08)
				{
					direction = character.ActorForward;
					direction.Z = 0.0;
				}
				direction.Normalize(9.99999993922529E-09);
			}
			float num5 = character.ScaledRadius + 500f;
			FVectorDouble val = (ref direction) * (double)num5;
			FVectorDouble point2 = (ref point) + (ref val);
			if (!TryGetCenterBounds(character, in point2, waterSurfaceMargin, out var minZ2, out var maxZ2))
			{
				return false;
			}
			if (extraAhead)
			{
				val = (ref direction) * 100.0;
				return TryGetCenterBounds(character, (ref point2) + (ref val), waterSurfaceMargin, out maxZ2, out minZ2);
			}
			return true;
		}
		if (allowReturnToSafePoint)
		{
			Nullable val2 = component?.SafeWaterLocation;
			if (val2.HasValue)
			{
				FVectorDouble point3 = val2.GetValueOrDefault();
				if (!TryClampPoint(character, ref point3, waterSurfaceMargin))
				{
					Log.Instance.Warn((ELogModule)97, (ELogAuthor)116, "[WaterMove] 水域安全点不安全", new ReadOnlySpan<(string, object)>(("坐标: ", (object)point3)));
					component.SafeWaterLocation = null;
					return false;
				}
				component.SafeWaterLocation = point3;
				FVectorDouble val3 = (ref point3) - (ref point);
				if (val3.SizeSquared() <= 1E-08)
				{
					return false;
				}
				val3.Normalize(9.99999993922529E-09);
				direction = val3;
				return true;
			}
		}
		return false;
	}

	public static bool IsGroundPathInWater(List<FVectorDouble> path, CharacterActorComponent character, float waterSurfaceMargin)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (path.Count < 2)
		{
			return false;
		}
		foreach (FVectorDouble item in path)
		{
			if (!IsGroundPointInWater(item, character, waterSurfaceMargin))
			{
				return false;
			}
		}
		return true;
	}

	private static bool IsGroundPointInWater(in FVectorDouble groundPoint, CharacterActorComponent character, float waterSurfaceMargin)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		float scaledHalfHeight = character.ScaledHalfHeight;
		FVectorDouble point = groundPoint;
		point.Z += scaledHalfHeight;
		if (!WaterUtils.TryGetWaterSurfaceAndBottomDeltaZ(in point, out var surfaceDeltaZ, out var bottomDeltaZ, out var _))
		{
			return false;
		}
		if (bottomDeltaZ <= (double)(0f - scaledHalfHeight))
		{
			return surfaceDeltaZ >= GetEffectiveWaterMargin(character, waterSurfaceMargin);
		}
		return false;
	}

	public static bool TryGetCenterBounds(CharacterActorComponent character, in FVectorDouble point, float waterSurfaceMargin, out double minZ, out double maxZ)
	{
		minZ = 0.0;
		maxZ = 0.0;
		if (!WaterUtils.TryGetWaterSurfaceAndBottomDeltaZ(in point, out var surfaceDeltaZ, out var bottomDeltaZ, out var _))
		{
			return false;
		}
		minZ = point.Z + bottomDeltaZ + (double)character.ScaledHalfHeight;
		maxZ = point.Z + surfaceDeltaZ - GetEffectiveWaterMargin(character, waterSurfaceMargin);
		return minZ <= maxZ;
	}

	private static double GetEffectiveWaterMargin(CharacterActorComponent character, float waterSurfaceMargin)
	{
		return Math.Max(waterSurfaceMargin, character.ScaledHalfHeight + 20f);
	}
}
