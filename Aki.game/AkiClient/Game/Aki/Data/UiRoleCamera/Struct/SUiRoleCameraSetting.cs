using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.UiRoleCamera.Struct;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 84)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/UiRoleCamera/Struct/SUiRoleCameraSetting.SUiRoleCameraSetting")]
public struct SUiRoleCameraSetting(float 镜头Yaw灵敏度系数, float 镜头Pitch灵敏度系数, float 镜头缩放灵敏度系数, float 角色开始虚化仰视角, float 角色最大虚化仰视角, float Yaw限制Min, float Yaw限制Max, float Pitch限制Min, float Pitch限制Max, float 最小臂长, float 最大臂长, float 倍化手柄输入倍率, float 角色开始虚化距离, float 角色最大虚化距离, float 相机动画过程中角色开始虚化距离, float 相机动画过程中角色最大虚化距离, float 相机相对角色的最低高度, float 移动端旋转输入倍率, float 移动端缩放输入倍率, float 最大臂长时的光圈, float 最小臂长时的光圈) : IEqualityOperators<SUiRoleCameraSetting, SUiRoleCameraSetting, bool>, IEquatable<SUiRoleCameraSetting>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float 镜头Yaw灵敏度系数 = 镜头Yaw灵敏度系数;

	[FieldOffset(4)]
	public float 镜头Pitch灵敏度系数 = 镜头Pitch灵敏度系数;

	[FieldOffset(8)]
	public float 镜头缩放灵敏度系数 = 镜头缩放灵敏度系数;

	[FieldOffset(12)]
	public float 角色开始虚化仰视角 = 角色开始虚化仰视角;

	[FieldOffset(16)]
	public float 角色最大虚化仰视角 = 角色最大虚化仰视角;

	[FieldOffset(20)]
	public float Yaw限制Min = Yaw限制Min;

	[FieldOffset(24)]
	public float Yaw限制Max = Yaw限制Max;

	[FieldOffset(28)]
	public float Pitch限制Min = Pitch限制Min;

	[FieldOffset(32)]
	public float Pitch限制Max = Pitch限制Max;

	[FieldOffset(36)]
	public float 最小臂长 = 最小臂长;

	[FieldOffset(40)]
	public float 最大臂长 = 最大臂长;

	[FieldOffset(44)]
	public float 倍化手柄输入倍率 = 倍化手柄输入倍率;

	[FieldOffset(48)]
	public float 角色开始虚化距离 = 角色开始虚化距离;

	[FieldOffset(52)]
	public float 角色最大虚化距离 = 角色最大虚化距离;

	[FieldOffset(56)]
	public float 相机动画过程中角色开始虚化距离 = 相机动画过程中角色开始虚化距离;

	[FieldOffset(60)]
	public float 相机动画过程中角色最大虚化距离 = 相机动画过程中角色最大虚化距离;

	[FieldOffset(64)]
	public float 相机相对角色的最低高度 = 相机相对角色的最低高度;

	[FieldOffset(68)]
	public float 移动端旋转输入倍率 = 移动端旋转输入倍率;

	[FieldOffset(72)]
	public float 移动端缩放输入倍率 = 移动端缩放输入倍率;

	[FieldOffset(76)]
	public float 最大臂长时的光圈 = 最大臂长时的光圈;

	[FieldOffset(80)]
	public float 最小臂长时的光圈 = 最小臂长时的光圈;

	public const string __ObjectPath = "/Game/Aki/Data/UiRoleCamera/Struct/SUiRoleCameraSetting.SUiRoleCameraSetting";

	private static nint _ScriptStructPtr;

	public static bool operator ==(SUiRoleCameraSetting left, SUiRoleCameraSetting right)
	{
		if (left.镜头Yaw灵敏度系数 == right.镜头Yaw灵敏度系数 && left.镜头Pitch灵敏度系数 == right.镜头Pitch灵敏度系数 && left.镜头缩放灵敏度系数 == right.镜头缩放灵敏度系数 && left.角色开始虚化仰视角 == right.角色开始虚化仰视角 && left.角色最大虚化仰视角 == right.角色最大虚化仰视角 && left.Yaw限制Min == right.Yaw限制Min && left.Yaw限制Max == right.Yaw限制Max && left.Pitch限制Min == right.Pitch限制Min && left.Pitch限制Max == right.Pitch限制Max && left.最小臂长 == right.最小臂长 && left.最大臂长 == right.最大臂长 && left.倍化手柄输入倍率 == right.倍化手柄输入倍率 && left.角色开始虚化距离 == right.角色开始虚化距离 && left.角色最大虚化距离 == right.角色最大虚化距离 && left.相机动画过程中角色开始虚化距离 == right.相机动画过程中角色开始虚化距离 && left.相机动画过程中角色最大虚化距离 == right.相机动画过程中角色最大虚化距离 && left.相机相对角色的最低高度 == right.相机相对角色的最低高度 && left.移动端旋转输入倍率 == right.移动端旋转输入倍率 && left.移动端缩放输入倍率 == right.移动端缩放输入倍率 && left.最大臂长时的光圈 == right.最大臂长时的光圈)
		{
			return left.最小臂长时的光圈 == right.最小臂长时的光圈;
		}
		return false;
	}

	public static bool operator !=(SUiRoleCameraSetting left, SUiRoleCameraSetting right)
	{
		return !(left == right);
	}

	public bool Equals(SUiRoleCameraSetting other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is SUiRoleCameraSetting other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		HashCode hashCode = default;
		hashCode.Add(镜头Yaw灵敏度系数);
		hashCode.Add(镜头Pitch灵敏度系数);
		hashCode.Add(镜头缩放灵敏度系数);
		hashCode.Add(角色开始虚化仰视角);
		hashCode.Add(角色最大虚化仰视角);
		hashCode.Add(Yaw限制Min);
		hashCode.Add(Yaw限制Max);
		hashCode.Add(Pitch限制Min);
		hashCode.Add(Pitch限制Max);
		hashCode.Add(最小臂长);
		hashCode.Add(最大臂长);
		hashCode.Add(倍化手柄输入倍率);
		hashCode.Add(角色开始虚化距离);
		hashCode.Add(角色最大虚化距离);
		hashCode.Add(相机动画过程中角色开始虚化距离);
		hashCode.Add(相机动画过程中角色最大虚化距离);
		hashCode.Add(相机相对角色的最低高度);
		hashCode.Add(移动端旋转输入倍率);
		hashCode.Add(移动端缩放输入倍率);
		hashCode.Add(最大臂长时的光圈);
		hashCode.Add(最小臂长时的光圈);
		return hashCode.ToHashCode();
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/UiRoleCamera/Struct/SUiRoleCameraSetting.SUiRoleCameraSetting", ref _ScriptStructPtr));
	}
}
