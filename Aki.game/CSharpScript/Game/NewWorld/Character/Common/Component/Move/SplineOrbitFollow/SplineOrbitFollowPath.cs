using System;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.Utils;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.SplineOrbitFollow;

internal sealed class SplineOrbitFollowPath
{
	private readonly record struct ProfilePoint(double Distance, SplineOrbitFollowPoint Point);

	private struct Frame
	{
		internal DVector Tangent;

		internal DVector Up;

		internal double TwistToNext;

		internal bool Vertical;

		internal bool InterpolateNext;
	}

	private readonly record struct DVector(double X, double Y, double Z)
	{
		internal bool IsFinite
		{
			get
			{
				if (double.IsFinite(X) && double.IsFinite(Y))
				{
					return double.IsFinite(Z);
				}
				return false;
			}
		}

		internal double SizeSquared => X * X + Y * Y + Z * Z;

		internal static DVector From(Vector value)
		{
			return new DVector(value.X, value.Y, value.Z);
		}

		internal void Write(Vector value)
		{
			value.X = X;
			value.Y = Y;
			value.Z = Z;
		}

		internal static double Dot(DVector a, DVector b)
		{
			return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
		}

		internal static DVector Cross(DVector a, DVector b)
		{
			return new DVector(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
		}

		internal bool TryNormalize(out DVector result)
		{
			double num = Math.Max(Math.Abs(X), Math.Max(Math.Abs(Y), Math.Abs(Z)));
			if (!IsFinite || num <= 1E-12)
			{
				result = default;
				return false;
			}
			DVector dVector = new DVector(X / num, Y / num, Z / num);
			result = dVector * (1.0 / Math.Sqrt(dVector.SizeSquared));
			return true;
		}

		public static DVector operator +(DVector a, DVector b)
		{
			return new DVector(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
		}

		public static DVector operator -(DVector a, DVector b)
		{
			return new DVector(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
		}

		public static DVector operator *(DVector value, double scale)
		{
			return new DVector(value.X * scale, value.Y * scale, value.Z * scale);
		}
	}

	private const double DistanceEpsilon = 1E-06;

	private const double VerticalProjectionSquared = 0.01;

	private const double DegreesToRadians = Math.PI / 180.0;

	private readonly SplineCurve curve;

	private readonly ProfilePoint[] points;

	private readonly Frame[] frames;

	private readonly Vector beforeScratch = Vector.Create();

	private readonly Vector afterScratch = Vector.Create();

	internal double Length { get; }

	private SplineOrbitFollowPath(SplineCurve curve, double length, ProfilePoint[] points, Frame[] frames)
	{
		this.curve = curve;
		Length = length;
		this.points = points;
		this.frames = frames;
	}

	internal static SplineOrbitFollowPath? Load(SplineOrbitFollowConfig config)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		if (config.Points == null || config.Points.Count == 0)
		{
			return null;
		}
		SplineCurve val = SplineMoveUtils.LoadWorldSpline(config.SplineId);
		if (val == null)
		{
			return null;
		}
		foreach (InterpCurvePointVector item in val.Position)
		{
			if ((int)item.InterpMode == 2)
			{
				return null;
			}
		}
		double num = val.GetSplineLength();
		if (num <= 1E-06)
		{
			return null;
		}
		ProfilePoint[] array = new ProfilePoint[config.Points.Count];
		for (int i = 0; i < array.Length; i++)
		{
			SplineOrbitFollowPoint point = config.Points[i];
			if (point.SplinePointIndex < 0 || point.SplinePointIndex >= val.Position.Count || !double.IsFinite(point.Radius) || point.Radius < 0.0 || !double.IsFinite(point.Angle) || !double.IsFinite(point.ForwardOffset))
			{
				return null;
			}
			double num2 = val.GetDistanceAlongSplineAtSplinePoint(point.SplinePointIndex);
			if (!double.IsFinite(num2) || num2 < 0.0 || num2 > num + 1E-06)
			{
				return null;
			}
			array[i] = new ProfilePoint(Math.Min(num2, num), point);
		}
		Array.Sort(array, (ProfilePoint left, ProfilePoint right) => left.Distance.CompareTo(right.Distance));
		for (int num3 = 1; num3 < array.Length; num3++)
		{
			if (array[num3].Distance - array[num3 - 1].Distance <= 1E-06)
			{
				return null;
			}
		}
		Frame[] array2 = BuildFrames(val, num);
		if (array2 != null)
		{
			return new SplineOrbitFollowPath(val, num, array, array2);
		}
		return null;
	}

	internal bool TryGetClosestSplineProgress(Vector worldLocation, out double distance, out int pointIndex)
	{
		distance = 0.0;
		pointIndex = -1;
		if (!SplineMoveUtils.IsFinite(worldLocation))
		{
			return false;
		}
		float num = curve.FindInputKeyClosestToWorldLocation(worldLocation);
		if (!float.IsFinite(num))
		{
			return false;
		}
		distance = curve.GetDistanceAlongSplineAtSplineInputKey(num);
		if (!double.IsFinite(distance) || distance < 0.0)
		{
			return false;
		}
		if (distance > 0.0)
		{
			pointIndex = curve.GetNearestPositionIndexAtInputKey(num);
		}
		return true;
	}

	internal bool Evaluate(double distance, Vector location, Vector tangent, Vector up)
	{
		if (!double.IsFinite(distance))
		{
			return false;
		}
		distance = Math.Clamp(distance, 0.0, Length);
		curve.GetWorldLocationAtDistanceAlongSpline((float)distance, location);
		if (!DVector.From(location).IsFinite || !ReadTangent(curve, distance, Length, tangent, beforeScratch, afterScratch, out var direction))
		{
			return false;
		}
		double num = distance / Length * (double)(frames.Length - 1);
		int num2 = Math.Min((int)num, frames.Length - 2);
		double num3 = num - (double)num2;
		Frame frame = frames[num2];
		DVector dVector = ProjectWorldUp(direction);
		if (frame.InterpolateNext || !dVector.TryNormalize(out var result))
		{
			result = Transport(frame.Up, frame.Tangent, direction);
			result = RotateUp(result, direction, frame.TwistToNext * num3);
		}
		GetParameters(distance, out var radius, out var angle, out var offset);
		double num4 = angle % 360.0 * (Math.PI / 180.0);
		double num5 = Math.Cos(num4);
		double num6 = Math.Sin(num4);
		DVector dVector2 = DVector.Cross(result, direction);
		location.X += offset * direction.X + radius * (num5 * result.X + num6 * dVector2.X);
		location.Y += offset * direction.Y + radius * (num5 * result.Y + num6 * dVector2.Y);
		location.Z += offset * direction.Z + radius * (num5 * result.Z + num6 * dVector2.Z);
		direction.Write(tangent);
		result.Write(up);
		return DVector.From(location).IsFinite;
	}

	internal void GetDebugSample(double distance, Vector center, out double radius, out double angle, out double offset)
	{
		distance = Math.Clamp(distance, 0.0, Length);
		curve.GetWorldLocationAtDistanceAlongSpline((float)distance, center);
		GetParameters(distance, out radius, out angle, out offset);
	}

	private void GetParameters(double distance, out double radius, out double angle, out double offset)
	{
		int num = 0;
		int num2 = points.Length - 1;
		if (distance <= points[num].Distance)
		{
			num2 = num;
		}
		else if (distance >= points[num2].Distance)
		{
			num = num2;
		}
		else
		{
			while (num2 - num > 1)
			{
				int num3 = num + (num2 - num) / 2;
				if (points[num3].Distance <= distance)
				{
					num = num3;
				}
				else
				{
					num2 = num3;
				}
			}
		}
		ProfilePoint profilePoint = points[num];
		ProfilePoint profilePoint2 = points[num2];
		double alpha = ((num == num2) ? 0.0 : ((distance - profilePoint.Distance) / (profilePoint2.Distance - profilePoint.Distance)));
		radius = Lerp(profilePoint.Point.Radius, profilePoint2.Point.Radius, alpha);
		angle = Lerp(profilePoint.Point.Angle, profilePoint2.Point.Angle, alpha);
		offset = Lerp(profilePoint.Point.ForwardOffset, profilePoint2.Point.ForwardOffset, alpha);
	}

	private static double Lerp(double a, double b, double alpha)
	{
		if (!(alpha <= 0.0))
		{
			if (!(alpha >= 1.0))
			{
				return a * (1.0 - alpha) + b * alpha;
			}
			return b;
		}
		return a;
	}

	private static Frame[]? BuildFrames(SplineCurve curve, double length)
	{
		int num = (int)Math.Clamp(Math.Max((double)curve.Position.Count * 16.0 + 1.0, Math.Ceiling(length / 100.0) + 1.0), 65.0, 2049.0);
		Frame[] array = new Frame[num];
		Vector output = Vector.Create();
		Vector before = Vector.Create();
		Vector after = Vector.Create();
		for (int i = 0; i < num; i++)
		{
			if (!ReadTangent(curve, length * (double)i / (double)(num - 1), length, output, before, after, out var direction))
			{
				return null;
			}
			DVector dVector = ProjectWorldUp(direction);
			bool flag = dVector.SizeSquared < 0.01;
			DVector up;
			if (!flag && dVector.TryNormalize(out var result))
			{
				up = result;
			}
			else
			{
				up = ((i == 0) ? Perpendicular(direction) : Transport(array[i - 1].Up, array[i - 1].Tangent, direction));
			}
			array[i] = new Frame
			{
				Tangent = direction,
				Up = up,
				Vertical = flag
			};
		}
		for (int j = 0; j < num; j++)
		{
			if (array[j].Vertical)
			{
				int num2 = Math.Max(j - 1, 0);
				for (; j + 1 < num && array[j + 1].Vertical; j++)
				{
				}
				int num3 = Math.Min(j + 1, num - 1);
				DVector up2 = array[num3].Up;
				for (int k = num2 + 1; k <= num3; k++)
				{
					array[k].Up = Transport(array[k - 1].Up, array[k - 1].Tangent, array[k].Tangent);
				}
				double num4 = (array[num3].Vertical ? 0.0 : SignedAngle(array[num3].Up, up2, array[num3].Tangent));
				for (int l = num2; l < num3; l++)
				{
					array[l].InterpolateNext = true;
				}
				for (int m = num2 + 1; m <= num3; m++)
				{
					array[m].Up = RotateUp(array[m].Up, array[m].Tangent, num4 * (double)(m - num2) / (double)(num3 - num2));
				}
				if (!array[num3].Vertical)
				{
					array[num3].Up = up2;
				}
			}
		}
		for (int n = 0; n + 1 < num; n++)
		{
			DVector dVector2 = Transport(array[n].Up, array[n].Tangent, array[n + 1].Tangent);
			array[n].TwistToNext = SignedAngle(dVector2, array[n + 1].Up, array[n + 1].Tangent);
			array[n].InterpolateNext |= DVector.Dot(dVector2, array[n + 1].Up) < 0.0;
		}
		return array;
	}

	private static bool ReadTangent(SplineCurve curve, double distance, double length, Vector output, Vector before, Vector after, out DVector direction)
	{
		curve.GetTangentAtDistanceAlongSpline((float)distance, (ESplineCoordinateSpace)1, output);
		if (DVector.From(output).TryNormalize(out direction))
		{
			return true;
		}
		double num = Math.Max(0.01, Math.Min(1.0, length / 1024.0));
		curve.GetWorldLocationAtDistanceAlongSpline((float)Math.Max(0.0, distance - num), before);
		curve.GetWorldLocationAtDistanceAlongSpline((float)Math.Min(length, distance + num), after);
		return (DVector.From(after) - DVector.From(before)).TryNormalize(out direction);
	}

	private static DVector ProjectWorldUp(DVector tangent)
	{
		return new DVector(0.0, 0.0, 1.0) - tangent * tangent.Z;
	}

	private static DVector Perpendicular(DVector tangent)
	{
		DVector dVector = ((Math.Abs(tangent.X) < 0.8) ? new DVector(1.0, 0.0, 0.0) : new DVector(0.0, 1.0, 0.0));
		(dVector - tangent * DVector.Dot(dVector, tangent)).TryNormalize(out var result);
		return result;
	}

	private static DVector Transport(DVector up, DVector from, DVector to)
	{
		double num = Math.Clamp(DVector.Dot(from, to), -1.0, 1.0);
		DVector dVector = up;
		if (num > -0.99999999)
		{
			DVector a = DVector.Cross(from, to);
			DVector dVector2 = DVector.Cross(a, up);
			dVector += dVector2 + DVector.Cross(a, dVector2) * (1.0 / (1.0 + num));
		}
		if (!(dVector - to * DVector.Dot(dVector, to)).TryNormalize(out var result))
		{
			return Perpendicular(to);
		}
		return result;
	}

	private static double SignedAngle(DVector from, DVector to, DVector tangent)
	{
		double num = Math.Clamp(DVector.Dot(from, to), -1.0, 1.0);
		double num2 = DVector.Dot(DVector.Cross(from, tangent), to);
		if (!(num < 0.0) || !(Math.Abs(num2) < 1E-10))
		{
			return Math.Atan2(num2, num);
		}
		return Math.PI;
	}

	private static DVector RotateUp(DVector up, DVector tangent, double radians)
	{
		return up * Math.Cos(radians) + DVector.Cross(up, tangent) * Math.Sin(radians);
	}
}
