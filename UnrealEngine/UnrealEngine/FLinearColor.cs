#define SHARPHEREAL_ASSERT_ENABLED
using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
[UnrealObjectPath("/Script/CoreUObject.LinearColor")]
public struct FLinearColor : IEquatable<FLinearColor>, IEqualityOperators<FLinearColor, FLinearColor, bool>, IUnrealScriptStruct
{
	public static readonly FLinearColor White = new FLinearColor(1f, 1f, 1f);

	public static readonly FLinearColor Gray = new FLinearColor(0.5f, 0.5f, 0.5f);

	public static readonly FLinearColor Black = new FLinearColor(0f, 0f, 0f);

	public static readonly FLinearColor Transparent = new FLinearColor(0f, 0f, 0f, 0f);

	public static readonly FLinearColor Red = new FLinearColor(1f, 0f, 0f);

	public static readonly FLinearColor Green = new FLinearColor(0f, 1f, 0f);

	public static readonly FLinearColor Blue = new FLinearColor(0f, 0f, 1f);

	public static readonly FLinearColor Yellow = new FLinearColor(1f, 1f, 0f);

	private static readonly float OneOver255 = 1f / 255f;

	[FieldOffset(0)]
	public float R;

	[FieldOffset(4)]
	public float G;

	[FieldOffset(8)]
	public float B;

	[FieldOffset(12)]
	public float A;

	public const string __ObjectPath = "/Script/CoreUObject.LinearColor";

	private static nint _ScriptStructPtr;

	public FLinearColor()
		: this(0f, 0f, 0f, 0f)
	{
	}

	public FLinearColor(float r, float g, float b, float a = 1f)
	{
		R = r;
		G = g;
		B = b;
		A = a;
	}

	public FLinearColor(float[] rgba)
		: this(rgba[0], rgba[1], rgba[2], rgba[3])
	{
	}

	public FLinearColor(Span<float> rgba)
		: this(rgba[0], rgba[1], rgba[2], rgba[3])
	{
	}

	public FLinearColor(in FVector vector)
		: this(vector.X, vector.Y, vector.Z)
	{
	}

	public FLinearColor(in FVector4 vector)
		: this(vector.X, vector.Y, vector.Z, vector.W)
	{
	}

	public readonly bool Equals(FLinearColor other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FLinearColor fLinearColor)
		{
			return this == fLinearColor;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(R, G, B, A);
	}

	public override readonly string ToString()
	{
		return $"(R={R},G={G},B={B},A={A})";
	}

	public readonly float Component(int index)
	{
		return index switch
		{
			0 => R, 
			1 => G, 
			2 => B, 
			3 => A, 
			_ => throw new IndexOutOfRangeException(), 
		};
	}

	public readonly float GetLuminance()
	{
		return ComputeLuminance();
	}

