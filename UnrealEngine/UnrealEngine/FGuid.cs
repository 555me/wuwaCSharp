using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
[UnrealObjectPath("/Script/CoreUObject.Guid")]
public struct FGuid : IEquatable<FGuid>, IEqualityOperators<FGuid, FGuid, bool>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public uint A;

	[FieldOffset(4)]
	public uint B;

	[FieldOffset(8)]
	public uint C;

	[FieldOffset(12)]
	public uint D;

	public const string __ObjectPath = "/Script/CoreUObject.Guid";

	private static nint _ScriptStructPtr;

	public uint this[int index]
	{
		readonly get
		{
			return index switch
			{
				0 => A, 
				1 => B, 
				2 => C, 
				3 => D, 
				_ => throw new IndexOutOfRangeException(), 
			};
		}
		set
		{
			switch (index)
			{
			case 0:
				A = value;
				break;
			case 1:
				B = value;
				break;
			case 2:
				C = value;
				break;
			case 3:
				D = value;
				break;
			default:
				throw new IndexOutOfRangeException();
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FGuid NewGuid();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FGuid Internal_NewGuidFromName(in FCSharpStringView name);

	public unsafe static FGuid NewGuidFromName(string? name)
	{
		if (name == null || name.Length == 0)
		{
			return Internal_NewGuidFromName(new FCSharpStringView(null, 0));
		}
		fixed (char* ptr = name)
		{
			return Internal_NewGuidFromName(new FCSharpStringView(ptr, name.Length));
		}
	}

	public FGuid()
	{
		A = (B = (C = (D = 0u)));
	}

	public FGuid(uint a, uint b, uint c, uint d)
	{
		A = a;
		B = b;
		C = c;
		D = d;
	}

	public override readonly string ToString()
	{
		return ToString(EGuidFormats.Digits);
	}

	public readonly bool Equals(FGuid other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FGuid fGuid)
		{
			return this == fGuid;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Eq(in FGuid a, in FGuid b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_NotEq(in FGuid a, in FGuid b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FGuid Internal_Ctor_string(in FCSharpStringView str);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_LessThan(in FGuid a, in FGuid b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern string Internal_LexToString(in FGuid a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_LexFromString(out FGuid outGuid, in FCSharpStringView str);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Invalidate(ref FGuid a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsValid(in FGuid a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern string Internal_ToString(in FGuid a, EGuidFormats format);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern uint Internal_GetHashCode(in FGuid a);

	public unsafe FGuid(string? str)
	{
		A = 0u;
		B = 0u;
		C = 0u;
		D = 0u;
		if (str == null || str.Length <= 0)
		{
			return;
		}
		fixed (char* ptr = str)
		{
			fixed (FGuid* ptr2 = &this)
			{
				this = Internal_Ctor_string(new FCSharpStringView(ptr, str.Length));
			}
		}
	}

	public static bool operator ==(FGuid a, FGuid b)
	{
		return Internal_Eq(in a, in b);
	}

	public static bool operator !=(FGuid a, FGuid b)
	{
		return Internal_NotEq(in a, in b);
	}

	public unsafe static bool operator <(in FGuid a, in FGuid b)
	{
		fixed (FGuid* ptr = &a)
		{
			fixed (FGuid* ptr2 = &a)
			{
				return Internal_LessThan(in a, in b);
			}
		}
	}

	public static bool operator >(in FGuid a, in FGuid b)
	{
		return b < a;
	}

	public unsafe static string LexToString(in FGuid guid)
	{
		fixed (FGuid* ptr = &guid)
		{
			return Internal_LexToString(in guid);
		}
	}

	public unsafe static void LexFromString(out FGuid guid, string? str)
	{
		if (str == null || str.Length == 0)
		{
			guid = default;
			return;
		}
		fixed (FGuid* ptr = &guid)
		{
			fixed (char* ptr2 = str)
			{
				Internal_LexFromString(out guid, new FCSharpStringView(ptr2, str.Length));
			}
		}
	}

	public unsafe void Invalidate()
	{
		fixed (FGuid* ptr = &this)
		{
			Internal_Invalidate(ref this);
		}
	}

	public unsafe readonly bool IsValid()
	{
		fixed (FGuid* ptr = &this)
		{
			return Internal_IsValid(this);
		}
	}

	public unsafe readonly string ToString(EGuidFormats format)
	{
		fixed (FGuid* ptr = &this)
		{
			return Internal_ToString(this, format);
		}
	}

	public unsafe override readonly int GetHashCode()
	{
		fixed (FGuid* ptr = &this)
		{
			return (int)Internal_GetHashCode(this);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Guid", ref _ScriptStructPtr);
	}
}
