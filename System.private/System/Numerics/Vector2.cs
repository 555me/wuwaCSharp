using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace System.Numerics;

[Intrinsic]
public struct Vector2 : IEquatable<Vector2>, IFormattable
{
	public float X;

	public float Y;

	public static Vector2 E
	{
		[Intrinsic]
		get
		{
			return Create((float)Math.E);
		}
	}

	public static Vector2 Epsilon
	{
		[Intrinsic]
		get
		{
			return Create(float.Epsilon);
		}
	}

	public static Vector2 NaN
	{
		[Intrinsic]
		get
		{
			return Create(float.NaN);
		}
	}

	public static Vector2 NegativeInfinity
	{
		[Intrinsic]
		get
		{
			return Create(float.NegativeInfinity);
		}
	}

	public static Vector2 NegativeZero
	{
		[Intrinsic]
		get
		{
			return Create(-0f);
		}
	}

	public static Vector2 One
	{
		[Intrinsic]
		get
		{
			return Create(1f);
		}
	}

	public static Vector2 Pi
	{
		[Intrinsic]
		get
		{
			return Create((float)Math.PI);
		}
	}

	public static Vector2 PositiveInfinity
	{
		[Intrinsic]
		get
		{
			return Create(float.PositiveInfinity);
		}
	}

	public static Vector2 Tau
	{
		[Intrinsic]
		get
		{
			return Create((float)Math.PI * 2f);
		}
	}

	public static Vector2 UnitX
	{
		[Intrinsic]
		get
		{
			return CreateScalar(1f);
		}
	}

	public static Vector2 UnitY
	{
		[Intrinsic]
		get
		{
			return Create(0f, 1f);
		}
	}

	public static Vector2 Zero
	{
		[Intrinsic]
		get
		{
			return default;
		}
	}

