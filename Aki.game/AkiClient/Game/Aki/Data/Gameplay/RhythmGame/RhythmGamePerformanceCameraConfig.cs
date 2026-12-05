using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Gameplay.RhythmGame;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 48)]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Gameplay/RhythmGame/RhythmGamePerformanceCameraConfig.RhythmGamePerformanceCameraConfig")]
public struct RhythmGamePerformanceCameraConfig(FVectorDouble TargetLoc, FRotator TargetRot, float Time, float Fov) : IEqualityOperators<RhythmGamePerformanceCameraConfig, RhythmGamePerformanceCameraConfig, bool>, IEquatable<RhythmGamePerformanceCameraConfig>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FVectorDouble TargetLoc = TargetLoc;

	[FieldOffset(24)]
	public FRotator TargetRot = TargetRot;

	[FieldOffset(36)]
	public float Time = Time;

	[FieldOffset(40)]
	public float Fov = Fov;

	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/RhythmGame/RhythmGamePerformanceCameraConfig.RhythmGamePerformanceCameraConfig";

	private static nint _ScriptStructPtr;

	public static bool operator ==(RhythmGamePerformanceCameraConfig left, RhythmGamePerformanceCameraConfig right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (left.TargetLoc == right.TargetLoc && left.TargetRot == right.TargetRot && left.Time == right.Time)
		{
			return left.Fov == right.Fov;
		}
		return false;
	}

	public static bool operator !=(RhythmGamePerformanceCameraConfig left, RhythmGamePerformanceCameraConfig right)
	{
		return !(left == right);
	}

	public bool Equals(RhythmGamePerformanceCameraConfig other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is RhythmGamePerformanceCameraConfig other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<FVectorDouble, FRotator, float, float>(TargetLoc, TargetRot, Time, Fov);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Gameplay/RhythmGame/RhythmGamePerformanceCameraConfig.RhythmGamePerformanceCameraConfig", ref _ScriptStructPtr));
	}
}
