using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public static class SolarSchoolRadarOverlapUtil
{
	private const int SliceCount = 180;

	private const int MaxRetry = 30;

	public const double MarginPath = 0.06;

	public const double MarginEnd = 0.1;

	public const double MinGap = 0.22;

	public static double CalcProbability(IReadOnlyList<double> myRadii, IReadOnlyList<double> requireRadii)
	{
		double num = PolygonArea(requireRadii);
		if (num <= 9.99999993922529E-09)
		{
			return 0.0;
		}
		return Math.Clamp(IntersectionArea(myRadii, requireRadii) / num, 0.0, 1.0);
	}

	private static double IntersectionArea(IReadOnlyList<double> radiiA, IReadOnlyList<double> radiiB)
	{
		int count = radiiA.Count;
		if (count < 3 || radiiB.Count != count)
		{
			return 0.0;
		}
		double num = Math.PI * 2.0 / (double)count;
		double[] array = new double[count];
		double[] array2 = new double[count];
		for (int i = 0; i < count; i++)
		{
			double num2 = (double)i * num;
			array[i] = Math.Cos(num2);
			array2[i] = Math.Sin(num2);
		}
		double num3 = 0.0;
		List<Vector2D> list = new List<Vector2D>(3);
		List<Vector2D> list2 = new List<Vector2D>(3);
		for (int j = 0; j < count; j++)
		{
			int num4 = (j + 1) % count;
			list.Clear();
			list.Add(Vector2D.Create(0.0, 0.0));
			list.Add(Vector2D.Create(array[j] * radiiA[j], array2[j] * radiiA[j]));
			list.Add(Vector2D.Create(array[num4] * radiiA[num4], array2[num4] * radiiA[num4]));
			list2.Clear();
			list2.Add(Vector2D.Create(0.0, 0.0));
			list2.Add(Vector2D.Create(array[j] * radiiB[j], array2[j] * radiiB[j]));
			list2.Add(Vector2D.Create(array[num4] * radiiB[num4], array2[num4] * radiiB[num4]));
			List<Vector2D> poly = ClipConvex(list, list2);
			num3 += ShoelaceAbs(poly);
		}
		return num3;
	}

	private static double PolygonArea(IReadOnlyList<double> radii)
	{
		int count = radii.Count;
		if (count < 3)
		{
			return 0.0;
		}
		double num = Math.Sin(Math.PI * 2.0 / (double)count);
		double num2 = 0.0;
		for (int i = 0; i < count; i++)
		{
			int index = (i + 1) % count;
			num2 += 0.5 * radii[i] * radii[index] * num;
		}
		return num2;
	}

	private static List<Vector2D> ClipConvex(List<Vector2D> subject, List<Vector2D> clip)
	{
		List<Vector2D> list = new List<Vector2D>(subject);
		int count = clip.Count;
		for (int i = 0; i < count; i++)
		{
			if (list.Count == 0)
			{
				break;
			}
			Vector2D a = clip[i];
			Vector2D b = clip[(i + 1) % count];
			List<Vector2D> list2 = list;
			list = new List<Vector2D>(list2.Count + 2);
			Vector2D p = list2[list2.Count - 1];
			bool flag = Inside(a, b, p);
			for (int j = 0; j < list2.Count; j++)
			{
				Vector2D val = list2[j];
				bool flag2 = Inside(a, b, val);
				if (flag2)
				{
					if (!flag)
					{
						list.Add(Intersect(a, b, p, val));
					}
					list.Add(val);
				}
				else if (flag)
				{
					list.Add(Intersect(a, b, p, val));
				}
				p = val;
				flag = flag2;
			}
		}
		return list;
	}

	private static bool Inside(Vector2D a, Vector2D b, Vector2D p)
	{
		return (b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X) >= -9.99999993922529E-09;
	}

	private static Vector2D Intersect(Vector2D a, Vector2D b, Vector2D p, Vector2D q)
	{
		double num = b.Y - a.Y;
		double num2 = a.X - b.X;
		double num3 = num * a.X + num2 * a.Y;
		double num4 = q.Y - p.Y;
		double num5 = p.X - q.X;
		double num6 = num4 * p.X + num5 * p.Y;
		double num7 = num * num5 - num4 * num2;
		if (Math.Abs(num7) < 9.99999993922529E-09)
		{
			return Vector2D.Create(q.X, q.Y);
		}
		return Vector2D.Create((num5 * num3 - num2 * num6) / num7, (num * num6 - num4 * num3) / num7);
	}

	private static double ShoelaceAbs(List<Vector2D> poly)
	{
		if (poly.Count < 3)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = 0; i < poly.Count; i++)
		{
			Vector2D val = poly[i];
			Vector2D val2 = poly[(i + 1) % poly.Count];
			num += val.X * val2.Y - val2.X * val.Y;
		}
		return Math.Abs(num) * 0.5;
	}

	public static List<(double Theta, double Dist)> SamplePoints(IReadOnlyList<float> radiiA, IReadOnlyList<float> radiiB, ERadarSampleRegion region, int count, double margin, double minGap, Random rng, double startAngleRad, IReadOnlyList<(double Theta, double Dist)>? avoid = null)
	{
		List<(double, double)> list = new List<(double, double)>(count);
		int count2 = radiiA.Count;
		if (count2 < 3 || radiiB.Count != count2 || count <= 0)
		{
			return list;
		}
		double sector = Math.PI * 2.0 / (double)count2;
		double num = Math.PI / 90.0;
		double[] array = new double[180];
		double[] array2 = new double[180];
		double[] array3 = new double[180];
		double num2 = 0.0;
		for (int i = 0; i < 180; i++)
		{
			double ang = ((double)i + 0.5) * num;
			double num3 = RadialMax(radiiA, ang, sector);
			double num4 = RadialMax(radiiB, ang, sector);
			double num5;
			double num6;
			switch (region)
			{
			case ERadarSampleRegion.AOnly:
				num5 = num4 + margin;
				num6 = num3 - margin;
				break;
			case ERadarSampleRegion.Overlap:
				num5 = margin;
				num6 = Math.Min(num3, num4) - margin;
				break;
			default:
				num5 = margin;
				num6 = num3 - margin;
				break;
			}
			array[i] = num5;
			array2[i] = num6;
			num2 = (array3[i] = num2 + ((num6 > num5) ? (num6 * num6 - num5 * num5) : 0.0));
		}
		if (num2 <= 9.99999993922529E-09)
		{
			return list;
		}
		for (int j = 0; j < count; j++)
		{
			(double, double) item = default;
			double num7 = -1.0;
			for (int k = 0; k < 30; k++)
			{
				int num8 = PickSlice(array3, num2, rng);
				double num9 = (double)num8 * num + rng.NextDouble() * num;
				double num10 = array[num8] * array[num8];
				double item2 = Math.Sqrt(num10 + rng.NextDouble() * (array2[num8] * array2[num8] - num10));
				(double, double) tuple = (startAngleRad + num9, item2);
				double num11 = Math.Min(NearestDist(list, tuple), NearestDist(avoid, tuple));
				if (num11 >= minGap)
				{
					item = tuple;
					break;
				}
				if (num11 > num7)
				{
					item = tuple;
					num7 = num11;
				}
			}
			list.Add(item);
		}
		return list;
	}

	public static double GetRadialBoundary(IReadOnlyList<float> radii, double theta, double startAngleRad)
	{
		int count = radii.Count;
		if (count < 3)
		{
			return 0.0;
		}
		double sector = Math.PI * 2.0 / (double)count;
		double num = (theta - startAngleRad) % (Math.PI * 2.0);
		if (num < 0.0)
		{
			num += Math.PI * 2.0;
		}
		return RadialMax(radii, num, sector);
	}

	private static double RadialMax(IReadOnlyList<float> radii, double ang, double sector)
	{
		int count = radii.Count;
		int num = (int)(ang / sector) % count;
		int num2 = (num + 1) % count;
		double num3 = Math.Cos(ang);
		double num4 = Math.Sin(ang);
		double num5 = (double)num * sector;
		double num6 = (double)num2 * sector;
		double num7 = Math.Cos(num5) * (double)radii[num];
		double num8 = Math.Sin(num5) * (double)radii[num];
		double num9 = Math.Cos(num6) * (double)radii[num2];
		double num10 = Math.Sin(num6) * (double)radii[num2];
		double num11 = num9 - num7;
		double num12 = num10 - num8;
		double num13 = num3 * num12 - num4 * num11;
		if (Math.Abs(num13) < 9.99999993922529E-09)
		{
			double num14 = (ang - num5) / sector;
			return (double)radii[num] + (double)(radii[num2] - radii[num]) * num14;
		}
		return Math.Max((num7 * num12 - num8 * num11) / num13, 0.0);
	}

	private static int PickSlice(double[] cum, double total, Random rng)
	{
		double num = rng.NextDouble() * total;
		int num2 = 0;
		int num3 = cum.Length - 1;
		while (num2 < num3)
		{
			int num4 = num2 + num3 >> 1;
			if (cum[num4] < num)
			{
				num2 = num4 + 1;
			}
			else
			{
				num3 = num4;
			}
		}
		return num2;
	}

	private static double NearestDist(IReadOnlyList<(double Theta, double Dist)>? pts, (double Theta, double Dist) p)
	{
		if (pts == null || pts.Count == 0)
		{
			return double.MaxValue;
		}
		double num = Math.Cos(p.Theta) * p.Dist;
		double num2 = Math.Sin(p.Theta) * p.Dist;
		double num3 = double.MaxValue;
		foreach (var pt in pts)
		{
			double num4 = Math.Cos(pt.Theta) * pt.Dist - num;
			double num5 = Math.Sin(pt.Theta) * pt.Dist - num2;
			num3 = Math.Min(num3, num4 * num4 + num5 * num5);
		}
		return Math.Sqrt(num3);
	}
}
