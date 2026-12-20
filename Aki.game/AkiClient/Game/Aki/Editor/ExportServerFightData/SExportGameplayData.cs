using System;
using System.Numerics;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.GamePlay.DarkTide.Fight.Data.Struct;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportGameplayData.SExportGameplayData")]
public struct SExportGameplayData(TEnumAsByte<EExportGameplayType> GameplayType, TEnumAsByte<EDarkTideWeaponType> DarkTideWeaponType, int DarkTideWeaponId) : IEqualityOperators<SExportGameplayData, SExportGameplayData, bool>, IEquatable<SExportGameplayData>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public TEnumAsByte<EExportGameplayType> GameplayType = GameplayType;

	[FieldOffset(1)]
	public TEnumAsByte<EDarkTideWeaponType> DarkTideWeaponType = DarkTideWeaponType;

	[FieldOffset(4)]
	public int DarkTideWeaponId = DarkTideWeaponId;

	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportGameplayData.SExportGameplayData";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SExportGameplayData left, SExportGameplayData right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (left.GameplayType == right.GameplayType && left.DarkTideWeaponType == right.DarkTideWeaponType)
		{
			return left.DarkTideWeaponId == right.DarkTideWeaponId;
		}
		return false;
	}

	public static bool operator !=(SExportGameplayData left, SExportGameplayData right)
	{
		return !(left == right);
	}

	public bool Equals(SExportGameplayData other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SExportGameplayData other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<TEnumAsByte<EExportGameplayType>, TEnumAsByte<EDarkTideWeaponType>, int>(GameplayType, DarkTideWeaponType, DarkTideWeaponId);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportGameplayData.SExportGameplayData", ref _ScriptStructPtr));
	}
}
