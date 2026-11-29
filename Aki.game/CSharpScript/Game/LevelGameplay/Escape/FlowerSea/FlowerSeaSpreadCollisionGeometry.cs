using System;

namespace CSharpScript.Game.LevelGamePlay.Escape.FlowerSea;

internal class FlowerSeaSpreadCollisionGeometry
{
	private const double GeometryEpsilon = 0.001;

	private double ProgressInternal;

	public FlowerSeaConfig Config { get; }

	public double ForwardX { get; }

	public double ForwardY { get; }

	public double RightX { get; }

	public double RightY { get; }

	public double Progress => ProgressInternal;

	public double TotalTravel => Config.MaxDistance + Config.SideLead;

	public double NormalizedProgress
	{
		get
		{
			if (!(TotalTravel > 0.0))
			{
				return 0.0;
			}
			return ProgressInternal / TotalTravel;
		}
	}

	public double CenterFrontX => Clamp(ProgressInternal - (double)Config.SideLead, 0.0, Config.MaxDistance);

	public FlowerSeaSpreadCollisionGeometry(FlowerSeaConfig config)
	{
		Config = config;
		double num = config.Yaw * Math.PI / 180.0;
		ForwardX = Math.Cos(num);
		ForwardY = Math.Sin(num);
		RightX = 0.0 - ForwardY;
		RightY = ForwardX;
	}

	public bool Advance(double distance)
	{
		if (distance <= 0.0 || ProgressInternal >= TotalTravel)
		{
			return false;
		}
		SetProgress(ProgressInternal + distance);
		return true;
	}

	public void Reset()
	{
		SetProgress(0.0);
	}

	public void SetProgress(double progress)
	{
		double num = Clamp(progress, 0.0, TotalTravel);
		if (num != ProgressInternal)
		{
			ProgressInternal = num;
		}
	}

	public double FrontXAt(double localY)
	{
		float sideLead = Config.SideLead;
		if ((double)sideLead <= 0.001)
		{
			return ProgressInternal;
		}
		float halfWidth = Config.HalfWidth;
		double num = Clamp(localY, 0f - halfWidth, halfWidth);
		float num2 = (halfWidth * halfWidth + sideLead * sideLead) / (2f * sideLead);
		return ProgressInternal - (double)sideLead + (double)num2 - Math.Sqrt(Math.Max(0.0, (double)(num2 * num2) - num * num));
	}

	public void WorldToLocal(double worldX, double worldY, out double localX, out double localY)
	{
		double num = worldX - Config.OriginX;
		double num2 = worldY - Config.OriginY;
		localX = num * ForwardX + num2 * ForwardY;
		localY = num * RightX + num2 * RightY;
	}

	public void LocalToWorld(double localX, double localY, out double worldX, out double worldY)
	{
		worldX = Config.OriginX + localX * ForwardX + localY * RightX;
		worldY = Config.OriginY + localX * ForwardY + localY * RightY;
	}

	public bool IntersectsCircle(double localX, double localY, double radius)
	{
		if (ProgressInternal <= 0.001 || radius < 0.0)
		{
			return false;
		}
		float halfWidth = Config.HalfWidth;
		float maxDistance = Config.MaxDistance;
		double endX = Clamp(ProgressInternal, 0.0, maxDistance);
		if (localX >= 0.0 && localX <= (double)maxDistance && localY >= (double)(0f - halfWidth) && localY <= (double)halfWidth && localX <= Clamp(FrontXAt(localY), 0.0, maxDistance))
		{
			return true;
		}
		double num = radius * radius;
		if (PointSegmentDistanceSquared(localX, localY, 0.0, 0f - halfWidth, 0.0, halfWidth) <= num || PointSegmentDistanceSquared(localX, localY, 0.0, 0f - halfWidth, endX, 0f - halfWidth) <= num || PointSegmentDistanceSquared(localX, localY, 0.0, halfWidth, endX, halfWidth) <= num)
		{
			return true;
		}
		float sideLead = Config.SideLead;
		if ((double)sideLead <= 0.001)
		{
			double num2 = Clamp(ProgressInternal, 0.0, maxDistance);
			return PointSegmentDistanceSquared(localX, localY, num2, 0f - halfWidth, num2, halfWidth) <= num;
		}
		double frontArcRadius = GetFrontArcRadius();
		double centerX = ProgressInternal - (double)sideLead + frontArcRadius;
		double frontArcMinY = GetFrontArcMinY();
		double frontArcMaxY = GetFrontArcMaxY();
		if (DistanceSquaredToCircleArc(localX, localY, centerX, frontArcRadius, frontArcMinY, frontArcMaxY) <= num)
		{
			return true;
		}
		if (frontArcMaxY < (double)halfWidth)
		{
			if (!(PointSegmentDistanceSquared(localX, localY, maxDistance, 0f - halfWidth, maxDistance, 0.0 - frontArcMaxY) <= num))
			{
				return PointSegmentDistanceSquared(localX, localY, maxDistance, frontArcMaxY, maxDistance, halfWidth) <= num;
			}
			return true;
		}
		return false;
	}

