using System;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.StrictSplineMove;

internal static class StrictSplineMoveUtils
{
	internal const double DistanceTolerance = 0.01;

	internal static bool IsValidSpeed(double speed)
	{
		if (double.IsFinite(speed))
		{
			return speed >= 0.0;
		}
		return false;
	}

	internal static double ResolveSpeed(double configured, double previous)
	{
		if (!(configured > 0.0))
		{
			return previous;
		}
		return configured;
	}

	internal static double GetDuration(double length, double startSpeed, double endSpeed)
	{
		if (length <= 0.01)
		{
			return 0.0;
		}
		double num = startSpeed + endSpeed;
		if (!(num > 0.0) || !double.IsFinite(num))
		{
			return double.PositiveInfinity;
		}
		return 2.0 * length / num;
	}

	internal static double GetDistance(double length, double startSpeed, double endSpeed, double elapsed)
	{
		double duration = GetDuration(length, startSpeed, endSpeed);
		if (duration == 0.0)
		{
			return length;
		}
		if (!double.IsFinite(duration))
		{
			return 0.0;
		}
		double num = Math.Clamp(elapsed, 0.0, duration);
		return Math.Clamp(startSpeed * num + (endSpeed - startSpeed) * num * num / (2.0 * duration), 0.0, length);
	}

	internal static double GetSpeed(double startSpeed, double endSpeed, double elapsed, double duration)
	{
		if (!(duration <= 0.0))
		{
			return startSpeed + (endSpeed - startSpeed) * Math.Clamp(elapsed / duration, 0.0, 1.0);
		}
		return endSpeed;
	}

	internal static double GetEntryDistance(double nearest, double length, int direction, double gap, double height, double forwardSpeed, double downSpeed, double targetSpeed, bool loop = false)
	{
		if (gap <= 1.0)
		{
			return Math.Clamp(nearest, 0.0, length);
		}
		double num = Math.Max(1.0, (Math.Max(0.0, forwardSpeed) + targetSpeed) * 0.5);
		double num2 = gap / num;
		if (height > 0.01)
		{
			double num3 = Math.Max(0.0, downSpeed);
			double val = 2.0 * height / (Math.Sqrt(num3 * num3 + 1960.0 * height) + num3);
			num2 = Math.Max(num2, val);
		}
		double num4 = Math.Max(gap * 0.5, Math.Max(0.0, forwardSpeed) * num2);
		double num5 = nearest + (double)direction * num4;
		if (!loop || !(length > 0.01))
		{
			return Math.Clamp(num5, 0.0, length);
		}
		return (num5 % length + length) % length;
	}
}
