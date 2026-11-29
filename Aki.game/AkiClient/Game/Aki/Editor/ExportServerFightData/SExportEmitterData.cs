using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 40)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportEmitterData.SExportEmitterData")]
public struct SExportEmitterData(float StartDelay, float Duration, float FireInterval, int MaxFireCount, long BulletId, int NumPerShot, int PawnMode, int ParentEmitter, float DelaySeconds) : IEqualityOperators<SExportEmitterData, SExportEmitterData, bool>, IEquatable<SExportEmitterData>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float StartDelay = StartDelay;

	[FieldOffset(4)]
	public float Duration = Duration;

	[FieldOffset(8)]
	public float FireInterval = FireInterval;

	[FieldOffset(12)]
	public int MaxFireCount = MaxFireCount;

	[FieldOffset(16)]
	public long BulletId = BulletId;

	[FieldOffset(24)]
	public int NumPerShot = NumPerShot;

	[FieldOffset(28)]
	public int PawnMode = PawnMode;

	[FieldOffset(32)]
	public int ParentEmitter = ParentEmitter;

	[FieldOffset(36)]
	public float DelaySeconds = DelaySeconds;

	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportEmitterData.SExportEmitterData";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SExportEmitterData left, SExportEmitterData right)
	{
		if (left.StartDelay == right.StartDelay && left.Duration == right.Duration && left.FireInterval == right.FireInterval && left.MaxFireCount == right.MaxFireCount && left.BulletId == right.BulletId && left.NumPerShot == right.NumPerShot && left.PawnMode == right.PawnMode && left.ParentEmitter == right.ParentEmitter)
		{
			return left.DelaySeconds == right.DelaySeconds;
		}
		return false;
	}

	public static bool operator !=(SExportEmitterData left, SExportEmitterData right)
	{
		return !(left == right);
	}

	public bool Equals(SExportEmitterData other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SExportEmitterData other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		HashCode hashCode = default;
		hashCode.Add(StartDelay);
		hashCode.Add(Duration);
		hashCode.Add(FireInterval);
		hashCode.Add(MaxFireCount);
		hashCode.Add(BulletId);
		hashCode.Add(NumPerShot);
		hashCode.Add(PawnMode);
		hashCode.Add(ParentEmitter);
		hashCode.Add(DelaySeconds);
		return hashCode.ToHashCode();
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportEmitterData.SExportEmitterData", ref _ScriptStructPtr));
	}
}
