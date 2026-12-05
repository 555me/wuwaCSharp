using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.PathLine.FogLine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 4)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/PathLine/FogLine/S_AreaIDToMaskVal.S_AreaIDToMaskVal")]
public struct S_AreaIDToMaskVal(int Mask) : IEqualityOperators<S_AreaIDToMaskVal, S_AreaIDToMaskVal, bool>, IEquatable<S_AreaIDToMaskVal>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public int Mask = Mask;

	public const string __ObjectPath = "/Game/Aki/Data/PathLine/FogLine/S_AreaIDToMaskVal.S_AreaIDToMaskVal";

	private static nint _ScriptStructPtr;

	public static bool operator ==(S_AreaIDToMaskVal left, S_AreaIDToMaskVal right)
	{
		return left.Mask == right.Mask;
	}

	public static bool operator !=(S_AreaIDToMaskVal left, S_AreaIDToMaskVal right)
	{
		return !(left == right);
	}

	public bool Equals(S_AreaIDToMaskVal other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is S_AreaIDToMaskVal other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Mask);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/PathLine/FogLine/S_AreaIDToMaskVal.S_AreaIDToMaskVal", ref _ScriptStructPtr));
	}
}
