using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 16)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportBulletDataChildren.SExportBulletDataChildren")]
public struct SExportBulletDataChildren(long BulletId, int Count, int Type) : IEqualityOperators<SExportBulletDataChildren, SExportBulletDataChildren, bool>, IEquatable<SExportBulletDataChildren>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public long BulletId = BulletId;

	[FieldOffset(8)]
	public int Count = Count;

	[FieldOffset(12)]
	public int Type = Type;

	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportBulletDataChildren.SExportBulletDataChildren";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SExportBulletDataChildren left, SExportBulletDataChildren right)
	{
		if (left.BulletId == right.BulletId && left.Count == right.Count)
		{
			return left.Type == right.Type;
		}
		return false;
	}

	public static bool operator !=(SExportBulletDataChildren left, SExportBulletDataChildren right)
	{
		return !(left == right);
	}

	public bool Equals(SExportBulletDataChildren other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SExportBulletDataChildren other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(BulletId, Count, Type);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportBulletDataChildren.SExportBulletDataChildren", ref _ScriptStructPtr));
	}
}
