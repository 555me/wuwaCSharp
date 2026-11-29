using System;
using System.Collections.Generic;
using Aki.Config;

public class CatmullRomCurve
{
	private readonly Vector[] ControlPoints;

	private readonly int SegmentCount;

	private const int ARC_LENGTH_LUT_MIN_SEGMENTS = 1;

	private const double ARC_LENGTH_SEGMENT_LENGTH_EPSILON = 1E-10;

	private const double CENTRIPETAL_ALPHA = 0.5;

	private const double NUMERIC_DERIVATIVE_STEP = 0.001;

	private const double PARAM_DENOMINATOR_EPSILON = 1E-12;

	public CatmullRomCurve(IntVector2D[] points)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (points == null || points.Length < 2)
		{
			throw new InvalidOperationException("Catmull-Rom 曲线至少需要 2 个控制点");
		}
		ControlPoints = new Vector[points.Length];
		for (int i = 0; i < points.Length; i++)
		{
			IntVector2D val = points[i];
			ControlPoints[i] = Vector.Create((double)val.X, (double)val.Y, 0.0);
		}
		SegmentCount = ControlPoints.Length - 1;
	}

	public CatmullRomCurve(IReadOnlyList<Vector> points)
	{
		if (points == null || points.Count < 2)
		{
			throw new InvalidOperationException("Catmull-Rom 曲线至少需要 2 个控制点");
		}
		ControlPoints = new Vector[points.Count];
		for (int i = 0; i < points.Count; i++)
		{
			Vector val = points[i];
			ControlPoints[i] = Vector.Create(val.X, val.Y, 0.0);
		}
		SegmentCount = ControlPoints.Length - 1;
	}

	public int GetPointCount()
	{
		return ControlPoints.Length;
	}

	public int GetSegmentCount()
	{
		return SegmentCount;
	}

	public Vector GetPoint(double t)
	{
		if (t < 0.0 || t > 1.0)
		{
			throw new InvalidOperationException("参数 t 必须在 [0, 1] 范围内");
		}
		if (ControlPoints.Length == 2)
		{
			Vector val = ControlPoints[0];
			Vector val2 = ControlPoints[1];
			return Vector.Create(val.X + (val2.X - val.X) * t, val.Y + (val2.Y - val.Y) * t, 0.0);
		}
		int segmentCount = SegmentCount;
		int num = (int)Math.Floor(t * (double)segmentCount);
		if (num >= segmentCount)
		{
			num = segmentCount - 1;
		}
		double localT = t * (double)segmentCount - (double)num;
		return EvaluateSegment(num, localT);
	}

	public Vector GetDerivative(double t)
	{
		double t2 = Math.Max(0.0, t - 0.001);
		double t3 = Math.Min(1.0, t + 0.001);
		Vector point = GetPoint(t2);
		Vector point2 = GetPoint(t3);
		return Vector.Create(point2.X - point.X, point2.Y - point.Y, 0.0);
	}

	public List<Vector> GetPoints(int segments = 100)
	{
		List<Vector> list = new List<Vector>(segments + 1);
		for (int i = 0; i <= segments; i++)
		{
			list.Add(GetPoint((double)i / (double)segments));
		}
		return list;
	}

	private Vector EvaluateSegment(int segmentIndex, double localT)
	{
		Vector[] controlPoints = ControlPoints;
		int num = controlPoints.Length - 1;
		Vector val = controlPoints[segmentIndex];
		Vector val2 = controlPoints[segmentIndex + 1];
		Vector val3 = ((segmentIndex == 0) ? Vector.Create(2.0 * val.X - val2.X, 2.0 * val.Y - val2.Y, 0.0) : controlPoints[segmentIndex - 1]);
		Vector val4 = ((segmentIndex + 2 > num) ? Vector.Create(2.0 * val2.X - val.X, 2.0 * val2.Y - val.Y, 0.0) : controlPoints[segmentIndex + 2]);
		double num2 = 0.0;
		double num3 = num2 + Math.Pow(Distance(val3, val), 0.5);
		double num4 = num3 + Math.Pow(Distance(val, val2), 0.5);
		double t = num4 + Math.Pow(Distance(val2, val4), 0.5);
		double t2 = num3 + (num4 - num3) * localT;
		Vector p = LinearInterp(val3, val, num2, num3, t2);
		Vector val5 = LinearInterp(val, val2, num3, num4, t2);
		Vector p2 = LinearInterp(val2, val4, num4, t, t2);
		Vector p3 = LinearInterp(p, val5, num2, num4, t2);
		Vector p4 = LinearInterp(val5, p2, num3, t, t2);
		return LinearInterp(p3, p4, num3, num4, t2);
	}

	private Vector LinearInterp(Vector p0, Vector p1, double t0, double t1, double t)
	{
		double num = t1 - t0;
		if (Math.Abs(num) < 1E-12)
		{
			return Vector.Create(p0.X, p0.Y, 0.0);
		}
		double num2 = (t1 - t) / num;
		double num3 = (t - t0) / num;
		return Vector.Create(num2 * p0.X + num3 * p1.X, num2 * p0.Y + num3 * p1.Y, 0.0);
	}

	private double Distance(Vector v0, Vector v1)
	{
		double num = v1.X - v0.X;
		double num2 = v1.Y - v0.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	public static ICatmullRomArcLengthLookup CreateArcLengthLookup(CatmullRomCurve curve, int segmentCount)
	{
		int num = Math.Max(1, (int)Math.Floor((double)segmentCount));
		double[] array = new double[num + 1];
		double[] array2 = new double[num + 1];
		double num2 = 0.0;
		array2[0] = 0.0;
		array[0] = 0.0;
		Vector point = curve.GetPoint(0.0);
		double x = point.X;
		double y = point.Y;
		for (int i = 1; i <= num; i++)
		{
			double num3 = (double)i / (double)num;
			Vector point2 = curve.GetPoint(num3);
			double num4 = point2.X - x;
			double num5 = point2.Y - y;
			num2 = (array2[i] = num2 + Math.Sqrt(num4 * num4 + num5 * num5));
			array[i] = num3;
			x = point2.X;
			y = point2.Y;
		}
		return new CatmullRomArcLengthLookup(array, array2, num2);
	}

	public static double GetParameterByArcLength(ICatmullRomArcLengthLookup lookup, double arcLength)
	{
		if (lookup.TotalLength <= 1E-10 || lookup.ParamSamples.Count < 2)
		{
			return 0.0;
		}
		double num = Math.Min(Math.Max(arcLength, 0.0), lookup.TotalLength);
		if (num <= 0.0)
		{
			return 0.0;
		}
		if (num >= lookup.TotalLength)
		{
			return 1.0;
		}
		int num2 = 0;
		int num3 = lookup.CumulativeArcLengths.Count - 1;
		while (num2 < num3)
		{
			int num4 = (num2 + num3 + 1) / 2;
			if (lookup.CumulativeArcLengths[num4] <= num)
			{
				num2 = num4;
			}
			else
			{
				num3 = num4 - 1;
			}
		}
		int num5 = num2;
		if (num5 >= lookup.ParamSamples.Count - 1)
		{
			return 1.0;
		}
		double num6 = lookup.CumulativeArcLengths[num5];
		double num7 = lookup.CumulativeArcLengths[num5 + 1] - num6;
		double num8 = ((num7 > 1E-10) ? ((num - num6) / num7) : 0.0);
		return lookup.ParamSamples[num5] + num8 * (lookup.ParamSamples[num5 + 1] - lookup.ParamSamples[num5]);
	}
}
