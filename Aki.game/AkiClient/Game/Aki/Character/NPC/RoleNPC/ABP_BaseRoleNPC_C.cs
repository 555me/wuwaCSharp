using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.AI.AIFunctionCommon;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.NPC.RoleNPC;

[UnrealObjectPath("/Game/Aki/Character/NPC/RoleNPC/ABP_BaseRoleNPC.ABP_BaseRoleNPC_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_BaseRoleNPC_C : UKuroAnimInstanceChar, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __设置头部转向状态_FunctionParams
	{
		[FieldOffset(0)]
		public SightLockMode SightMode;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __更新头部转向_FunctionParams
	{
		[FieldOffset(0)]
		public FRotator NewParam;
	}

	[StructLayout(LayoutKind.Explicit, Size = 6)]
	protected ref struct __是否需要移动_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __MovementChanged_FunctionParams
	{
		[FieldOffset(0)]
		public nint Character;

		[FieldOffset(8)]
		public TEnumAsByte<EMovementMode> PrevMovementMode;

		[FieldOffset(9)]
		public byte PreviousCustomMode;
	}

	public const string __ObjectPath = "/Game/Aki/Character/NPC/RoleNPC/ABP_BaseRoleNPC.ABP_BaseRoleNPC_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_角色蓝图;

	internal static int __PropertyOffset_DeltaTimeX;

	internal static int __PropertyOffset_速度向量;

	internal static int __PropertyOffset_加速度;

	internal static int __PropertyOffset_移动输入向量;

	internal static int __PropertyOffset_是否正在移动;

	internal static int __PropertyOffset_是否有移动输入;

	internal static int __PropertyOffset_速度;

	internal static int __PropertyOffset_瞄准旋转;

	internal static int __PropertyOffset_是否将要移动;

	internal static int __PropertyOffset_正在旋转;

	internal static int __PropertyOffset_旋转速度;

	internal static int __PropertyOffset_旋转混合;

	internal static int __PropertyOffset_速度混合;

	internal static int __PropertyOffset_相对加速度;

	internal static int __PropertyOffset_地上倾斜量平滑速度;

	internal static int __PropertyOffset_移动方向;

	internal static int __PropertyOffset_站立播放速率;

	internal static int __PropertyOffset_走跑混合;

	internal static int __PropertyOffset_站立走步幅混合曲线;

	internal static int __PropertyOffset_站立跑步幅混合曲线;

	internal static int __PropertyOffset_步幅混合;

	internal static int __PropertyOffset_动画行走速度;

	internal static int __PropertyOffset_动画跑步速度;

	internal static int __PropertyOffset_动画疾跑速度;

	internal static int __PropertyOffset_RelativeSpeedBlendCurve;

	internal static int __PropertyOffset_整体偏移;

	internal static int __PropertyOffset_角色Mesh;

	internal static int __PropertyOffset_整体偏移_实际使用_;

	internal static int __PropertyOffset_上一帧模型位置;

	internal static int __PropertyOffset_IsAutonomousProxy;

	internal static int __PropertyOffset_瞄准面向;

	internal static int __PropertyOffset_瞄准仰角;

	internal static int __PropertyOffset_当前坡度;

	internal static int __PropertyOffset_视线修正Alpha;

	internal static int __PropertyOffset_看向位置;

	internal static int __PropertyOffset_CachePercent_LR;

	internal static int __PropertyOffset_CachePercent_FB;

	internal static int __PropertyOffset_角色向前向量;

	internal static int __PropertyOffset_外部方向输入;

	internal static int __PropertyOffset_是否需要原地转身;

	internal static int __PropertyOffset_右转;

	internal static int __PropertyOffset_状态_跑停;

	internal static int __PropertyOffset_状态_跑停_RunStop;

	internal static int __PropertyOffset_状态_跑停_SprintStop;

	internal static int __PropertyOffset_状态_跑停_WalkStop;

	internal static int __PropertyOffset_状态_地面_Sprint;

	internal static int __PropertyOffset_状态_地面_Walk;

	internal static int __PropertyOffset_状态_地面_Run;

	internal static int __PropertyOffset_状态_牵手_牵手中;

	internal static int __PropertyOffset_状态_牵手_被牵手中;

	internal static int __PropertyOffset_状态_牵手_范围内;

	internal static int __PropertyOffset_状态_牵手_接受邀请中;

	internal static int __PropertyOffset_CharMoveState;

	internal static int __PropertyOffset_ExpresionAlpha;

	internal static int __PropertyOffset_RandomEpresionEndTime;

	internal static int __PropertyOffset_眨眼动画时长;

	internal static int __PropertyOffset_此轮眨眼动画总时长;

	internal static int __PropertyOffset_角色旋转;

	internal static int __PropertyOffset_原地旋转偏差角;

	internal static int __PropertyOffset_移动时是否有阻挡;

	internal static int __PropertyOffset_TimeSeconds;

	internal static int __PropertyOffset_InSequenceAlpha;

	internal static int __PropertyOffset_缓存角色位置;

	internal static int __PropertyOffset_AngelToStepLength;

	internal static int __PropertyOffset_Angle_to_Step_Frequency;

	internal static int __PropertyOffset_综合旋转;

	internal static int __PropertyOffset_上一帧位置;

	internal static int __PropertyOffset_角色位移;

	internal static int __PropertyOffset_眨眼中;

	internal static int __PropertyOffset_身高;

	internal static int __PropertyOffset_bComponentStart;

	internal static int __PropertyOffset_CharPositionState;

	internal static int __PropertyOffset_CharCameraState;

	internal static int __PropertyOffset_Ts逻辑变量集;

	internal static int __PropertyOffset_不进行_IK_Lerp;

	internal static int __PropertyOffset_IK模式;

	internal static int __PropertyOffset_使用混合空间;

	internal static int __PropertyOffset_看向角度;

	internal static int __PropertyOffset_VehicleCollisionMix;

	internal static int __PropertyOffset_IsVehicleImpact;

	internal static int __PropertyOffset_VehicleSeatRot;

	internal static int __PropertyOffset_VehicleCollisionAngle;

	internal static int __PropertyOffset_VehicleCollisionStrength;

	internal static int __PropertyOffset_VehicleCollisionAlpha;

	internal static int __PropertyOffset_SuddenMoveTrigger;

	internal static int __PropertyOffset_VehicleSuddenMoveMix;

	internal static int __PropertyOffset_CurForwardSpeed;

	internal static int __PropertyOffset_LastForwardSpeed;

	internal static int __PropertyOffset_CurSeatRoll;

	internal static int __PropertyOffset_SuddenMoveCd;

	internal static int __PropertyOffset_SuddenStopTrigger;

	internal static int __PropertyOffset_LastSeatRoll;

	internal static int __PropertyOffset_EnableSwitchPose;

	internal static int __PropertyOffset_SwitchPoseTime;

	internal static int __PropertyOffset_IsInPlotBlend;

	internal static int __PropertyOffset_状态_叠加层_手臂叠加层左手;

	internal static int __PropertyOffset_状态_叠加层_手臂叠加层右手;

	internal static int __PropertyOffset_状态_叠加层_下半身通用融合;

	internal static int __PropertyOffset_站立叠加倾斜量;

	internal static int __PropertyOffset_是否待机表演;

	internal static int __PropertyOffset_待机表演间隔;

	internal static int __PropertyOffset_当前待机表演计时;

	internal static int __PropertyOffset_禁用眨眼;

	internal static int __PropertyOffset_状态_乘坐载具;

	internal static int __PropertyOffset_状态_地区运动模式;

	internal static int __PropertyOffset_眨眼曲线覆盖蒙太奇;

	private static nint __重置坐下待机计时_NativeFunctionPtr;

	private static nint __更新坐下待机计时_NativeFunctionPtr;

	private static nint __更新牵手组件参数_NativeFunctionPtr;

	private static nint __更新载具信息_NativeFunctionPtr;

	private static nint __初始化身高_NativeFunctionPtr;

	private static nint __组件参数动画蓝图初始化绑定_NativeFunctionPtr;

	private static nint __绑定组件参数_NativeFunctionPtr;

	private static nint __更新移动信息_NativeFunctionPtr;

	private static nint __更新角色信息_NativeFunctionPtr;

	private static nint __更新状态参数信息_NativeFunctionPtr;

	private static nint __切换地面移动模式时高度补差_NativeFunctionPtr;

	private static nint __更新上传_NativeFunctionPtr;

	private static nint __更新时间参数_NativeFunctionPtr;

	private static nint __更新网络参数_NativeFunctionPtr;

	private static nint __更新动画组件参数_NativeFunctionPtr;

	private static nint __更新移动组件参数_NativeFunctionPtr;

	private static nint __更新随机表演_NativeFunctionPtr;

	private static nint __更新角色状态_NativeFunctionPtr;

	private static nint __设置头部转向状态_NativeFunctionPtr;

	private static nint __更新头部转向_NativeFunctionPtr;

	private static nint __更新_IK信息_NativeFunctionPtr;

	private static nint __原地旋转检查_NativeFunctionPtr;

	private static nint __更新旋转信息_NativeFunctionPtr;

	private static nint __是否需要移动_NativeFunctionPtr;

	private static nint __BlueprintUpdateAnimation_NativeFunctionPtr;

	private static nint __BlueprintInitializeAnimation_NativeFunctionPtr;

	private static nint __OnComponentStart_NativeFunctionPtr;

	private static nint __MovementChanged_NativeFunctionPtr;

	private static nint __PlotBlendIn_NativeFunctionPtr;

	private static nint __NoExpose_NativeFunctionPtr;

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

	public unsafe float DeltaTimeX
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaTimeX);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaTimeX) = value;
		}
	}

	public unsafe FVector 速度向量
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_速度向量));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_速度向量), value);
		}
	}

	public unsafe FVector 加速度
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_加速度));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_加速度), value);
		}
	}

	public unsafe FVector 移动输入向量
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动输入向量));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动输入向量), value);
		}
	}

	public unsafe bool 是否正在移动
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否正在移动);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否正在移动) = value;
		}
	}

	public unsafe bool 是否有移动输入
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否有移动输入);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否有移动输入) = value;
		}
	}

	public unsafe float 速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_速度) = value;
		}
	}

	public unsafe FRotator 瞄准旋转
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_瞄准旋转));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_瞄准旋转), value);
		}
	}

	public unsafe bool 是否将要移动
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否将要移动);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否将要移动) = value;
		}
	}

	public unsafe bool 正在旋转
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_正在旋转);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_正在旋转) = value;
		}
	}

	public unsafe float 旋转速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转速度) = value;
		}
	}

	public unsafe float 旋转混合
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转混合);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转混合) = value;
		}
	}

	public unsafe FVeloctiyBlend 速度混合
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVeloctiyBlend>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_速度混合));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_速度混合), value);
		}
	}

	public unsafe FVector 相对加速度
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_相对加速度));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_相对加速度), value);
		}
	}

	public unsafe float 地上倾斜量平滑速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_地上倾斜量平滑速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_地上倾斜量平滑速度) = value;
		}
	}

	public unsafe TEnumAsByte<EMovementDirection> 移动方向
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EMovementDirection>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动方向));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动方向), value);
		}
	}

	public unsafe float 站立播放速率
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_站立播放速率);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_站立播放速率) = value;
		}
	}

	public unsafe float 走跑混合
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_走跑混合);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_走跑混合) = value;
		}
	}

	public unsafe UCurveFloat? 站立走步幅混合曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_站立走步幅混合曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_站立走步幅混合曲线), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCurveFloat? 站立跑步幅混合曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_站立跑步幅混合曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_站立跑步幅混合曲线), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float 步幅混合
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_步幅混合);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_步幅混合) = value;
		}
	}

	public unsafe float 动画行走速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_动画行走速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_动画行走速度) = value;
		}
	}

	public unsafe float 动画跑步速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_动画跑步速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_动画跑步速度) = value;
		}
	}

	public unsafe float 动画疾跑速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_动画疾跑速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_动画疾跑速度) = value;
		}
	}

	public unsafe UCurveFloat? RelativeSpeedBlendCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeSpeedBlendCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeSpeedBlendCurve), (IUnrealUObject)(object)value);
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

	public unsafe FVector 上一帧模型位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_上一帧模型位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_上一帧模型位置), value);
		}
	}

	public unsafe bool IsAutonomousProxy
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousProxy);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousProxy) = value;
		}
	}

	public unsafe float 瞄准面向
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_瞄准面向);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_瞄准面向) = value;
		}
	}

	public unsafe float 瞄准仰角
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_瞄准仰角);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_瞄准仰角) = value;
		}
	}

	public unsafe float 当前坡度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前坡度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前坡度) = value;
		}
	}

	public unsafe float 视线修正Alpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_视线修正Alpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_视线修正Alpha) = value;
		}
	}

	public unsafe FVector 看向位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_看向位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_看向位置), value);
		}
	}

	public unsafe float CachePercent_LR
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachePercent_LR);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachePercent_LR) = value;
		}
	}

	public unsafe float CachePercent_FB
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachePercent_FB);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachePercent_FB) = value;
		}
	}

	public unsafe FVector 角色向前向量
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色向前向量));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色向前向量), value);
		}
	}

	public unsafe FVector 外部方向输入
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_外部方向输入));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_外部方向输入), value);
		}
	}

	public unsafe bool 是否需要原地转身
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否需要原地转身);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否需要原地转身) = value;
		}
	}

	public unsafe bool 右转
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_右转);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_右转) = value;
		}
	}

	public unsafe bool 状态_跑停
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停) = value;
		}
	}

	public unsafe bool 状态_跑停_RunStop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停_RunStop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停_RunStop) = value;
		}
	}

	public unsafe bool 状态_跑停_SprintStop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停_SprintStop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停_SprintStop) = value;
		}
	}

	public unsafe bool 状态_跑停_WalkStop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停_WalkStop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_跑停_WalkStop) = value;
		}
	}

	public unsafe bool 状态_地面_Sprint
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面_Sprint);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面_Sprint) = value;
		}
	}

	public unsafe bool 状态_地面_Walk
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面_Walk);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面_Walk) = value;
		}
	}

	public unsafe bool 状态_地面_Run
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面_Run);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地面_Run) = value;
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

	public unsafe bool 状态_牵手_接受邀请中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_牵手_接受邀请中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_牵手_接受邀请中) = value;
		}
	}

	public unsafe TEnumAsByte<ECharState> CharMoveState
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharMoveState));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharMoveState), value);
		}
	}

	public unsafe float ExpresionAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExpresionAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExpresionAlpha) = value;
		}
	}

	public unsafe float RandomEpresionEndTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomEpresionEndTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomEpresionEndTime) = value;
		}
	}

	public unsafe float 眨眼动画时长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_眨眼动画时长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_眨眼动画时长) = value;
		}
	}

	public unsafe float 此轮眨眼动画总时长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_此轮眨眼动画总时长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_此轮眨眼动画总时长) = value;
		}
	}

	public unsafe FRotator 角色旋转
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色旋转));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色旋转), value);
		}
	}

	public unsafe float 原地旋转偏差角
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_原地旋转偏差角);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_原地旋转偏差角) = value;
		}
	}

	public unsafe bool 移动时是否有阻挡
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动时是否有阻挡);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动时是否有阻挡) = value;
		}
	}

	public unsafe float TimeSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeSeconds) = value;
		}
	}

	public unsafe float InSequenceAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InSequenceAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InSequenceAlpha) = value;
		}
	}

	public unsafe FVector 缓存角色位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_缓存角色位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_缓存角色位置), value);
		}
	}

	public unsafe UCurveFloat? AngelToStepLength
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AngelToStepLength));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AngelToStepLength), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCurveFloat? Angle_to_Step_Frequency
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Angle_to_Step_Frequency));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Angle_to_Step_Frequency), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FRotator 综合旋转
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_综合旋转));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_综合旋转), value);
		}
	}

	public unsafe FVector 上一帧位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_上一帧位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_上一帧位置), value);
		}
	}

	public unsafe float 角色位移
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色位移);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色位移) = value;
		}
	}

	public unsafe bool 眨眼中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_眨眼中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_眨眼中) = value;
		}
	}

	public unsafe int 身高
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_身高);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_身高) = value;
		}
	}

	public unsafe bool bComponentStart
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bComponentStart);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bComponentStart) = value;
		}
	}

	public unsafe TEnumAsByte<ECharParentMoveState> CharPositionState
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharParentMoveState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharPositionState));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharPositionState), value);
		}
	}

	public unsafe TEnumAsByte<ECharViewDirectionState> CharCameraState
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECharViewDirectionState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharCameraState));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharCameraState), value);
		}
	}

	public unsafe BP_ABPLogicParams_C? Ts逻辑变量集
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_ABPLogicParams_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ts逻辑变量集));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ts逻辑变量集), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool 不进行_IK_Lerp
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_不进行_IK_Lerp);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_不进行_IK_Lerp) = value;
		}
	}

	public unsafe KuroHumanIKMode IK模式
	{
		get
		{
			return (KuroHumanIKMode)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_IK模式));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_IK模式) = (sbyte)(int)value;
		}
	}

	public unsafe bool 使用混合空间
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用混合空间);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用混合空间) = value;
		}
	}

	public unsafe FVector2D 看向角度
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_看向角度));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_看向角度), value);
		}
	}

	public unsafe FVector4 VehicleCollisionMix
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector4>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionMix));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionMix), value);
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

	public unsafe FRotator VehicleSeatRot
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleSeatRot));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleSeatRot), value);
		}
	}

	public unsafe float VehicleCollisionAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionAngle) = value;
		}
	}

	public unsafe float VehicleCollisionStrength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionStrength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionStrength) = value;
		}
	}

	public unsafe float VehicleCollisionAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleCollisionAlpha) = value;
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

	public unsafe FVector4 VehicleSuddenMoveMix
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector4>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleSuddenMoveMix));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VehicleSuddenMoveMix), value);
		}
	}

	public unsafe float CurForwardSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurForwardSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurForwardSpeed) = value;
		}
	}

	public unsafe float LastForwardSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastForwardSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastForwardSpeed) = value;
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

	public unsafe float SuddenMoveCd
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SuddenMoveCd);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SuddenMoveCd) = value;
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

	public unsafe bool 状态_叠加层_手臂叠加层左手
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_叠加层_手臂叠加层左手);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_叠加层_手臂叠加层左手) = value;
		}
	}

	public unsafe bool 状态_叠加层_手臂叠加层右手
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_叠加层_手臂叠加层右手);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_叠加层_手臂叠加层右手) = value;
		}
	}

	public unsafe bool 状态_叠加层_下半身通用融合
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_叠加层_下半身通用融合);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_叠加层_下半身通用融合) = value;
		}
	}

	public unsafe float 站立叠加倾斜量
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_站立叠加倾斜量);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_站立叠加倾斜量) = value;
		}
	}

	public unsafe bool 是否待机表演
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否待机表演);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否待机表演) = value;
		}
	}

	public unsafe float 待机表演间隔
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_待机表演间隔);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_待机表演间隔) = value;
		}
	}

	public unsafe float 当前待机表演计时
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前待机表演计时);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前待机表演计时) = value;
		}
	}

	public unsafe bool 禁用眨眼
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_禁用眨眼);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_禁用眨眼) = value;
		}
	}

	public unsafe bool 状态_乘坐载具
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_乘坐载具);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_乘坐载具) = value;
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

	public unsafe bool 眨眼曲线覆盖蒙太奇
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_眨眼曲线覆盖蒙太奇);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_眨眼曲线覆盖蒙太奇) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/NPC/RoleNPC/ABP_BaseRoleNPC.ABP_BaseRoleNPC_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_BaseRoleNPC_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_BaseRoleNPC_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void 重置坐下待机计时()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __重置坐下待机计时_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新坐下待机计时()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新坐下待机计时_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新牵手组件参数()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新牵手组件参数_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新载具信息()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新载具信息_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 初始化身高()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __初始化身高_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 组件参数动画蓝图初始化绑定()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __组件参数动画蓝图初始化绑定_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 绑定组件参数()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __绑定组件参数_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新移动信息()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新移动信息_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新角色信息()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新角色信息_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新状态参数信息()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新状态参数信息_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 切换地面移动模式时高度补差()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换地面移动模式时高度补差_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新上传()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新上传_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新时间参数()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新时间参数_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新网络参数()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新网络参数_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新动画组件参数()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新动画组件参数_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新移动组件参数()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新移动组件参数_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新随机表演()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新随机表演_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新角色状态()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新角色状态_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void 更新头部转向(FRotator NewParam)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__更新头部转向_FunctionParams* ptr = (__更新头部转向_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__更新头部转向_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NewParam, NewParam);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新头部转向_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新_IK信息()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新_IK信息_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 原地旋转检查()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __原地旋转检查_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新旋转信息()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新旋转信息_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual bool 是否需要移动()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__是否需要移动_FunctionParams* ptr = (__是否需要移动_FunctionParams*)(((long)stackalloc byte[21] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__是否需要移动_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __是否需要移动_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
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
	public unsafe virtual void MovementChanged(ACharacter? Character, EMovementMode PrevMovementMode, byte PreviousCustomMode)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		__MovementChanged_FunctionParams* ptr = (__MovementChanged_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__MovementChanged_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Character = ((Character != null) ? ((UnrealObject)Character).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->PrevMovementMode, TEnumAsByte<EMovementMode>.op_Implicit(PrevMovementMode));
		ptr->PreviousCustomMode = PreviousCustomMode;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __MovementChanged_NativeFunctionPtr, (void*)ptr);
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

	protected ABP_BaseRoleNPC_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
