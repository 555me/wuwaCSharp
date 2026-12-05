using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Qte;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 56)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Qte/SCommonQte_Attach.SCommonQte_Attach")]
public struct SCommonQte_Attach(FVectorDouble Location, FVectorDouble Rotation, bool KeepRelativeToCamera, bool UseTargetScreenPos) : IEqualityOperators<SCommonQte_Attach, SCommonQte_Attach, bool>, IEquatable<SCommonQte_Attach>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FVectorDouble Location = Location;

	[FieldOffset(24)]
	public FVectorDouble Rotation = Rotation;

	[FieldOffset(48)]
	public bool KeepRelativeToCamera = KeepRelativeToCamera;

	[FieldOffset(49)]
	public bool UseTargetScreenPos = UseTargetScreenPos;

	public const string __ObjectPath = "/Game/Aki/Data/Qte/SCommonQte_Attach.SCommonQte_Attach";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SCommonQte_Attach left, SCommonQte_Attach right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (left.Location == right.Location && left.Rotation == right.Rotation && left.KeepRelativeToCamera == right.KeepRelativeToCamera)
		{
			return left.UseTargetScreenPos == right.UseTargetScreenPos;
		}
		return false;
	}

	public static bool operator !=(SCommonQte_Attach left, SCommonQte_Attach right)
	{
		return !(left == right);
	}

	public bool Equals(SCommonQte_Attach other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SCommonQte_Attach other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<FVectorDouble, FVectorDouble, bool, bool>(Location, Rotation, KeepRelativeToCamera, UseTargetScreenPos);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Qte/SCommonQte_Attach.SCommonQte_Attach", ref _ScriptStructPtr));
	}
}
