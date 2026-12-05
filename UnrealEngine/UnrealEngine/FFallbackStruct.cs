using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 1)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 1)]
[UnrealObjectPath("/Script/CoreUObject.FallbackStruct")]
public struct FFallbackStruct : IEqualityOperators<FFallbackStruct, FFallbackStruct, bool>, IEquatable<FFallbackStruct>, IUnrealScriptStruct
{
	public const string __ObjectPath = "/Script/CoreUObject.FallbackStruct";

	private static nint _ScriptStructPtr;

	public unsafe static bool operator ==(FFallbackStruct left, FFallbackStruct right)
	{
		Span<byte> span = new Span<byte>(&left, 1);
		Span<byte> span2 = new Span<byte>(&right, 1);
		return span.SequenceEqual(span2);
	}

	public static bool operator !=(FFallbackStruct left, FFallbackStruct right)
	{
		return !(left == right);
	}

	public bool Equals(FFallbackStruct other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FFallbackStruct other)
		{
			return Equals(other);
		}
		return false;
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.FallbackStruct", ref _ScriptStructPtr);
	}
}
