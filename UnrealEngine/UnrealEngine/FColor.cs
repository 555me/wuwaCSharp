using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 4)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(4, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 4)]
[UnrealObjectPath("/Script/CoreUObject.Color")]
public struct FColor : IEquatable<FColor>, IEqualityOperators<FColor, FColor, bool>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public byte B;

	[FieldOffset(1)]
	public byte G;

	[FieldOffset(2)]
	public byte R;

	[FieldOffset(3)]
	public byte A;

	public static readonly FColor White = new FColor(byte.MaxValue, byte.MaxValue, byte.MaxValue);

	public static readonly FColor Black = new FColor(0, 0, 0);

	public static readonly FColor Transparent = new FColor(0, 0, 0, 0);

	public static readonly FColor Red = new FColor(byte.MaxValue, 0, 0);

	public static readonly FColor Green = new FColor(0, byte.MaxValue, 0);

	public static readonly FColor Blue = new FColor(0, 0, byte.MaxValue);

	public static readonly FColor Yellow = new FColor(byte.MaxValue, byte.MaxValue, 0);

	public static readonly FColor Cyan = new FColor(0, byte.MaxValue, byte.MaxValue);

	public static readonly FColor Magenta = new FColor(byte.MaxValue, 0, byte.MaxValue);

	public static readonly FColor Orange = new FColor(243, 156, 18);

	public static readonly FColor Purple = new FColor(169, 7, 228);

	public static readonly FColor Turquoise = new FColor(26, 188, 156);

	public static readonly FColor Silver = new FColor(189, 195, 199);

	public static readonly FColor Emerald = new FColor(46, 204, 113);

	public const string __ObjectPath = "/Script/CoreUObject.Color";

	private static nint _ScriptStructPtr;

	public readonly ref uint Dummy
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return ref Unsafe.As<FColor, uint>(ref Unsafe.AsRef<FColor>(this));
		}
	}

	public readonly uint DWColor()
	{
		return Dummy;
	}

	public FColor()
	{
		B = 0;
		G = 0;
		R = 0;
		A = 0;
	}

	public FColor(byte r, byte g, byte b, byte a = byte.MaxValue)
	{
		B = b;
		G = g;
		R = r;
		A = a;
	}

	public FColor(uint color)
	{
		B = 0;
		G = 0;
		R = 0;
		A = 0;
		Dummy = color;
	}

	public readonly bool Equals(FColor other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FColor fColor)
		{
			return this == fColor;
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

	public readonly string ToHex()
	{
		return $"{R:X2}{G:X2}{B:X2}{A:X2}";
	}

	public static bool operator ==(FColor left, FColor right)
	{
		return left.Dummy == right.Dummy;
	}

	public static bool operator !=(FColor left, FColor right)
	{
		return left.Dummy != right.Dummy;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor Internal_FromHex(in FCSharpStringView str);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_MakeRandomColor(out FColor result);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor Internal_MakeRedToGreenColorFromScalar(float f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor Internal_MakeFromColorTemperature(float f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Add(ref FColor a, in FColor b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_FromRGBE(in FColor a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor Internal_WithAlpha(in FColor a, byte alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor Internal_ReinterpretAsLinear(in FColor a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern uint Internal_ToPackedARGB(in FColor a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern uint Internal_ToPackedABGR(in FColor a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern uint Internal_ToPackedRGBA(in FColor a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern uint Internal_ToPackedBGRA(in FColor a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_InitFromString(ref FColor a, in FCSharpStringView b);

	public unsafe static FColor FromHex(string? hexStr)
	{
		if (hexStr == null || hexStr.Length == 0)
		{
			return default;
		}
		fixed (char* ptr = hexStr)
		{
			return Internal_FromHex(new FCSharpStringView(ptr, hexStr.Length));
		}
	}

	public static FColor MakeRandomColor()
	{
		Internal_MakeRandomColor(out var result);
		return result;
	}

	public static FColor MakeRedToGreenColorFromScalar(float scalar)
	{
		return Internal_MakeRedToGreenColorFromScalar(scalar);
	}

	public static FColor MakeFromColorTemperature(float temp)
	{
		return Internal_MakeFromColorTemperature(temp);
	}

	public unsafe static FColor operator +(FColor a, in FColor b)
	{
		fixed (FColor* ptr = &b)
		{
			Internal_Add(ref a, in b);
		}
		return a;
	}

	public unsafe readonly FLinearColor FromRGBE()
	{
		fixed (FColor* ptr = &this)
		{
			return Internal_FromRGBE(this);
		}
	}

	public unsafe readonly FColor WithAlpha(byte alpha)
	{
		fixed (FColor* ptr = &this)
		{
			return Internal_WithAlpha(this, alpha);
		}
	}

	public unsafe readonly FLinearColor ReinterpretAsLinear()
	{
		fixed (FColor* ptr = &this)
		{
			return Internal_ReinterpretAsLinear(this);
		}
	}

	public unsafe readonly uint ToPackedARGB()
	{
		fixed (FColor* ptr = &this)
		{
			return Internal_ToPackedARGB(this);
		}
	}

	public unsafe readonly uint ToPackedABGR()
	{
		fixed (FColor* ptr = &this)
		{
			return Internal_ToPackedABGR(this);
		}
	}

	public unsafe readonly uint ToPackedRGBA()
	{
		fixed (FColor* ptr = &this)
		{
			return Internal_ToPackedRGBA(this);
		}
	}

	public unsafe readonly uint ToPackedBGRA()
	{
		fixed (FColor* ptr = &this)
		{
			return Internal_ToPackedBGRA(this);
		}
	}

	public unsafe bool InitFromString(string? str)
	{
		if (str == null || str.Length == 0)
		{
			R = (G = (B = 0));
			A = byte.MaxValue;
			return false;
		}
		fixed (FColor* ptr = &this)
		{
			fixed (char* ptr2 = str)
			{
				return Internal_InitFromString(ref this, new FCSharpStringView(ptr2, str.Length));
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Color", ref _ScriptStructPtr);
	}
}
