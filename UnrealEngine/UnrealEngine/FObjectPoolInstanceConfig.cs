using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 32)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(32, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 32)]
[UnrealObjectPath("/Script/CoreUObject.ObjectPoolInstanceConfig")]
public struct FObjectPoolInstanceConfig(FName PackageName, FName ClassName, uint PageBlockNum, uint ReservePageNum) : IEqualityOperators<FObjectPoolInstanceConfig, FObjectPoolInstanceConfig, bool>, IEquatable<FObjectPoolInstanceConfig>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FName PackageName = PackageName;

	[FieldOffset(12)]
	public FName ClassName = ClassName;

	[FieldOffset(24)]
	public uint PageBlockNum = PageBlockNum;

	[FieldOffset(28)]
	public uint ReservePageNum = ReservePageNum;

	public const string __ObjectPath = "/Script/CoreUObject.ObjectPoolInstanceConfig";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FObjectPoolInstanceConfig left, FObjectPoolInstanceConfig right)
	{
		if (left.PackageName == right.PackageName && left.ClassName == right.ClassName && left.PageBlockNum == right.PageBlockNum)
		{
			return left.ReservePageNum == right.ReservePageNum;
		}
		return false;
	}

	public static bool operator !=(FObjectPoolInstanceConfig left, FObjectPoolInstanceConfig right)
	{
		return !(left == right);
	}

	public bool Equals(FObjectPoolInstanceConfig other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FObjectPoolInstanceConfig other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(PackageName, ClassName, PageBlockNum, ReservePageNum);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.ObjectPoolInstanceConfig", ref _ScriptStructPtr);
	}
}
