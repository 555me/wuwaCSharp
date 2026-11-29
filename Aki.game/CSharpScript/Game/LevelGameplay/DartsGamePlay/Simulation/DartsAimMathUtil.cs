using System;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

public static class DartsAimMathUtil
{
	private const float EPSILON = 1E-06f;

	public static float Length(DartsVector2 value)
	{
		return MathF.Sqrt(value.X * value.X + value.Y * value.Y);
	}

	public static DartsVector2 Normalize(DartsVector2 value, DartsVector2 fallback)
	{
		float num = Length(value);
		if (!(num > 1E-06f))
		{
			return fallback;
		}
		return new DartsVector2(value.X / num, value.Y / num);
	}

	public static DartsVector2 ClampToCircle(DartsVector2 value, float radius)
	{
		float num = Length(value);
		if (num <= radius || num <= 1E-06f)
		{
			return value;
		}
		float num2 = radius / num;
		return new DartsVector2(value.X * num2, value.Y * num2);
	}

	public static bool ApplyRadialDeadZone(float axisX, float axisY, float deadZone, out DartsVector2 direction, out float normalizedMagnitude)
	{
		float num = MathF.Sqrt(axisX * axisX + axisY * axisY);
		if (num <= deadZone || num <= 1E-06f)
		{
			direction = new DartsVector2(0f, 0f);
			normalizedMagnitude = 0f;
			return false;
		}
		direction = new DartsVector2(axisX / num, axisY / num);
		normalizedMagnitude = Math.Clamp((num - deadZone) / (1f - deadZone), 0f, 1f);
		return true;
	}

	public static float DistanceToCircleBoundary(DartsVector2 origin, DartsVector2 direction, float radius)
	{
		float num = origin.X * direction.X + origin.Y * direction.Y;
		float num2 = origin.X * origin.X + origin.Y * origin.Y;
		float x = MathF.Max(0f, num * num + radius * radius - num2);
		return MathF.Max(0f, 0f - num + MathF.Sqrt(x));
	}

	public static DartsVector2 MoveToward(DartsVector2 current, DartsVector2 target, float maxDistance)
	{
		float num = target.X - current.X;
		float num2 = target.Y - current.Y;
		float num3 = MathF.Sqrt(num * num + num2 * num2);
		if (num3 <= maxDistance || num3 <= 1E-06f)
		{
			return target;
		}
		float num4 = maxDistance / num3;
		return new DartsVector2(current.X + num * num4, current.Y + num2 * num4);
	}

	public static DartsVector2 Lerp(DartsVector2 from, DartsVector2 to, float weight)
	{
		return new DartsVector2(from.X + (to.X - from.X) * weight, from.Y + (to.Y - from.Y) * weight);
	}

	public static float SmoothStep(float edgeStart, float edgeEnd, float value)
	{
		if (edgeEnd <= edgeStart)
		{
			return (value >= edgeEnd) ? 1 : 0;
		}
		float num = Math.Clamp((value - edgeStart) / (edgeEnd - edgeStart), 0f, 1f);
		return num * num * (3f - 2f * num);
	}

	public static DartsVector2 Rotate(DartsVector2 value, float radians)
	{
		float num = MathF.Cos(radians);
		float num2 = MathF.Sin(radians);
		return new DartsVector2(value.X * num - value.Y * num2, value.X * num2 + value.Y * num);
	}

	public static DartsVector2 RotateTowards(DartsVector2 current, DartsVector2 target, float maxRadians)
	{
		DartsVector2 dartsVector = Normalize(current, new DartsVector2(1f, 0f));
		DartsVector2 result = Normalize(target, dartsVector);
		if (MathF.Acos(Math.Clamp(dartsVector.X * result.X + dartsVector.Y * result.Y, -1f, 1f)) <= maxRadians)
		{
			return result;
		}
		float num = dartsVector.X * result.Y - dartsVector.Y * result.X;
		return Rotate(dartsVector, (float)((!(num < 0f)) ? 1 : (-1)) * maxRadians);
	}

	public static DartsVector2 Reflect(DartsVector2 direction, DartsVector2 normal)
	{
		DartsVector2 dartsVector = Normalize(normal, new DartsVector2(1f, 0f));
		float num = direction.X * dartsVector.X + direction.Y * dartsVector.Y;
		return Normalize(new DartsVector2(direction.X - 2f * num * dartsVector.X, direction.Y - 2f * num * dartsVector.Y), new DartsVector2(0f - dartsVector.X, 0f - dartsVector.Y));
	}
}
