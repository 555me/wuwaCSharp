using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 2, Size = 4)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(4, 2, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 4)]
[UnrealObjectPath("/Script/Sharphereal.SharpherealReflectionPropertyTypeSimpleDefine")]
public struct FSharpherealReflectionPropertyTypeSimpleDefine(ESharpherealReflectionTypeCode TypeCode, ESharpherealReflectionUFunctionParamMode Mode, ushort Offset) : IEqualityOperators<FSharpherealReflectionPropertyTypeSimpleDefine, FSharpherealReflectionPropertyTypeSimpleDefine, bool>, IEquatable<FSharpherealReflectionPropertyTypeSimpleDefine>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public ESharpherealReflectionTypeCode TypeCode = TypeCode;

	[FieldOffset(1)]
	public ESharpherealReflectionUFunctionParamMode Mode = Mode;

	[FieldOffset(2)]
	public ushort Offset = Offset;

	public const string __ObjectPath = "/Script/Sharphereal.SharpherealReflectionPropertyTypeSimpleDefine";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FSharpherealReflectionPropertyTypeSimpleDefine left, FSharpherealReflectionPropertyTypeSimpleDefine right)
	{
		if (left.TypeCode == right.TypeCode && left.Mode == right.Mode)
		{
			return left.Offset == right.Offset;
		}
		return false;
	}

	public static bool operator !=(FSharpherealReflectionPropertyTypeSimpleDefine left, FSharpherealReflectionPropertyTypeSimpleDefine right)
	{
		return !(left == right);
	}

	public bool Equals(FSharpherealReflectionPropertyTypeSimpleDefine other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FSharpherealReflectionPropertyTypeSimpleDefine other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(TypeCode, Mode, Offset);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Sharphereal.SharpherealReflectionPropertyTypeSimpleDefine", ref _ScriptStructPtr);
	}
}
