using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.UiRoleCamera.Struct;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/UiRoleCamera/Struct/SUiRoleCameraOffsetSetting.SUiRoleCameraOffsetSetting")]
public struct SUiRoleCameraOffsetSetting(float 镜头浮动最大高度, float 镜头浮动最低高度, float 镜头浮动最短臂长, float 镜头浮动最长臂长) : IEqualityOperators<SUiRoleCameraOffsetSetting, SUiRoleCameraOffsetSetting, bool>, IEquatable<SUiRoleCameraOffsetSetting>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float 镜头浮动最大高度 = 镜头浮动最大高度;

	[FieldOffset(4)]
	public float 镜头浮动最低高度 = 镜头浮动最低高度;

	[FieldOffset(8)]
	public float 镜头浮动最短臂长 = 镜头浮动最短臂长;

	[FieldOffset(12)]
	public float 镜头浮动最长臂长 = 镜头浮动最长臂长;

	public const string __ObjectPath = "/Game/Aki/Data/UiRoleCamera/Struct/SUiRoleCameraOffsetSetting.SUiRoleCameraOffsetSetting";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SUiRoleCameraOffsetSetting left, SUiRoleCameraOffsetSetting right)
	{
		if (left.镜头浮动最大高度 == right.镜头浮动最大高度 && left.镜头浮动最低高度 == right.镜头浮动最低高度 && left.镜头浮动最短臂长 == right.镜头浮动最短臂长)
		{
			return left.镜头浮动最长臂长 == right.镜头浮动最长臂长;
		}
		return false;
	}

	public static bool operator !=(SUiRoleCameraOffsetSetting left, SUiRoleCameraOffsetSetting right)
	{
		return !(left == right);
	}

	public bool Equals(SUiRoleCameraOffsetSetting other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SUiRoleCameraOffsetSetting other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(镜头浮动最大高度, 镜头浮动最低高度, 镜头浮动最短臂长, 镜头浮动最长臂长);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/UiRoleCamera/Struct/SUiRoleCameraOffsetSetting.SUiRoleCameraOffsetSetting", ref _ScriptStructPtr));
	}
}