	public float this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Intrinsic]
		readonly get
		{
			if ((uint)index >= 2u)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index);
			}
			return this.AsVector128Unsafe().GetElement(index);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Intrinsic]
		set
		{
			if ((uint)index >= 2u)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index);
			}
			this = this.AsVector128Unsafe().WithElement(index, value).AsVector2();
		}
	}

	[Intrinsic]
	public Vector2(float value)
	{
		this = Create(value);
	}

	[Intrinsic]
	public Vector2(float x, float y)
	{
		this = Create(x, y);
	}

	[Intrinsic]
	public Vector2(ReadOnlySpan<float> values)
	{
		this = Create(values);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 operator +(Vector2 left, Vector2 right)
	{
		return (left.AsVector128Unsafe() + right.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 operator /(Vector2 left, Vector2 right)
	{
		return (left.AsVector128Unsafe() / right.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 operator /(Vector2 value1, float value2)
	{
		return (value1.AsVector128Unsafe() / value2).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static bool operator ==(Vector2 left, Vector2 right)
	{
		return left.AsVector128() == right.AsVector128();
	}

	[Intrinsic]
	public static bool operator !=(Vector2 left, Vector2 right)
	{
		return !(left == right);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 operator *(Vector2 left, Vector2 right)
	{
		return (left.AsVector128Unsafe() * right.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 operator *(Vector2 left, float right)
	{
		return (left.AsVector128Unsafe() * right).AsVector2();
	}

	[Intrinsic]
	public static Vector2 operator *(float left, Vector2 right)
	{
		return right * left;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 operator -(Vector2 left, Vector2 right)
	{
		return (left.AsVector128Unsafe() - right.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 operator -(Vector2 value)
	{
		return (-value.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 Abs(Vector2 value)
	{
		return Vector128.Abs(value.AsVector128Unsafe()).AsVector2();
	}

	[Intrinsic]
	public static Vector2 Add(Vector2 left, Vector2 right)
	{
		return left + right;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 Clamp(Vector2 value1, Vector2 min, Vector2 max)
	{
		return Vector128.Clamp(value1.AsVector128Unsafe(), min.AsVector128Unsafe(), max.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 ClampNative(Vector2 value1, Vector2 min, Vector2 max)
	{
		return Vector128.ClampNative(value1.AsVector128Unsafe(), min.AsVector128Unsafe(), max.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 CopySign(Vector2 value, Vector2 sign)
	{
		return Vector128.CopySign(value.AsVector128Unsafe(), sign.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 Cos(Vector2 vector)
	{
		return Vector128.Cos(vector.AsVector128()).AsVector2();
	}

	[Intrinsic]
	public static Vector2 Create(float value)
	{
		return Vector128.Create(value).AsVector2();
	}

	[Intrinsic]
	public static Vector2 Create(float x, float y)
	{
		return Vector128.Create(x, y, 0f, 0f).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 Create(ReadOnlySpan<float> values)
	{
		if (values.Length < 2)
		{
			ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.values);
		}
		return Unsafe.ReadUnaligned<Vector2>(in Unsafe.As<float, byte>(ref MemoryMarshal.GetReference(values)));
	}

	[Intrinsic]
	internal static Vector2 CreateScalar(float x)
	{
		return Vector128.CreateScalar(x).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 DegreesToRadians(Vector2 degrees)
	{
		return Vector128.DegreesToRadians(degrees.AsVector128Unsafe()).AsVector2();
	}

	[Intrinsic]
	public static float Distance(Vector2 value1, Vector2 value2)
	{
		return float.Sqrt(DistanceSquared(value1, value2));
	}

	[Intrinsic]
	public static float DistanceSquared(Vector2 value1, Vector2 value2)
	{
		return (value1 - value2).LengthSquared();
	}

	[Intrinsic]
	public static Vector2 Divide(Vector2 left, Vector2 right)
	{
		return left / right;
	}

	[Intrinsic]
	public static Vector2 Divide(Vector2 left, float divisor)
	{
		return left / divisor;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static float Dot(Vector2 value1, Vector2 value2)
	{
		return Vector128.Dot(value1.AsVector128(), value2.AsVector128());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 Exp(Vector2 vector)
	{
		return Vector128.Exp(vector.AsVector128()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 FusedMultiplyAdd(Vector2 left, Vector2 right, Vector2 addend)
	{
		return Vector128.FusedMultiplyAdd(left.AsVector128Unsafe(), right.AsVector128Unsafe(), addend.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 Hypot(Vector2 x, Vector2 y)
	{
		return Vector128.Hypot(x.AsVector128Unsafe(), y.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 Lerp(Vector2 value1, Vector2 value2, float amount)
	{
		return Lerp(value1, value2, Create(amount));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 Lerp(Vector2 value1, Vector2 value2, Vector2 amount)
	{
		return Vector128.Lerp(value1.AsVector128Unsafe(), value2.AsVector128Unsafe(), amount.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 Log(Vector2 vector)
	{
		return Vector128.Log(Vector4.Create(vector, 1f, 1f).AsVector128()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 Log2(Vector2 vector)
	{
		return Vector128.Log2(Vector4.Create(vector, 1f, 1f).AsVector128()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 Max(Vector2 value1, Vector2 value2)
	{
		return Vector128.Max(value1.AsVector128Unsafe(), value2.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 MaxMagnitude(Vector2 value1, Vector2 value2)
	{
		return Vector128.MaxMagnitude(value1.AsVector128Unsafe(), value2.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 MaxMagnitudeNumber(Vector2 value1, Vector2 value2)
	{
		return Vector128.MaxMagnitudeNumber(value1.AsVector128Unsafe(), value2.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 MaxNative(Vector2 value1, Vector2 value2)
	{
		return Vector128.MaxNative(value1.AsVector128Unsafe(), value2.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 MaxNumber(Vector2 value1, Vector2 value2)
	{
		return Vector128.MaxNumber(value1.AsVector128Unsafe(), value2.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 Min(Vector2 value1, Vector2 value2)
	{
		return Vector128.Min(value1.AsVector128Unsafe(), value2.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 MinMagnitude(Vector2 value1, Vector2 value2)
	{
		return Vector128.MinMagnitude(value1.AsVector128Unsafe(), value2.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 MinMagnitudeNumber(Vector2 value1, Vector2 value2)
	{
		return Vector128.MinMagnitudeNumber(value1.AsVector128Unsafe(), value2.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 MinNative(Vector2 value1, Vector2 value2)
	{
		return Vector128.MinNative(value1.AsVector128Unsafe(), value2.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 MinNumber(Vector2 value1, Vector2 value2)
	{
		return Vector128.MinNumber(value1.AsVector128Unsafe(), value2.AsVector128Unsafe()).AsVector2();
	}

	[Intrinsic]
	public static Vector2 Multiply(Vector2 left, Vector2 right)
	{
		return left * right;
	}

	[Intrinsic]
	public static Vector2 Multiply(Vector2 left, float right)
	{
		return left * right;
	}

	[Intrinsic]
	public static Vector2 Multiply(float left, Vector2 right)
	{
		return left * right;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 MultiplyAddEstimate(Vector2 left, Vector2 right, Vector2 addend)
	{
		return Vector128.MultiplyAddEstimate(left.AsVector128Unsafe(), right.AsVector128Unsafe(), addend.AsVector128Unsafe()).AsVector2();
	}

	[Intrinsic]
	public static Vector2 Negate(Vector2 value)
	{
		return -value;
	}

	[Intrinsic]
	public static Vector2 Normalize(Vector2 value)
	{
		return value / value.Length();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 RadiansToDegrees(Vector2 radians)
	{
		return Vector128.RadiansToDegrees(radians.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 Reflect(Vector2 vector, Vector2 normal)
	{
		Vector2 vector2 = Create(Dot(vector, normal));
		return MultiplyAddEstimate(-(vector2 + vector2), normal, vector);
	}

	[Intrinsic]
	public static Vector2 Round(Vector2 vector)
	{
		return Vector128.Round(vector.AsVector128Unsafe()).AsVector2();
	}

	[Intrinsic]
	public static Vector2 Round(Vector2 vector, MidpointRounding mode)
	{
		return Vector128.Round(vector.AsVector128Unsafe(), mode).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 Sin(Vector2 vector)
	{
		return Vector128.Sin(vector.AsVector128()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static (Vector2 Sin, Vector2 Cos) SinCos(Vector2 vector)
	{
		var (value, value2) = Vector128.SinCos(vector.AsVector128());
		return (Sin: value.AsVector2(), Cos: value2.AsVector2());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Intrinsic]
	public static Vector2 SquareRoot(Vector2 value)
	{
		return Vector128.Sqrt(value.AsVector128Unsafe()).AsVector2();
	}

	[Intrinsic]
	public static Vector2 Subtract(Vector2 left, Vector2 right)
	{
		return left - right;
	}

	public static Vector2 Transform(Vector2 position, Matrix3x2 matrix)
	{
		return Transform(position, in matrix.AsImpl());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static Vector2 Transform(Vector2 position, in Matrix3x2.Impl matrix)
	{
		Vector2 addend = matrix.X * position.X;
		addend = MultiplyAddEstimate(matrix.Y, Create(position.Y), addend);
		return addend + matrix.Z;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 Transform(Vector2 position, Matrix4x4 matrix)
	{
		return Vector4.Transform(position, in matrix.AsImpl()).AsVector128().AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector2 Transform(Vector2 value, Quaternion rotation)
	{
		return Vector4.Transform(value, rotation).AsVector2();
	}

	public static Vector2 TransformNormal(Vector2 normal, Matrix3x2 matrix)
	{
		return TransformNormal(normal, in matrix.AsImpl());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static Vector2 TransformNormal(Vector2 normal, in Matrix3x2.Impl matrix)
	{
		Vector2 addend = matrix.X * normal.X;
		return MultiplyAddEstimate(matrix.Y, Create(normal.Y), addend);
	}

	public static Vector2 TransformNormal(Vector2 normal, Matrix4x4 matrix)
	{
		return TransformNormal(normal, in matrix.AsImpl());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static Vector2 TransformNormal(Vector2 normal, in Matrix4x4.Impl matrix)
	{
		Vector4 addend = matrix.X * normal.X;
		addend = Vector4.MultiplyAddEstimate(matrix.Y, Vector4.Create(normal.Y), addend);
		return addend.AsVector2();
	}

	[Intrinsic]
	public static Vector2 Truncate(Vector2 vector)
	{
		return Vector128.Truncate(vector.AsVector128Unsafe()).AsVector2();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly void CopyTo(float[] array)
	{
		if (array.Length < 2)
		{
			ThrowHelper.ThrowArgumentException_DestinationTooShort();
		}
		Unsafe.WriteUnaligned(ref Unsafe.As<float, byte>(ref array[0]), this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly void CopyTo(float[] array, int index)
	{
		if ((uint)index >= (uint)array.Length)
		{
			ThrowHelper.ThrowStartIndexArgumentOutOfRange_ArgumentOutOfRange_IndexMustBeLess();
		}
		if (array.Length - index < 2)
		{
			ThrowHelper.ThrowArgumentException_DestinationTooShort();
		}
		Unsafe.WriteUnaligned(ref Unsafe.As<float, byte>(ref array[index]), this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly void CopyTo(Span<float> destination)
	{
		if (destination.Length < 2)
		{
			ThrowHelper.ThrowArgumentException_DestinationTooShort();
		}
		Unsafe.WriteUnaligned(ref Unsafe.As<float, byte>(ref MemoryMarshal.GetReference(destination)), this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool TryCopyTo(Span<float> destination)
	{
		if (destination.Length < 2)
		{
			return false;
		}
		Unsafe.WriteUnaligned(ref Unsafe.As<float, byte>(ref MemoryMarshal.GetReference(destination)), this);
		return true;
	}

	public override readonly bool Equals([NotNullWhen(true)] object? obj)
	{
		if (obj is Vector2 other)
		{
			return Equals(other);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Vector2 other)
	{
		return this.AsVector128().Equals(other.AsVector128());
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(X, Y);
	}

	[Intrinsic]
	public readonly float Length()
	{
		return float.Sqrt(LengthSquared());
	}

	[Intrinsic]
	public readonly float LengthSquared()
	{
		return Dot(this, this);
	}

	public override readonly string ToString()
	{
		return ToString("G", CultureInfo.CurrentCulture);
	}

	public readonly string ToString([StringSyntax("NumericFormat")] string? format)
	{
		return ToString(format, CultureInfo.CurrentCulture);
	}

	public readonly string ToString([StringSyntax("NumericFormat")] string? format, IFormatProvider? formatProvider)
	{
		string numberGroupSeparator = NumberFormatInfo.GetInstance(formatProvider).NumberGroupSeparator;
		return $"<{X.ToString(format, formatProvider)}{numberGroupSeparator} {Y.ToString(format, formatProvider)}>";
	}
}
