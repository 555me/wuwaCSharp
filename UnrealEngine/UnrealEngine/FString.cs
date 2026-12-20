using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 16)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.String)]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.String, PropertiesSize = 16)]
public readonly struct FString : IEqualityOperators<FString, FString, bool>, IEquatable<FString>
{
	[FieldOffset(0)]
	private readonly nint Data;

	[FieldOffset(8)]
	public readonly int ArrayNum;

	[FieldOffset(12)]
	public readonly int ArrayMax;

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern FString* Alloc(in FCSharpStringView Src);

	public unsafe static FString AllocTemp(string? Src)
	{
		FString result = default;
		CopyFrom(&result, Src);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void Delete(FString* Ptr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void NativeConstruct(FString* Dest, int ArrDim = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void NativeDestruct(FString* Dest, int ArrDim = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void NativeCopy(FString* Dest, FString* Src, int Count = 1);

	public unsafe static void CopyFrom(void* Dest, string? Src)
	{
		if (Src == null || Src.Length == 0)
		{
			CopyFromStringView(Dest, default(FCSharpStringView));
			return;
		}
		fixed (char* ptr = Src)
		{
			CopyFromStringView(Dest, new FCSharpStringView(ptr, Src.Length));
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void CopyFromStringView(void* Dest, in FCSharpStringView Src);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int FindIndex(nint Arr, int ArrDim, in FCSharpStringView Value);

	public unsafe static string ToString(void* NativePtr)
	{
		return ((FString*)NativePtr)->ToString();
	}

	public static string ToString(in FString NativePtr)
	{
		return NativePtr.ToString();
	}

	public unsafe static string ToStringAndDeleteNativePtr(FString* NativePtr)
	{
		string result = ToString(NativePtr);
		Delete(NativePtr);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern bool Equals(FString* A, FString* B);

	public unsafe bool Equals(FString other)
	{
		fixed (FString* a = &this)
		{
			return Equals(a, &other);
		}
	}

	public unsafe override string ToString()
	{
		if (ArrayNum <= 1)
		{
			return string.Empty;
		}
		return new string((char*)Data, 0, ArrayNum - 1);
	}

	public static implicit operator string(in FString UnrealString)
	{
		return UnrealString.ToString();
	}

	public override bool Equals(object? obj)
	{
		if (obj is FString other)
		{
			return Equals(other);
		}
		return false;
	}

	public unsafe override int GetHashCode()
	{
		if (Data == IntPtr.Zero || ArrayNum == 0)
		{
			return 0;
		}
		return string.GetHashCode(new ReadOnlySpan<char>((void*)Data, ArrayNum));
	}

	public static bool operator ==(FString left, FString right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(FString left, FString right)
	{
		return !left.Equals(right);
	}

	public bool IsEmpty()
	{
		return ArrayNum <= 1;
	}
}
