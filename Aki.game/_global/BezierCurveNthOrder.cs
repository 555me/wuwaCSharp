using System;
using System.Collections.Generic;
using Aki.Config;

public class BezierCurveNthOrder
{
	private readonly Vector[] ControlPoints;

	private readonly int Order;

	private const int ARC_LENGTH_LUT_MIN_SEGMENTS = 1;

	private const double ARC_LENGTH_SEGMENT_LENGTH_EPSILON = 1E-10;

	public BezierCurveNthOrder(IntVector2D[] points)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (points == null || points.Length < 1)
		{
			throw new InvalidOperationException("贝塞尔曲线至少需要1个控制点");
		}
		ControlPoints = new Vector[points.Length];
		for (int i = 0; i < points.Length; i++)
		{
			IntVector2D val = points[i];
			ControlPoints[i] = Vector.Create((double)val.X, (double)val.Y, 0.0);
		}
		Order = points.Length - 1;
	}

	public BezierCurveNthOrder(IReadOnlyList<Vector> points)
	{
		if (points == null || points.Count < 1)
		{
			throw new InvalidOperationException("贝塞尔曲线至少需要1个控制点");
		}
		ControlPoints = new Vector[points.Count];
		for (int i = 0; i < points.Count; i++)
		{
			Vector val = points[i];
			ControlPoints[i] = Vector.Create(val.X, val.Y, 0.0);
		}
		Order = points.Count - 1;
	}

	public int GetPointCount()
	{
		return ControlPoints.Length;
	}

	public int GetOrder()
	{
		return Order;
	}

	public Vector GetPoint(double t)
	{
		if (t < 0.0 || t > 1.0)
		{
			throw new InvalidOperationException("参数 t 必须在 [0, 1] 范围内");
		}
		Vector[] array = new Vector[Order + 1];
		for (int i = 0; i <= Order; i++)
		{
			array[i] = Vector.Create(ControlPoints[i].X, ControlPoints[i].Y, 0.0);
		}
		for (int j = 1; j <= Order; j++)
		{
			for (int k = 0; k <= Order - j; k++)
			{
				array[k].X = (1.0 - t) * array[k].X + t * array[k + 1].X;
				array[k].Y = (1.0 - t) * array[k].Y + t * array[k + 1].Y;
			}
		}
		return array[0];
	}

	public Vector GetDerivative(double t)
	{
		if (Order == 0)
		{
			return Vector.Create(0.0, 0.0, 0.0);
		}
		List<Vector> list = new List<Vector>(Order);
		for (int i = 0; i < Order; i++)
		{
			list.Add(Vector.Create((double)Order * (ControlPoints[i + 1].X - ControlPoints[i].X), (double)Order * (ControlPoints[i + 1].Y - ControlPoints[i].Y), 0.0));
		}
		return new BezierCurveNthOrder(list).GetPoint(t);
	}

	public List<Vector> GetPoints(int segments = 100)
	{
		List<Vector> list = new List<Vector>(segments + 1);
		for (int i = 0; i <= segments; i++)
		{
			double t = (double)i / (double)segments;
			list.Add(GetPoint(t));
		}
		return list;
	}

	public static IBezierArcLengthLookup CreateArcLengthLookup(BezierCurveNthOrder curve, int segmentCount)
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
		return new BezierArcLengthLookup(array, array2, num2);
	}

	public static double GetParameterByArcLength(IBezierArcLengthLookup lookup, double arcLength)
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
