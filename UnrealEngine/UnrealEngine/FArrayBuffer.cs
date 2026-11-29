using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 16)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
[UnrealObjectPath("/Script/JsEnv.ArrayBuffer")]
public struct FArrayBuffer : IEqualityOperators<FArrayBuffer, FArrayBuffer, bool>, IEquatable<FArrayBuffer>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public unsafe void* Data;

	[FieldOffset(8)]
	public ulong Length;

	public const string __ObjectPath = "/Script/JsEnv.ArrayBuffer";

	private static nint _ScriptStructPtr;

	public unsafe static bool operator ==(FArrayBuffer left, FArrayBuffer right)
	{
		Span<byte> span = new Span<byte>(&left, 1);
		Span<byte> span2 = new Span<byte>(&right, 1);
		return span.SequenceEqual(span2);
	}

	public static bool operator !=(FArrayBuffer left, FArrayBuffer right)
	{
		return !(left == right);
	}

	public bool Equals(FArrayBuffer other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FArrayBuffer other)
		{
			return Equals(other);
		}
		return false;
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/JsEnv.ArrayBuffer", ref _ScriptStructPtr);
	}
}