	private double GetFrontArcRadius()
	{
		float sideLead = Config.SideLead;
		return (Config.HalfWidth * Config.HalfWidth + sideLead * sideLead) / (2f * sideLead);
	}

	private double GetFrontArcMinY()
	{
		if (ProgressInternal >= (double)Config.SideLead)
		{
			return 0.0;
		}
		return FindFrontArcYAtX(0.0);
	}

	private double GetFrontArcMaxY()
	{
		if (ProgressInternal <= (double)Config.MaxDistance)
		{
			return Config.HalfWidth;
		}
		return FindFrontArcYAtX(Config.MaxDistance);
	}

	private double FindFrontArcYAtX(double x)
	{
		double frontArcRadius = GetFrontArcRadius();
		double num = ProgressInternal - (double)Config.SideLead + frontArcRadius;
		double num2 = x - num;
		return Math.Sqrt(Math.Max(0.0, frontArcRadius * frontArcRadius - num2 * num2));
	}

	private static double DistanceSquaredToCircleArc(double pointX, double pointY, double centerX, double radius, double minY, double maxY)
	{
		double num = pointX - centerX;
		double num2 = Math.Sqrt(num * num + pointY * pointY);
		if (num2 > 0.001)
		{
			double num3 = centerX + num * radius / num2;
			double value = pointY * radius / num2;
			if (num3 <= centerX && Math.Abs(value) >= minY && Math.Abs(value) <= maxY)
			{
				double num4 = num2 - radius;
				return num4 * num4;
			}
		}
		double targetX = centerX - Math.Sqrt(Math.Max(0.0, radius * radius - minY * minY));
		double targetX2 = centerX - Math.Sqrt(Math.Max(0.0, radius * radius - maxY * maxY));
		return Math.Min(Math.Min(DistanceSquared(pointX, pointY, targetX, minY), DistanceSquared(pointX, pointY, targetX, 0.0 - minY)), Math.Min(DistanceSquared(pointX, pointY, targetX2, maxY), DistanceSquared(pointX, pointY, targetX2, 0.0 - maxY)));
	}

	private static double DistanceSquared(double pointX, double pointY, double targetX, double targetY)
	{
		double num = pointX - targetX;
		double num2 = pointY - targetY;
		return num * num + num2 * num2;
	}

	private double PointSegmentDistanceSquared(double pointX, double pointY, double startX, double startY, double endX, double endY)
	{
		double num = endX - startX;
		double num2 = endY - startY;
		double num3 = num * num + num2 * num2;
		if (num3 <= 2.220446049250313E-16)
		{
			double num4 = pointX - startX;
			double num5 = pointY - startY;
			return num4 * num4 + num5 * num5;
		}
		double num6 = Clamp(((pointX - startX) * num + (pointY - startY) * num2) / num3, 0.0, 1.0);
		double num7 = startX + num6 * num;
		double num8 = startY + num6 * num2;
		double num9 = pointX - num7;
		double num10 = pointY - num8;
		return num9 * num9 + num10 * num10;
	}

	private static double Clamp(double value, double min, double max)
	{
		return Math.Min(Math.Max(value, min), max);
	}
}
