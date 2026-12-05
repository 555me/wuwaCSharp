using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.World;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 32)]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/World/SSimpleInteractResult.SSimpleInteractResult")]
public struct SSimpleInteractResult(FVector Location, FRotator Rotator, float SquaredOffsetLength, bool Success) : IEqualityOperators<SSimpleInteractResult, SSimpleInteractResult, bool>, IEquatable<SSimpleInteractResult>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FVector Location = Location;

	[FieldOffset(12)]
	public FRotator Rotator = Rotator;

	[FieldOffset(24)]
	public float SquaredOffsetLength = SquaredOffsetLength;

	[FieldOffset(28)]
	public bool Success = Success;

	public const string __ObjectPath = "/Game/Aki/Core/World/SSimpleInteractResult.SSimpleInteractResult";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SSimpleInteractResult left, SSimpleInteractResult right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (left.Location == right.Location && left.Rotator == right.Rotator && left.SquaredOffsetLength == right.SquaredOffsetLength)
		{
			return left.Success == right.Success;
		}
		return false;
	}

	public static bool operator !=(SSimpleInteractResult left, SSimpleInteractResult right)
	{
		return !(left == right);
	}

	public bool Equals(SSimpleInteractResult other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SSimpleInteractResult other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<FVector, FRotator, float, bool>(Location, Rotator, SquaredOffsetLength, Success);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Core/World/SSimpleInteractResult.SSimpleInteractResult", ref _ScriptStructPtr));
	}
}
