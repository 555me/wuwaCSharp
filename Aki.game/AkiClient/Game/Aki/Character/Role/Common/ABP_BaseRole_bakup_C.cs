using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Role.Common;

[UnrealObjectPath("/Game/Aki/Character/Role/Common/ABP_BaseRole_bakup.ABP_BaseRole_bakup_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_BaseRole_bakup_C : UKuroAnimInstanceRole, IUnrealUObject, IUnrealObject, IBPI_Animation_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InterfaceJumpPressed_FunctionParams
	{
		[FieldOffset(0)]
		public float Speed;
	}

	[StructLayout(LayoutKind.Explicit, Size = 84)]
	protected ref struct __VelocityBlendLerp_FunctionParams
	{
		[FieldOffset(0)]
		public FVeloctiyBlend From;

		[FieldOffset(16)]
		public FVeloctiyBlend To;

		[FieldOffset(32)]
		public float Alpha;

		[FieldOffset(36)]
		public FVeloctiyBlend Out;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __设置跳跃速率_FunctionParams
	{
		[FieldOffset(0)]
		public float 新速率;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __计算跳跃混合_FunctionParams
	{
		[FieldOffset(0)]
		public float 速度;

		[FieldOffset(4)]
		public float 混合;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __True布尔序列输出_FunctionParams
	{
		[FieldOffset(0)]
		public byte ValArrt_Bool;

		[FieldOffset(16)]
		public int Out;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __替换角色时同步动作数据_FunctionParams
	{
		[FieldOffset(0)]
		public nint 切出角色AnimIns;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __设置头部转向状态_FunctionParams
	{
		[FieldOffset(0)]
		public SightLockMode SightMode;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InterfaceSetBodyPitch_FunctionParams
	{
		[FieldOffset(0)]
		public float TargetPitch;

		[FieldOffset(4)]
		public float Time;

		[FieldOffset(8)]
		public byte Curve;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __InterfaceControlPoint_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Offset;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __InterfaceSimulateJump_FunctionParams
	{
		[FieldOffset(0)]
		public float Speed;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __InterfaceFixHookDirect_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Offset;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __InterfaceManipulateInteractDirection_FunctionParams
	{
		[FieldOffset(0)]
		public float 角度;
	}

	[StructLayout(LayoutKind.Explicit, Size = 44)]
	protected ref struct __SetSightLockConfig_FunctionParams
	{
		[FieldOffset(0)]
		public float YawMin;

		[FieldOffset(4)]
		public float YawMax;

		[FieldOffset(8)]
		public float PitchMin;

		[FieldOffset(12)]
		public float PitchMax;

		[FieldOffset(16)]
		public float AssitLimit;

		[FieldOffset(20)]
		public FVector SightDirectInSightBone;

		[FieldOffset(32)]
		public FVector UpAxisInSightBone;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Role/Common/ABP_BaseRole_bakup.ABP_BaseRole_bakup_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_角色蓝图;

	internal static int __PropertyOffset_跳跃速度;

	internal static int __PropertyOffset_整体偏移;

	internal static int __PropertyOffset_角色Mesh;

	internal static int __PropertyOffset_整体偏移_实际使用_;

	internal static int __PropertyOffset_是否眩晕;

	internal static int __PropertyOffset_是否壁上跳跃;

	internal static int __PropertyOffset_左脚探测结果;

	private FHitResult? _左脚探测结果;

	internal static int __PropertyOffset_右脚探测结果;

	private FHitResult? _右脚探测结果;

	internal static int __PropertyOffset_是否右手进入攀爬;

	internal static int __PropertyOffset_FASLE;

	internal static int __PropertyOffset_钩索启动角度;

	internal static int __PropertyOffset_反斜登顶退出;

	internal static int __PropertyOffset_巨物拉取角度;

	internal static int __PropertyOffset_跳跃速率;

	internal static int __PropertyOffset_状态_XA;

	internal static int __PropertyOffset_XA_UD混合;

	internal static int __PropertyOffset_XA_RL混合;

	internal static int __PropertyOffset_EnableSwitchPose;

	internal static int __PropertyOffset_SwitchPoseTime;

	internal static int __PropertyOffset_上坡前倾;

	internal static int __PropertyOffset_上坡削弱IK;

	internal static int __PropertyOffset_状态_空中_风筝;

	internal static int __PropertyOffset_IsVehicleImpact;

	internal static int __PropertyOffset_VehicleCollisionStrength_0;

	internal static int __PropertyOffset_VehicleCollisionAngle_0;

	internal static int __PropertyOffset_VehicleCollisionAlpha_0;

	internal static int __PropertyOffset_VehicleCollisionMix_0;

	internal static int __PropertyOffset_VehicleSeatRot_0;

	internal static int __PropertyOffset_TestCollision;

	internal static int __PropertyOffset_VehicleSuddenMoveMix_0;

	internal static int __PropertyOffset_LastForwardSpeed_0;

	internal static int __PropertyOffset_CurForwardSpeed_0;

	internal static int __PropertyOffset_LastSeatRoll;

	internal static int __PropertyOffset_CurSeatRoll;

	internal static int __PropertyOffset_SuddenMoveCd_0;

	internal static int __PropertyOffset_SuddenMoveTrigger;

	internal static int __PropertyOffset_SuddenStopTrigger;

	internal static int __PropertyOffset_相对空中速度;

	internal static int __PropertyOffset_状态_滑轨;

	internal static int __PropertyOffset_状态_滑轨_空中;

	internal static int __PropertyOffset_滑轨落地动画;

	internal static int __PropertyOffset_状态_滑轨_空中_右侧;

	internal static int __PropertyOffset_状态_牵手_牵手中;

	internal static int __PropertyOffset_状态_牵手_被牵手中;

	internal static int __PropertyOffset_状态_牵手_范围内;

	internal static int __PropertyOffset_IsInPlotBlend;

	internal static int __PropertyOffset_移动平台IKAlpha;

	internal static int __PropertyOffset_移动平台移动中;

	internal static int __PropertyOffset_状态_基础移动替换;

	internal static int __PropertyOffset_状态_样条跑墙;

	internal static int __PropertyOffset_状态_上坡动画替换;

	internal static int __PropertyOffset_状态_强制更新源姿势;

	internal static int __PropertyOffset_状态_地区运动模式;

	internal static int __PropertyOffset_状态_载具驾驶_摩托;

	internal static int __PropertyOffset_状态_地区动作保留;

	internal static int __PropertyOffset_状态_强制关闭IK;

	internal static int __PropertyOffset_SightLockYawMin;

	internal static int __PropertyOffset_SightLockYawMax;

	internal static int __PropertyOffset_SightLockPitchMin;

	internal static int __PropertyOffset_SightLockPitchMax;

	internal static int __PropertyOffset_SightLockAssitLimit;

	internal static int __PropertyOffset_状态_关闭FB受击;

	internal static int __PropertyOffset_普通运动转基础移动BlendTime;

	internal static int __PropertyOffset_基础移动转普通运动BlendTime;

	internal static int __PropertyOffset_滑轨启用定制动作;

	internal static int __PropertyOffset_状态_滑轨_空中_前向;

	internal static int __PropertyOffset_SightDirectInSightBone;

	internal static int __PropertyOffset_UpAxisInSightBone;

	private static nint __InterfaceJumpPressed_NativeFunctionPtr;

	private static nint __更新载具信息_NativeFunctionPtr;

	private static nint __风筝移动更新_NativeFunctionPtr;

	private static nint __移动平台和上坡IK削弱_NativeFunctionPtr;

	private static nint __落地速度切割初始化_NativeFunctionPtr;

	private static nint __VelocityBlendLerp_NativeFunctionPtr;

	private static nint __XA状态更新_NativeFunctionPtr;

	private static nint __设置跳跃速率_NativeFunctionPtr;

	private static nint __冰冻结束事件_NativeFunctionPtr;

	private static nint __计算跳跃混合_NativeFunctionPtr;

	private static nint __CleanAnimVariable_NativeFunctionPtr;

	private static nint __True布尔序列输出_NativeFunctionPtr;

	private static nint __更新上传_NativeFunctionPtr;

	private static nint __初始化Tag_NativeFunctionPtr;

	private static nint __替换角色时同步动作数据_NativeFunctionPtr;

	private static nint __设置头部转向状态_NativeFunctionPtr;

	private static nint __BlueprintInitializeAnimation_NativeFunctionPtr;

	private static nint __ClimbDash_NativeFunctionPtr;

	private static nint __TestFk_NativeFunctionPtr;

	private static nint __BlueprintUpdateAnimation_NativeFunctionPtr;

	private static nint __InterfaceSetBodyPitch_NativeFunctionPtr;

	private static nint __InterfaceControlPoint_NativeFunctionPtr;

	private static nint __OnComponentStart_NativeFunctionPtr;

	private static nint __InterfaceSimulateJump_NativeFunctionPtr;

	private static nint __InterfaceFixHookDirect_NativeFunctionPtr;

	private static nint __ClearClimbDash_NativeFunctionPtr;

	private static nint __InterfaceManipulateInteractDirection_NativeFunctionPtr;

	private static nint __PlotBlendIn_NativeFunctionPtr;

	private static nint __NoExpose_NativeFunctionPtr;

	private static nint __SetSightLockConfig_NativeFunctionPtr;

	public unsafe TsBaseCharacter? 角色蓝图
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsBaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色蓝图));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色蓝图), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float 跳跃速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃速度) = value;
		}
	}

	public unsafe FVector 整体偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_整体偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_整体偏移), value);
		}
	}

	public unsafe USkeletalMeshComponent? 角色Mesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色Mesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色Mesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVector 整体偏移_实际使用_
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_整体偏移_实际使用_));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_整体偏移_实际使用_), value);
		}
	}

	public unsafe bool 是否眩晕
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否眩晕);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否眩晕) = value;
		}
	}

	public unsafe bool 是否壁上跳跃
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否壁上跳跃);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否壁上跳跃) = value;
		}
	}

	public FHitResult 左脚探测结果
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FHitResult obj = _左脚探测结果;
			if (obj == null)
			{
				FHitResult val = new FHitResult(((UnrealObject)this).NativePtr + __PropertyOffset_左脚探测结果, (UnrealObject)(object)this);
				FHitResult val2 = val;
				_左脚探测结果 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_左脚探测结果, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FHitResult 右脚探测结果
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FHitResult obj = _右脚探测结果;
			if (obj == null)
			{
				FHitResult val = new FHitResult(((UnrealObject)this).NativePtr + __PropertyOffset_右脚探测结果, (UnrealObject)(object)this);
				FHitResult val2 = val;
				_右脚探测结果 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_右脚探测结果, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool 是否右手进入攀爬
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否右手进入攀爬);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否右手进入攀爬) = value;
		}
	}

	public unsafe bool FASLE
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FASLE);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FASLE) = value;
		}
	}

	public unsafe float 钩索启动角度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩索启动角度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩索启动角度) = value;
		}
	}

	public unsafe byte 反斜登顶退出
	{
		get
		{
			return *(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_反斜登顶退出);
		}
		set
		{
			*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_反斜登顶退出) = value;
		}
	}

	public unsafe float 巨物拉取角度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_巨物拉取角度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_巨物拉取角度) = value;
		}
	}

	public unsafe float 跳跃速率
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃速率);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃速率) = value;
		}
	}

	public unsafe bool 状态_XA
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_XA);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_XA) = value;
		}
	}

	public unsafe float XA_UD混合
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_XA_UD混合);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_XA_UD混合) = value;
		}
	}

	public unsafe float XA_RL混合
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_XA_RL混合);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_XA_RL混合) = value;
		}
	}

	public unsafe bool EnableSwitchPose
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableSwitchPose);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableSwitchPose) = value;
		}
	}

	public unsafe float SwitchPoseTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SwitchPoseTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SwitchPoseTime) = value;
		}
	}

	public unsafe float 上坡前倾
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_上坡前倾);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_上坡前倾) = value;
		}
	}

	public unsafe float 上坡削弱IK
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_上坡削弱IK);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_上坡削弱IK) = value;
		}
	}

	public unsafe bool 状态_空中_风筝
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_空中_风筝);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_空中_风筝) = value;
		}
	}

	public unsafe bool IsVehicleImpact
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsVehicleImpact);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsVehicleImpact) = value;
		}
	}

	public unsafe float VehicleCollisionStrength_0
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionStrength_0);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionStrength_0) = value;
		}
	}

	public unsafe float VehicleCollisionAngle_0
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionAngle_0);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionAngle_0) = value;
		}
	}

	public unsafe float VehicleCollisionAlpha_0
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionAlpha_0);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionAlpha_0) = value;
		}
	}

	public unsafe FVector4 VehicleCollisionMix_0
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector4>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionMix_0));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionMix_0), value);
		}
	}

	public unsafe FRotator VehicleSeatRot_0
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleSeatRot_0));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleSeatRot_0), value);
		}
	}

	public unsafe bool TestCollision
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TestCollision);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TestCollision) = value;
		}
	}

	public unsafe FVector4 VehicleSuddenMoveMix_0
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector4>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleSuddenMoveMix_0));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleSuddenMoveMix_0), value);
		}
	}

	public unsafe float LastForwardSpeed_0
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastForwardSpeed_0);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastForwardSpeed_0) = value;
		}
	}

	public unsafe float CurForwardSpeed_0
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurForwardSpeed_0);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurForwardSpeed_0) = value;
		}
	}

	public unsafe float LastSeatRoll
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastSeatRoll);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastSeatRoll) = value;
		}
	}

	public unsafe float CurSeatRoll
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurSeatRoll);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurSeatRoll) = value;
		}
	}

	public unsafe float SuddenMoveCd_0
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SuddenMoveCd_0);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SuddenMoveCd_0) = value;
		}
	}

	public unsafe bool SuddenMoveTrigger
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SuddenMoveTrigger);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SuddenMoveTrigger) = value;
		}
	}

	public unsafe bool SuddenStopTrigger
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SuddenStopTrigger);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SuddenStopTrigger) = value;
		}
	}

	public unsafe FVector 相对空中速度
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_相对空中速度));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_相对空中速度), value);
		}
	}

	public unsafe bool 状态_滑轨
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_滑轨);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_滑轨) = value;
		}
	}

	public unsafe bool 状态_滑轨_空中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_滑轨_空中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_滑轨_空中) = value;
		}
	}

	public unsafe bool 滑轨落地动画
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨落地动画);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨落地动画) = value;
		}
	}

	public unsafe bool 状态_滑轨_空中_右侧
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_滑轨_空中_右侧);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_滑轨_空中_右侧) = value;
		}
	}

	public unsafe bool 状态_牵手_牵手中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_牵手_牵手中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_牵手_牵手中) = value;
		}
	}

	public unsafe bool 状态_牵手_被牵手中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_牵手_被牵手中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_牵手_被牵手中) = value;
		}
	}

	public unsafe bool 状态_牵手_范围内
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_牵手_范围内);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_牵手_范围内) = value;
		}
	}

	public unsafe bool IsInPlotBlend
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInPlotBlend);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInPlotBlend) = value;
		}
	}

	public unsafe float 移动平台IKAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动平台IKAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动平台IKAlpha) = value;
		}
	}

	public unsafe bool 移动平台移动中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动平台移动中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动平台移动中) = value;
		}
	}

	public unsafe bool 状态_基础移动替换
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_基础移动替换);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_基础移动替换) = value;
		}
	}

	public unsafe bool 状态_样条跑墙
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_样条跑墙);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_样条跑墙) = value;
		}
	}

	public unsafe bool 状态_上坡动画替换
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_上坡动画替换);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_上坡动画替换) = value;
		}
	}

	public unsafe bool 状态_强制更新源姿势
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_强制更新源姿势);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_强制更新源姿势) = value;
		}
	}

	public unsafe bool 状态_地区运动模式
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地区运动模式);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地区运动模式) = value;
		}
	}

	public unsafe bool 状态_载具驾驶_摩托
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_载具驾驶_摩托);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_载具驾驶_摩托) = value;
		}
	}

	public unsafe bool 状态_地区动作保留
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地区动作保留);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地区动作保留) = value;
		}
	}

	public unsafe bool 状态_强制关闭IK
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_强制关闭IK);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_强制关闭IK) = value;
		}
	}

	public unsafe float SightLockYawMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockYawMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockYawMin) = value;
		}
	}

	public unsafe float SightLockYawMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockYawMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockYawMax) = value;
		}
	}

	public unsafe float SightLockPitchMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockPitchMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockPitchMin) = value;
		}
	}

	public unsafe float SightLockPitchMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockPitchMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockPitchMax) = value;
		}
	}

	public unsafe float SightLockAssitLimit
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockAssitLimit);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockAssitLimit) = value;
		}
	}

	public unsafe bool 状态_关闭FB受击
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_关闭FB受击);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_关闭FB受击) = value;
		}
	}

	public unsafe float 普通运动转基础移动BlendTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_普通运动转基础移动BlendTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_普通运动转基础移动BlendTime) = value;
		}
	}

	public unsafe float 基础移动转普通运动BlendTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础移动转普通运动BlendTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础移动转普通运动BlendTime) = value;
		}
	}

	public unsafe bool 滑轨启用定制动作
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨启用定制动作);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨启用定制动作) = value;
		}
	}

	public unsafe bool 状态_滑轨_空中_前向
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_滑轨_空中_前向);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_滑轨_空中_前向) = value;
		}
	}

	public unsafe FVector SightDirectInSightBone
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightDirectInSightBone));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightDirectInSightBone), value);
		}
	}

	public unsafe FVector UpAxisInSightBone
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpAxisInSightBone));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpAxisInSightBone), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Role/Common/ABP_BaseRole_bakup.ABP_BaseRole_bakup_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_BaseRole_bakup_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_BaseRole_bakup_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void InterfaceJumpPressed(ref float Speed)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceJumpPressed_FunctionParams* ptr = (__InterfaceJumpPressed_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceJumpPressed_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Speed = Speed;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceJumpPressed_NativeFunctionPtr, (void*)ptr);
		Speed = ptr->Speed;
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新载具信息()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新载具信息_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 风筝移动更新()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __风筝移动更新_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 移动平台和上坡IK削弱()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __移动平台和上坡IK削弱_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 落地速度切割初始化()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __落地速度切割初始化_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void VelocityBlendLerp(FVeloctiyBlend From, FVeloctiyBlend To, float Alpha, ref FVeloctiyBlend Out)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		__VelocityBlendLerp_FunctionParams* ptr = (__VelocityBlendLerp_FunctionParams*)(((long)stackalloc byte[99] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__VelocityBlendLerp_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->From, From);
		Unsafe.Write(&ptr->To, To);
		ptr->Alpha = Alpha;
		Unsafe.Write(&ptr->Out, Out);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __VelocityBlendLerp_NativeFunctionPtr, (void*)ptr);
		Out = ptr->Out;
	}

	[SkipLocalsInit]
	public unsafe virtual void XA状态更新()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __XA状态更新_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置跳跃速率(float 新速率)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__设置跳跃速率_FunctionParams* ptr = (__设置跳跃速率_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置跳跃速率_NativeFunctionPtr), (void*)ptr, 1);
		ptr->新速率 = 新速率;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置跳跃速率_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 冰冻结束事件()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __冰冻结束事件_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 计算跳跃混合(float 速度, ref float 混合)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__计算跳跃混合_FunctionParams* ptr = (__计算跳跃混合_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__计算跳跃混合_NativeFunctionPtr), (void*)ptr, 1);
		ptr->速度 = 速度;
		ptr->混合 = 混合;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __计算跳跃混合_NativeFunctionPtr, (void*)ptr);
		混合 = ptr->混合;
	}

	[SkipLocalsInit]
	public unsafe virtual void CleanAnimVariable()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CleanAnimVariable_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void True布尔序列输出(ref TArray<bool>? ValArrt_Bool, ref int Out)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		__True布尔序列输出_FunctionParams* ptr = (__True布尔序列输出_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__True布尔序列输出_NativeFunctionPtr), (void*)ptr, 1);
		TArray<bool>? obj = ValArrt_Bool;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<bool>(obj, (nint)(&ptr->ValArrt_Bool));
		}
		ptr->Out = Out;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __True布尔序列输出_NativeFunctionPtr, (void*)ptr);
		TArray<bool>? obj2 = ValArrt_Bool;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->ValArrt_Bool));
		}
		Out = ptr->Out;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__True布尔序列输出_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新上传()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新上传_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 初始化Tag()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __初始化Tag_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 替换角色时同步动作数据(ABP_BaseRole_C? 切出角色AnimIns)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__替换角色时同步动作数据_FunctionParams* ptr = (__替换角色时同步动作数据_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__替换角色时同步动作数据_NativeFunctionPtr), (void*)ptr, 1);
		ptr->切出角色AnimIns = ((切出角色AnimIns != null) ? ((UnrealObject)切出角色AnimIns).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __替换角色时同步动作数据_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置头部转向状态(SightLockMode SightMode)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__设置头部转向状态_FunctionParams* ptr = (__设置头部转向状态_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置头部转向状态_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->SightMode, SightMode);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置头部转向状态_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void BlueprintInitializeAnimation()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BlueprintInitializeAnimation_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BlueprintInitializeAnimation_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BlueprintInitializeAnimation_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClimbDash()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClimbDash_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TestFk()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TestFk_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void BlueprintUpdateAnimation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BlueprintUpdateAnimation_Implementation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void InterfaceSetBodyPitch(float TargetPitch, float Time, SFloatCurve? Curve)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceSetBodyPitch_FunctionParams* ptr = (__InterfaceSetBodyPitch_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceSetBodyPitch_NativeFunctionPtr), (void*)ptr, 1);
		ptr->TargetPitch = TargetPitch;
		ptr->Time = Time;
		if ((UnrealScriptStructProxy)(object)Curve != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SFloatCurve.StaticStruct(), (nint)(&ptr->Curve), ((UnrealObject)Curve).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceSetBodyPitch_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void InterfaceControlPoint(FVector Offset)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceControlPoint_FunctionParams* ptr = (__InterfaceControlPoint_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceControlPoint_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Offset, Offset);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceControlPoint_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void OnComponentStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnComponentStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnComponentStart_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnComponentStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InterfaceSimulateJump(float Speed)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceSimulateJump_FunctionParams* ptr = (__InterfaceSimulateJump_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceSimulateJump_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Speed = Speed;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceSimulateJump_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void InterfaceFixHookDirect(FVector Offset)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceFixHookDirect_FunctionParams* ptr = (__InterfaceFixHookDirect_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceFixHookDirect_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Offset, Offset);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceFixHookDirect_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearClimbDash()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearClimbDash_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InterfaceManipulateInteractDirection(float 角度)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceManipulateInteractDirection_FunctionParams* ptr = (__InterfaceManipulateInteractDirection_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceManipulateInteractDirection_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角度 = 角度;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceManipulateInteractDirection_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlotBlendIn()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlotBlendIn_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void NoExpose()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __NoExpose_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetSightLockConfig(float YawMin, float YawMax, float PitchMin, float PitchMax, float AssitLimit, FVector SightDirectInSightBone, FVector UpAxisInSightBone)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		__SetSightLockConfig_FunctionParams* ptr = (__SetSightLockConfig_FunctionParams*)(((long)stackalloc byte[59] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetSightLockConfig_NativeFunctionPtr), (void*)ptr, 1);
		ptr->YawMin = YawMin;
		ptr->YawMax = YawMax;
		ptr->PitchMin = PitchMin;
		ptr->PitchMax = PitchMax;
		ptr->AssitLimit = AssitLimit;
		Unsafe.Write(&ptr->SightDirectInSightBone, SightDirectInSightBone);
		Unsafe.Write(&ptr->UpAxisInSightBone, UpAxisInSightBone);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetSightLockConfig_NativeFunctionPtr, (void*)ptr);
	}

	protected ABP_BaseRole_bakup_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
