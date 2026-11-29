using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 40)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_Lens.SCameraModifier_Lens")]
public struct SCameraModifier_Lens(float StartFStop, float EndFStop, float RadialBlurStartIntensity, float RadialBlurEndIntensity, FVector2D RadialBlurCenter, float RadialBlurRadius, float RadialBlurHardness, float RadialBlurPassNumber, float RadialBlurSampleNumber) : IEqualityOperators<SCameraModifier_Lens, SCameraModifier_Lens, bool>, IEquatable<SCameraModifier_Lens>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float StartFStop = StartFStop;

	[FieldOffset(4)]
	public float EndFStop = EndFStop;

	[FieldOffset(8)]
	public float RadialBlurStartIntensity = RadialBlurStartIntensity;

	[FieldOffset(12)]
	public float RadialBlurEndIntensity = RadialBlurEndIntensity;

	[FieldOffset(16)]
	public FVector2D RadialBlurCenter = RadialBlurCenter;

	[FieldOffset(24)]
	public float RadialBlurRadius = RadialBlurRadius;

	[FieldOffset(28)]
	public float RadialBlurHardness = RadialBlurHardness;

	[FieldOffset(32)]
	public float RadialBlurPassNumber = RadialBlurPassNumber;

	[FieldOffset(36)]
	public float RadialBlurSampleNumber = RadialBlurSampleNumber;

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_Lens.SCameraModifier_Lens";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SCameraModifier_Lens left, SCameraModifier_Lens right)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (left.StartFStop == right.StartFStop && left.EndFStop == right.EndFStop && left.RadialBlurStartIntensity == right.RadialBlurStartIntensity && left.RadialBlurEndIntensity == right.RadialBlurEndIntensity && left.RadialBlurCenter == right.RadialBlurCenter && left.RadialBlurRadius == right.RadialBlurRadius && left.RadialBlurHardness == right.RadialBlurHardness && left.RadialBlurPassNumber == right.RadialBlurPassNumber)
		{
			return left.RadialBlurSampleNumber == right.RadialBlurSampleNumber;
		}
		return false;
	}

	public static bool operator !=(SCameraModifier_Lens left, SCameraModifier_Lens right)
	{
		return !(left == right);
	}

	public bool Equals(SCameraModifier_Lens other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SCameraModifier_Lens other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		HashCode hashCode = default;
		hashCode.Add(StartFStop);
		hashCode.Add(EndFStop);
		hashCode.Add(RadialBlurStartIntensity);
		hashCode.Add(RadialBlurEndIntensity);
		hashCode.Add<FVector2D>(RadialBlurCenter);
		hashCode.Add(RadialBlurRadius);
		hashCode.Add(RadialBlurHardness);
		hashCode.Add(RadialBlurPassNumber);
		hashCode.Add(RadialBlurSampleNumber);
		return hashCode.ToHashCode();
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_Lens.SCameraModifier_Lens", ref _ScriptStructPtr));
	}
}
