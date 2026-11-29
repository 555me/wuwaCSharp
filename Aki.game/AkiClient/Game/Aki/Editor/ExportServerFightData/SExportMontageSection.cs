using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 32)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportMontageSection.SExportMontageSection")]
public struct SExportMontageSection(FName SectionName, float SectionBegin, float SectionEnd, FName NextSection) : IEqualityOperators<SExportMontageSection, SExportMontageSection, bool>, IEquatable<SExportMontageSection>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FName SectionName = SectionName;

	[FieldOffset(12)]
	public float SectionBegin = SectionBegin;

	[FieldOffset(16)]
	public float SectionEnd = SectionEnd;

	[FieldOffset(20)]
	public FName NextSection = NextSection;

	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportMontageSection.SExportMontageSection";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SExportMontageSection left, SExportMontageSection right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (left.SectionName == right.SectionName && left.SectionBegin == right.SectionBegin && left.SectionEnd == right.SectionEnd)
		{
			return left.NextSection == right.NextSection;
		}
		return false;
	}

	public static bool operator !=(SExportMontageSection left, SExportMontageSection right)
	{
		return !(left == right);
	}

	public bool Equals(SExportMontageSection other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SExportMontageSection other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return HashCode.Combine<FName, float, float, FName>(SectionName, SectionBegin, SectionEnd, NextSection);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportMontageSection.SExportMontageSection", ref _ScriptStructPtr));
	}
}
