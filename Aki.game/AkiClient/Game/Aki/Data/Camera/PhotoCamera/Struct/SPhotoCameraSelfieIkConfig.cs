using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Camera.PhotoCamera.Struct;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 44)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Camera/PhotoCamera/Struct/SPhotoCameraSelfieIkConfig.SPhotoCameraSelfieIkConfig")]
public struct SPhotoCameraSelfieIkConfig(FVector IkPointToCameraOffset, float HeadIKPitchLimitMin, float HeadIKPitchLimitMax, float HeadIKYawLimitMin, float HeadIKYawLimitMax, float CollisionRadiusOffset, FVector IKCameraRotationOffsetFromHandSpace) : IEqualityOperators<SPhotoCameraSelfieIkConfig, SPhotoCameraSelfieIkConfig, bool>, IEquatable<SPhotoCameraSelfieIkConfig>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FVector IkPointToCameraOffset = IkPointToCameraOffset;

	[FieldOffset(12)]
	public float HeadIKPitchLimitMin = HeadIKPitchLimitMin;

	[FieldOffset(16)]
	public float HeadIKPitchLimitMax = HeadIKPitchLimitMax;

	[FieldOffset(20)]
	public float HeadIKYawLimitMin = HeadIKYawLimitMin;

	[FieldOffset(24)]
	public float HeadIKYawLimitMax = HeadIKYawLimitMax;

	[FieldOffset(28)]
	public float CollisionRadiusOffset = CollisionRadiusOffset;

	[FieldOffset(32)]
	public FVector IKCameraRotationOffsetFromHandSpace = IKCameraRotationOffsetFromHandSpace;

	public const string __ObjectPath = "/Game/Aki/Data/Camera/PhotoCamera/Struct/SPhotoCameraSelfieIkConfig.SPhotoCameraSelfieIkConfig";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SPhotoCameraSelfieIkConfig left, SPhotoCameraSelfieIkConfig right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (left.IkPointToCameraOffset == right.IkPointToCameraOffset && left.HeadIKPitchLimitMin == right.HeadIKPitchLimitMin && left.HeadIKPitchLimitMax == right.HeadIKPitchLimitMax && left.HeadIKYawLimitMin == right.HeadIKYawLimitMin && left.HeadIKYawLimitMax == right.HeadIKYawLimitMax && left.CollisionRadiusOffset == right.CollisionRadiusOffset)
		{
			return left.IKCameraRotationOffsetFromHandSpace == right.IKCameraRotationOffsetFromHandSpace;
		}
		return false;
	}

	public static bool operator !=(SPhotoCameraSelfieIkConfig left, SPhotoCameraSelfieIkConfig right)
	{
		return !(left == right);
	}

	public bool Equals(SPhotoCameraSelfieIkConfig other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SPhotoCameraSelfieIkConfig other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<FVector, float, float, float, float, float, FVector>(IkPointToCameraOffset, HeadIKPitchLimitMin, HeadIKPitchLimitMax, HeadIKYawLimitMin, HeadIKYawLimitMax, CollisionRadiusOffset, IKCameraRotationOffsetFromHandSpace);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Camera/PhotoCamera/Struct/SPhotoCameraSelfieIkConfig.SPhotoCameraSelfieIkConfig", ref _ScriptStructPtr));
	}
}
