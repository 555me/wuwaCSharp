using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.GaCha.Struct;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 72)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/GaCha/Struct/SGachaWeaponTransform.SGachaWeaponTransform")]
public struct SGachaWeaponTransform(FVector Location, FVector Rotation, float Size, float RotateTime, FVector ScabbardOffset, bool ShowScabbard, FVector AxisRotate, FVector ScabbardRotationOffset) : IEqualityOperators<SGachaWeaponTransform, SGachaWeaponTransform, bool>, IEquatable<SGachaWeaponTransform>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FVector Location = Location;

	[FieldOffset(12)]
	public FVector Rotation = Rotation;

	[FieldOffset(24)]
	public float Size = Size;

	[FieldOffset(28)]
	public float RotateTime = RotateTime;

	[FieldOffset(32)]
	public FVector ScabbardOffset = ScabbardOffset;

	[FieldOffset(44)]
	public bool ShowScabbard = ShowScabbard;

	[FieldOffset(48)]
	public FVector AxisRotate = AxisRotate;

	[FieldOffset(60)]
	public FVector ScabbardRotationOffset = ScabbardRotationOffset;

	public const string __ObjectPath = "/Game/Aki/Data/GaCha/Struct/SGachaWeaponTransform.SGachaWeaponTransform";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SGachaWeaponTransform left, SGachaWeaponTransform right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (left.Location == right.Location && left.Rotation == right.Rotation && left.Size == right.Size && left.RotateTime == right.RotateTime && left.ScabbardOffset == right.ScabbardOffset && left.ShowScabbard == right.ShowScabbard && left.AxisRotate == right.AxisRotate)
		{
			return left.ScabbardRotationOffset == right.ScabbardRotationOffset;
		}
		return false;
	}

	public static bool operator !=(SGachaWeaponTransform left, SGachaWeaponTransform right)
	{
		return !(left == right);
	}

	public bool Equals(SGachaWeaponTransform other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SGachaWeaponTransform other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<FVector, FVector, float, float, FVector, bool, FVector, FVector>(Location, Rotation, Size, RotateTime, ScabbardOffset, ShowScabbard, AxisRotate, ScabbardRotationOffset);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/GaCha/Struct/SGachaWeaponTransform.SGachaWeaponTransform", ref _ScriptStructPtr));
	}
}