	public static FLinearColor operator *(float scalar, in FLinearColor color)
	{
		return color * scalar;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_Ctor_FColor(in FColor color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_FromSRGBColor(in FColor color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_FromPow22Color(in FColor color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_MakeFromHSV8(byte h, byte s, byte v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_MakeRandomColor();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_MakeRandomSeededColor(int seed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_MakeFromColorTemperature(float temperature);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Eq(in FLinearColor a, in FLinearColor b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_NotEq(in FLinearColor a, in FLinearColor b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor Internal_ToRGBE(in FLinearColor color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_Add(in FLinearColor a, in FLinearColor b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_Sub(in FLinearColor a, in FLinearColor b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_Mul(in FLinearColor a, in FLinearColor b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_MulFloat(in FLinearColor a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_Div(in FLinearColor a, in FLinearColor b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_DivFloat(in FLinearColor a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FLinearColor a, in FLinearColor b, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_GetClamped(in FLinearColor color, float min, float max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_CopyWithNewOpacity(in FLinearColor color, float opacity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Dist(in FLinearColor a, in FLinearColor b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern float Internal_EvaluateBezier(FLinearColor* controlPoints, int controlPointsCount, nint outPoints);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_LinearRGBToHSV(in FLinearColor color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_HSVToLinearRGB(in FLinearColor color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_LerpUsingHSV(in FLinearColor a, in FLinearColor b, float alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor Internal_Quantize(in FLinearColor color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor Internal_QuantizeRound(in FLinearColor color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor Internal_ToFColor(in FLinearColor color, bool bSGRB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_Desaturate(in FLinearColor color, float desaturation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_ComputeLuminance(in FLinearColor color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetMax(in FLinearColor color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetMin(in FLinearColor color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsAlmostBlack(in FLinearColor color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_InitFromString(ref FLinearColor color, in FCSharpStringView str);

	public unsafe FLinearColor(in FColor color)
	{
		fixed (FColor* ptr = &color)
		{
			fixed (FLinearColor* ptr2 = &this)
			{
				this = Internal_Ctor_FColor(in color);
			}
		}
	}

	public unsafe static FLinearColor FromSRGBColor(in FColor color)
	{
		fixed (FColor* ptr = &color)
		{
			return Internal_FromSRGBColor(in color);
		}
	}

	public unsafe static FLinearColor FromPow22Color(in FColor color)
	{
		fixed (FColor* ptr = &color)
		{
			return Internal_FromPow22Color(in color);
		}
	}

	public static FLinearColor MakeFromHSV8(byte h, byte s, byte v)
	{
		return Internal_MakeFromHSV8(h, s, v);
	}

	public static FLinearColor MakeRandomColor()
	{
		return Internal_MakeRandomColor();
	}

	public static FLinearColor MakeRandomSeededColor(int seed)
	{
		return Internal_MakeRandomSeededColor(seed);
	}

	public static FLinearColor MakeFromColorTemperature(float temperature)
	{
		return Internal_MakeFromColorTemperature(temperature);
	}

	public static bool operator ==(FLinearColor a, FLinearColor b)
	{
		return Internal_Eq(in a, in b);
	}

	public static bool operator !=(FLinearColor a, FLinearColor b)
	{
		return Internal_NotEq(in a, in b);
	}

	public unsafe static FLinearColor operator +(in FLinearColor a, in FLinearColor b)
	{
		fixed (FLinearColor* ptr = &a)
		{
			fixed (FLinearColor* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FLinearColor operator -(in FLinearColor a, in FLinearColor b)
	{
		fixed (FLinearColor* ptr = &a)
		{
			fixed (FLinearColor* ptr2 = &b)
			{
				return Internal_Sub(in a, in b);
			}
		}
	}

	public unsafe static FLinearColor operator *(in FLinearColor a, in FLinearColor b)
	{
		fixed (FLinearColor* ptr = &a)
		{
			fixed (FLinearColor* ptr2 = &b)
			{
				return Internal_Mul(in a, in b);
			}
		}
	}

	public unsafe static FLinearColor operator *(in FLinearColor a, float b)
	{
		fixed (FLinearColor* ptr = &a)
		{
			return Internal_MulFloat(in a, b);
		}
	}

	public unsafe static FLinearColor operator /(in FLinearColor a, in FLinearColor b)
	{
		fixed (FLinearColor* ptr = &a)
		{
			fixed (FLinearColor* ptr2 = &b)
			{
				return Internal_Div(in a, in b);
			}
		}
	}

	public unsafe static FLinearColor operator /(in FLinearColor a, float b)
	{
		fixed (FLinearColor* ptr = &a)
		{
			return Internal_DivFloat(in a, b);
		}
	}

	public unsafe readonly FColor ToRGBE()
	{
		fixed (FLinearColor* ptr = &this)
		{
			return Internal_ToRGBE(this);
		}
	}

	public unsafe readonly bool Equals(in FLinearColor other, float tolerance = 0.0001f)
	{
		fixed (FLinearColor* ptr = &this)
		{
			fixed (FLinearColor* ptr2 = &other)
			{
				return Internal_Equals(this, in other, tolerance);
			}
		}
	}

	public unsafe readonly FLinearColor GetClamped(float min, float max)
	{
		fixed (FLinearColor* ptr = &this)
		{
			return Internal_GetClamped(this, min, max);
		}
	}

	public unsafe readonly FLinearColor CopyWithNewOpacity(float opacity)
	{
		fixed (FLinearColor* ptr = &this)
		{
			return Internal_CopyWithNewOpacity(this, opacity);
		}
	}

	public unsafe static float Dist(in FLinearColor a, in FLinearColor b)
	{
		fixed (FLinearColor* ptr = &a)
		{
			fixed (FLinearColor* ptr2 = &b)
			{
				return Internal_Dist(in a, in b);
			}
		}
	}

	public unsafe static float EvaluateBezier(Span<FLinearColor> controlPoints, out TArray<FLinearColor> outPoints)
	{
		SharpherealAssert.Assert(controlPoints.Length >= 2, "EvaluateBezier");
		outPoints = new TArray<FLinearColor>();
		fixed (FLinearColor* controlPoints2 = controlPoints)
		{
			return Internal_EvaluateBezier(controlPoints2, controlPoints.Length, outPoints._NativePtr);
		}
	}

	public unsafe readonly FLinearColor LinearRGBToHSV()
	{
		fixed (FLinearColor* ptr = &this)
		{
			return Internal_LinearRGBToHSV(this);
		}
	}

	public unsafe readonly FLinearColor HSVToLinearRGB()
	{
		fixed (FLinearColor* ptr = &this)
		{
			return Internal_HSVToLinearRGB(this);
		}
	}

	public unsafe static FLinearColor LerpUsingHSV(in FLinearColor a, in FLinearColor b, float alpha)
	{
		fixed (FLinearColor* ptr = &a)
		{
			fixed (FLinearColor* ptr2 = &b)
			{
				return Internal_LerpUsingHSV(in a, in b, alpha);
			}
		}
	}

	public unsafe readonly FColor Quantize()
	{
		fixed (FLinearColor* ptr = &this)
		{
			return Internal_Quantize(this);
		}
	}

	public unsafe readonly FColor QuantizeRound()
	{
		fixed (FLinearColor* ptr = &this)
		{
			return Internal_QuantizeRound(this);
		}
	}

	public unsafe readonly FColor ToFColor(bool bSGRB)
	{
		fixed (FLinearColor* ptr = &this)
		{
			return Internal_ToFColor(this, bSGRB);
		}
	}

	public unsafe readonly FLinearColor Desaturate(float desaturation)
	{
		fixed (FLinearColor* ptr = &this)
		{
			return Internal_Desaturate(this, desaturation);
		}
	}

	public unsafe readonly float ComputeLuminance()
	{
		fixed (FLinearColor* ptr = &this)
		{
			return Internal_ComputeLuminance(this);
		}
	}

	public unsafe readonly float GetMax()
	{
		fixed (FLinearColor* ptr = &this)
		{
			return Internal_GetMax(this);
		}
	}

	public unsafe readonly float GetMin()
	{
		fixed (FLinearColor* ptr = &this)
		{
			return Internal_GetMin(this);
		}
	}

	public unsafe readonly bool IsAlmostBlack()
	{
		fixed (FLinearColor* ptr = &this)
		{
			return Internal_IsAlmostBlack(this);
		}
	}

	public unsafe bool InitFromString(string? str)
	{
		if (str == null || str.Length == 0)
		{
			R = (G = (B = 0f));
			A = 1f;
			return false;
		}
		fixed (FLinearColor* ptr = &this)
		{
			fixed (char* ptr2 = str)
			{
				return Internal_InitFromString(ref this, new FCSharpStringView(ptr2, str.Length));
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.LinearColor", ref _ScriptStructPtr);
	}
}
