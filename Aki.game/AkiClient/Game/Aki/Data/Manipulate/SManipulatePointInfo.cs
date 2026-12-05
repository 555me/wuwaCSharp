using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Manipulate;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 40)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Manipulate/SManipulatePointInfo.SManipulatePointInfo")]
public struct SManipulatePointInfo(FVector Location, FVector ArriveTangent, FVector LeaveTangent, TEnumAsByte<ESplinePointType> PointType) : IEqualityOperators<SManipulatePointInfo, SManipulatePointInfo, bool>, IEquatable<SManipulatePointInfo>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FVector Location = Location;

	[FieldOffset(12)]
	public FVector ArriveTangent = ArriveTangent;

	[FieldOffset(24)]
	public FVector LeaveTangent = LeaveTangent;

	[FieldOffset(36)]
	public TEnumAsByte<ESplinePointType> PointType = PointType;

	public const string __ObjectPath = "/Game/Aki/Data/Manipulate/SManipulatePointInfo.SManipulatePointInfo";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SManipulatePointInfo left, SManipulatePointInfo right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (left.Location == right.Location && left.ArriveTangent == right.ArriveTangent && left.LeaveTangent == right.LeaveTangent)
		{
			return left.PointType == right.PointType;
		}
		return false;
	}

	public static bool operator !=(SManipulatePointInfo left, SManipulatePointInfo right)
	{
		return !(left == right);
	}

	public bool Equals(SManipulatePointInfo other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SManipulatePointInfo other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<FVector, FVector, FVector, TEnumAsByte<ESplinePointType>>(Location, ArriveTangent, LeaveTangent, PointType);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Manipulate/SManipulatePointInfo.SManipulatePointInfo", ref _ScriptStructPtr));
	}
}
