using System;
using Aki.Common.Common;
using UnrealEngine;
using UnrealEngine.Bulitin.Utils;
using UnrealEngine.Extension;

[Obsolete("手写数学库已废弃，请改用 UnrealEngine.FVector2DDouble")]
public class Vector2D : IVector2D, IClearable, ILogFormattedPrint
{
	public double X;

	public double Y;

	public static readonly FVector2D ZeroVector = new FVector2D(0f, 0f);

	public static readonly FVector2D UnitVector = new FVector2D(1f, 1f);

	public static readonly FVector2D Unit45Deg = new FVector2D((float)Math.Sqrt(0.5), (float)Math.Sqrt(0.5));

	double IVector2D.X
	{
		get
		{
			return X;
		}
		set
		{
			X = value;
		}
	}

	double IVector2D.Y
	{
		get
		{
			return Y;
		}
		set
		{
			Y = value;
		}
	}

	[Obsolete("迁移期隐式转换：请确认不在每帧热点路径上")]
	public static implicit operator FVector2DDouble(Vector2D v)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (v != null)
		{
			return new FVector2DDouble(v.X, v.Y);
		}
		return default;
	}

	[Obsolete("迁移期隐式转换：请确认不在每帧热点路径上")]
	public static implicit operator Vector2D(FVector2DDouble v)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return Create(v.X, v.Y);
	}

	public Vector2D()
	{
	}

	public Vector2D(double inX, double inY)
	{
		X = inX;
		Y = inY;
	}

	public void FromUeVector2D(IVector2D inV)
	{
		X = inV.X;
		Y = inV.Y;
	}

	public static Vector2D Create(double x, double y)
	{
		return new Vector2D(x, y);
	}

	public static Vector2D Create(IVector2D? inV)
	{
		if (inV != null)
		{
			return new Vector2D(inV.X, inV.Y);
		}
		return new Vector2D();
	}

	public static Vector2D Create()
	{
		return new Vector2D();
	}

	public FVector2D ToUeVector2D(bool isCacheUeObj = false)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return new FVector2D((float)X, (float)Y);
	}

	public FVector2DDouble ToUeVector2DDouble()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new FVector2DDouble(X, Y);
	}

	public override string ToString()
	{
		return $"X={X}, Y={Y}";
	}

	public string ToFormattedString()
	{
		return ToString();
	}

	public void ToFormattedString(UnsafeStringBuilder sb)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AppendInterpolatedStringHandler val = new AppendInterpolatedStringHandler(6, 2, sb);
		val.AppendLiteral("X=");
		val.AppendFormatted<double>(X);
		val.AppendLiteral(", Y=");
		val.AppendFormatted<double>(Y);
		sb.Append(ref val);
	}

	public Vector2D Addition(Vector2D inB, Vector2D outV)
	{
		outV.X = X + inB.X;
		outV.Y = Y + inB.Y;
		return outV;
	}

	public Vector2D Addition(double inB, Vector2D outV)
	{
		outV.X = X + inB;
		outV.Y = Y + inB;
		return outV;
	}

	public Vector2D AdditionEqual(Vector2D b)
	{
		X += b.X;
		Y += b.Y;
		return this;
	}

	public Vector2D AdditionEqual(FVector2D inB)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		X += inB.X;
		Y += inB.Y;
		return this;
	}

	public Vector2D AdditionEqual(double inB)
	{
		X += inB;
		Y += inB;
		return this;
	}

	public Vector2D Subtraction(Vector2D b, Vector2D outV)
	{
		outV.X = X - b.X;
		outV.Y = Y - b.Y;
		return outV;
	}

	public Vector2D Subtraction(double inB, Vector2D outV)
	{
		outV.X = X - inB;
		outV.Y = Y - inB;
		return outV;
	}

	public Vector2D SubtractionEqual(Vector2D b)
	{
		X -= b.X;
		Y -= b.Y;
		return this;
	}

	public Vector2D SubtractionEqual(double inB)
	{
		X -= inB;
		Y -= inB;
		return this;
	}

	public Vector2D Multiply(Vector2D b, Vector2D outV)
	{
		outV.X = X * b.X;
		outV.Y = Y * b.Y;
		return outV;
	}

	public Vector2D Multiply(double inB, Vector2D outV)
	{
		outV.X = X * inB;
		outV.Y = Y * inB;
		return outV;
	}

	public Vector2D MultiplyEqual(Vector2D b)
	{
		X *= b.X;
		Y *= b.Y;
		return this;
	}

	public Vector2D MultiplyEqual(FVector2D inB)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		X *= inB.X;
		Y *= inB.Y;
		return this;
	}

	public Vector2D MultiplyEqual(double inB)
	{
		X *= inB;
		Y *= inB;
		return this;
	}

	public Vector2D Division(Vector2D b, Vector2D outV)
	{
		outV.X = X / b.X;
		outV.Y = Y / b.Y;
		return outV;
	}

	public Vector2D Division(double inB, Vector2D outV)
	{
		double num = 1.0 / inB;
		outV.X = X * num;
		outV.Y = Y * num;
		return outV;
	}

	public Vector2D DivisionEqual(Vector2D b)
	{
		X /= b.X;
		Y /= b.Y;
		return this;
	}

	public Vector2D DivisionEqual(double inB)
	{
		double num = 1.0 / inB;
		X *= num;
		Y *= num;
		return this;
	}

	public void UnaryNegation(Vector2D outV)
	{
		outV.X = 0.0 - X;
		outV.Y = 0.0 - Y;
	}

	public double DotProduct(Vector2D b)
	{
		return X * b.X + Y * b.Y;
	}

	public double DotProduct(in FVector2D b)
	{
		return X * (double)b.X + Y * (double)b.Y;
	}

	public double CrossProduct(Vector2D b)
	{
		return X * b.Y - Y * b.X;
	}

	public double Size()
	{
		return Math.Sqrt(SizeSquared());
	}

	public double SizeSquared()
	{
		return X * X + Y * Y;
	}

	public bool IsNearlyZero(double tolerance = 9.999999747378752E-05)
	{
		if (!(Math.Abs(X) > tolerance))
		{
			return !(Math.Abs(Y) > tolerance);
		}
		return false;
	}

	public bool Normalize(double tolerance = 9.99999993922529E-09)
	{
		double num = SizeSquared();
		if (num > tolerance)
		{
			double inB = 1.0 / Math.Sqrt(num);
			Multiply(inB, this);
			return true;
		}
		return false;
	}

	public void GetSafeNormal(Vector2D outV, double tolerance = 9.99999993922529E-09)
	{
		double num = SizeSquared();
		if (num == 1.0)
		{
			outV.DeepCopy(this);
			return;
		}
		if (num < tolerance)
		{
			outV.Reset();
			return;
		}
		double inB = 1.0 / Math.Sqrt(num);
		Multiply(inB, outV);
	}

	public void DeepCopy(Vector2D inV)
	{
		Set(inV.X, inV.Y);
	}

	public void GetRotated(double angleDeg, Vector2D outV)
	{
		double num = MathCommon.DegreeToRadian(angleDeg);
		double num2 = Math.Sin(num);
		double num3 = Math.Cos(num);
		outV.X = num3 * X - num2 * Y;
		outV.Y = num2 * X + num3 * Y;
	}

	public void SphericalToUnitCartesian(Vector outV3D)
	{
		double num = Math.Sin(X);
		outV3D.X = Math.Cos(Y) * num;
		outV3D.Y = Math.Sin(Y) * num;
		outV3D.Z = Math.Cos(X);
	}

	public bool Equals(Vector2D b, double tolerance = 9.999999747378752E-05)
	{
		if (Math.Abs(X - b.X) <= tolerance)
		{
			return Math.Abs(Y - b.Y) <= tolerance;
		}
		return false;
	}

	public double GetMax()
	{
		return Math.Max(X, Y);
	}

	public double GetAbsMax()
	{
		return Math.Max(Math.Abs(X), Math.Abs(Y));
	}

	public double GetMin()
	{
		return Math.Min(X, Y);
	}

	public double GetAbsMin()
	{
		return Math.Min(Math.Abs(X), Math.Abs(Y));
	}

	public double ToDirectionAndLength(Vector2D outDir)
	{
		double num = Size();
		if (num > 9.99999993922529E-09)
		{
			double num2 = 1.0 / num;
			outDir.X = X * num2;
			outDir.Y = Y * num2;
		}
		else
		{
			outDir.Reset();
		}
		return num;
	}

	public void Set(double inX, double inY)
	{
		X = inX;
		Y = inY;
	}

	public static double Distance(Vector2D v1, Vector2D v2)
	{
		return Math.Sqrt(DistSquared(v1, v2));
	}

	public static double DistSquared(Vector2D a, Vector2D b)
	{
		return Math.Pow(b.X - a.X, 2.0) + Math.Pow(b.Y - a.Y, 2.0);
	}

	public void Reset()
	{
		X = 0.0;
		Y = 0.0;
	}

	public bool ContainsNaN()
	{
		if (double.IsFinite(X))
		{
			return !double.IsFinite(Y);
		}
		return true;
	}

	public void Clear()
	{
		Reset();
	}

	static Vector2D()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
	}
}
