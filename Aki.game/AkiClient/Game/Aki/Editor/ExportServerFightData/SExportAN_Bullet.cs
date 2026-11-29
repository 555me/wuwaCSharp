using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 8)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/SExportAN_Bullet.SExportAN_Bullet")]
public struct SExportAN_Bullet(long BulletId) : IEqualityOperators<SExportAN_Bullet, SExportAN_Bullet, bool>, IEquatable<SExportAN_Bullet>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public long BulletId = BulletId;

	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/SExportAN_Bullet.SExportAN_Bullet";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SExportAN_Bullet left, SExportAN_Bullet right)
	{
		return left.BulletId == right.BulletId;
	}

	public static bool operator !=(SExportAN_Bullet left, SExportAN_Bullet right)
	{
		return !(left == right);
	}

	public bool Equals(SExportAN_Bullet other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SExportAN_Bullet other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(BulletId);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/SExportAN_Bullet.SExportAN_Bullet", ref _ScriptStructPtr));
	}
}
