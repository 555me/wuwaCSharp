using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 16)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
[UnrealObjectPath("/Script/KuroGameBudget.BucketOnceConsumeContext")]
public struct FBucketOnceConsumeContext(long FrameId, EBucketOncePass Pass, float GrantedMs) : IEqualityOperators<FBucketOnceConsumeContext, FBucketOnceConsumeContext, bool>, IEquatable<FBucketOnceConsumeContext>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public long FrameId = FrameId;

	[FieldOffset(8)]
	public EBucketOncePass Pass = Pass;

	[FieldOffset(12)]
	public float GrantedMs = GrantedMs;

	public const string __ObjectPath = "/Script/KuroGameBudget.BucketOnceConsumeContext";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FBucketOnceConsumeContext left, FBucketOnceConsumeContext right)
	{
		if (left.FrameId == right.FrameId && left.Pass == right.Pass)
		{
			return left.GrantedMs == right.GrantedMs;
		}
		return false;
	}

	public static bool operator !=(FBucketOnceConsumeContext left, FBucketOnceConsumeContext right)
	{
		return !(left == right);
	}

	public bool Equals(FBucketOnceConsumeContext other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FBucketOnceConsumeContext other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(FrameId, Pass, GrantedMs);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameBudget.BucketOnceConsumeContext", ref _ScriptStructPtr);
	}
}
