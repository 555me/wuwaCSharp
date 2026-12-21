using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.EMechaMd10011.Data;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.MobilityKit.Mech.EMechaMd10011;

[UnrealObjectPath("/Game/Aki/Character/MobilityKit/Mech/EMechaMd10011/ABP_MechaMd10011.ABP_MechaMd10011_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_MechaMd10011_C : UKuroAnimInstanceRole, IUnrealUObject, IUnrealObject, IBPI_Animation_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __InterfaceJumpPressed_FunctionParams
	{
		[FieldOffset(0)]
		public float Speed;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __计算Yaw_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Velocity;

		[FieldOffset(12)]
		public float Yaw;
	}

	[StructLayout(LayoutKind.Explicit, Size = 232)]
	protected ref struct __获取飞行动作参数_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;

		[FieldOffset(4)]
		public float TargetPitchFirst;

		[FieldOffset(8)]
		public float OffsetYawFirst;

		[FieldOffset(12)]
		public float CurrentPitch;
	}

	[StructLayout(LayoutKind.Explicit, Size = 448)]
	protected ref struct __计算移动混合_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __InterfaceControlPoint_FunctionParams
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

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __InterfaceSimulateJump_FunctionParams
	{
		[FieldOffset(0)]
		public float Speed;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __InterfaceFixHookDirect_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Offset;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __BeginPlotSwitchPose_FunctionParams
	{
		[FieldOffset(0)]
		public nint FromMesh;

		[FieldOffset(8)]
		public float SwitchTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __InterfaceSetBodyPitch_FunctionParams
	{
		[FieldOffset(0)]
		public float TargetPitch;

		[FieldOffset(4)]
		public float Time;

		[FieldOffset(8)]
		public byte Curve;
	}

	public const string __ObjectPath = "/Game/Aki/Character/MobilityKit/Mech/EMechaMd10011/ABP_MechaMd10011.ABP_MechaMd10011_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MechMovementMode;

	internal static int __PropertyOffset_FloatingMode_RiseFall;

	internal static int __PropertyOffset_角色蓝图;

	internal static int __PropertyOffset_Sprint移动;

	internal static int __PropertyOffset_悬浮上升;

	internal static int __PropertyOffset_悬浮下降;

	internal static int __PropertyOffset_是否悬浮贴地;

	internal static int __PropertyOffset_正在移动;

	internal static int __PropertyOffset_有移动输入;

	internal static int __PropertyOffset_启动四向移动;

	internal static int __PropertyOffset_移动输入;

	internal static int __PropertyOffset_上升下降动画控制_目标值;

	internal static int __PropertyOffset_悬浮相对输入方向_X;

	internal static int __PropertyOffset_悬浮相对输入方向_Y;

	internal static int __PropertyOffset_MoveInput;

	internal static int __PropertyOffset_UpDownInput;

	internal static int __PropertyOffset_StopDir;

	internal static int __PropertyOffset_SprintStop;

	internal static int __PropertyOffset_锁定中;

	internal static int __PropertyOffset_FlyMode_UpDownLean;

	internal static int __PropertyOffset_FlyMode_LRLean;

	internal static int __PropertyOffset_冲刺触地;

	internal static int __PropertyOffset_冲刺下降;

	internal static int __PropertyOffset_冲刺上升;

	internal static int __PropertyOffset_冲刺右倾;

	internal static int __PropertyOffset_冲刺左倾;

	internal static int __PropertyOffset_冲刺前倾;

	internal static int __PropertyOffset_Custom_Movement_Hover;

	internal static int __PropertyOffset_Custom_Movement_Jet_Flight;

	internal static int __PropertyOffset_飞行模式_水平混合速率;

	internal static int __PropertyOffset_飞行模式_垂直混合速率;

	internal static int __PropertyOffset_悬浮模式_垂直混合速率;

	internal static int __PropertyOffset_悬浮移动混合;

	internal static int __PropertyOffset_飞行移动混合;

	internal static int __PropertyOffset_处于水中;

	internal static int __PropertyOffset_飞行冲刺状态;

	internal static int __PropertyOffset_左右输入;

	internal static int __PropertyOffset_向右翻滚;

	internal static int __PropertyOffset_向左翻滚;

	internal static int __PropertyOffset_专注模式;

	internal static int __PropertyOffset_下坠;

	internal static int __PropertyOffset_翻滚中;

	internal static int __PropertyOffset_钩索启动角度;

	internal static int __PropertyOffset_重击循环中;

	internal static int __PropertyOffset_飞行模式Pitch变化;

	internal static int __PropertyOffset_EnableSwitchPose;

	internal static int __PropertyOffset_SwitchPoseTime;

	internal static int __PropertyOffset_Is_in_Plot_Blend;

	internal static int __PropertyOffset_Return_Value_Z__Yaw_;

	internal static int __PropertyOffset_Return_Value_Y__Pitch_;

	internal static int __PropertyOffset_有上下输入;

	internal static int __PropertyOffset_重击镜头Pitch;

	internal static int __PropertyOffset_CachePrevVelocity;

	internal static int __PropertyOffset_CachePitch;

	internal static int __PropertyOffset_钻洞特技阶段一;

	internal static int __PropertyOffset_钻洞特技阶段二;

	internal static int __PropertyOffset_钻洞特技阶段三;

	internal static int __PropertyOffset_钻洞特技中;

	internal static int __PropertyOffset_状态_水中;

	internal static int __PropertyOffset_上升停步;

	internal static int __PropertyOffset_下降停步;

	internal static int __PropertyOffset_上升;

	internal static int __PropertyOffset_二段前冲;

	internal static int __PropertyOffset_悬浮移动中;

	internal static int __PropertyOffset_武器隐藏中;

	internal static int __PropertyOffset_战斗待机中;

	internal static int __PropertyOffset_近地状态;

	internal static int __PropertyOffset_E技能锁定中;

	internal static int __PropertyOffset_SpecPitchTarget;

	internal static int __PropertyOffset_SpecPitchLerpTime;

	internal static int __PropertyOffset_SpecPitchCurve;

	private SBaseCurve? _SpecPitchCurve;

	internal static int __PropertyOffset_SpecPitchCurrent;

	internal static int __PropertyOffset_SpecPitchCurrentTime;

	internal static int __PropertyOffset_切换飞行循环;

	internal static int __PropertyOffset_切换形态中;

	internal static int __PropertyOffset_能量耗尽;

	internal static int __PropertyOffset_状态_全身技能中;

	internal static int __PropertyOffset_机甲悬浮移动中;

	private static nint __InterfaceJumpPressed_NativeFunctionPtr;

	private static nint __计算Yaw_NativeFunctionPtr;

	private static nint __获取飞行动作参数_NativeFunctionPtr;

	private static nint __计算移动混合_NativeFunctionPtr;

	private static nint __获取移动组件_NativeFunctionPtr;

	private static nint __FlyMode_SetLeanData_NativeFunctionPtr;

	private static nint __初始化Tag_NativeFunctionPtr;

	private static nint __计算停步前的移动方向_NativeFunctionPtr;

	private static nint __计算上下移动相关值_NativeFunctionPtr;

	private static nint __计算移动输入相关参数_NativeFunctionPtr;

	private static nint __SyncDataTemporary_NativeFunctionPtr;

	private static nint __InterfaceControlPoint_NativeFunctionPtr;

	private static nint __InterfaceManipulateInteractDirection_NativeFunctionPtr;

	private static nint __InterfaceSimulateJump_NativeFunctionPtr;

	private static nint __ClimbDash_NativeFunctionPtr;

	private static nint __BlueprintUpdateAnimation_NativeFunctionPtr;

	private static nint __BlueprintInitializeAnimation_NativeFunctionPtr;

	private static nint __OnComponentStart_NativeFunctionPtr;

	private static nint __InterfaceFixHookDirect_NativeFunctionPtr;

	private static nint __BeginPlotSwitchPose_NativeFunctionPtr;

	private static nint __PlotBlendIn_NativeFunctionPtr;

	private static nint __NoExpose_NativeFunctionPtr;

	private static nint __InterfaceSetBodyPitch_NativeFunctionPtr;

	public unsafe TEnumAsByte<Mech_MovementMode> MechMovementMode
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<Mech_MovementMode>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MechMovementMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MechMovementMode), value);
		}
	}

	public unsafe float FloatingMode_RiseFall
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatingMode_RiseFall);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatingMode_RiseFall) = value;
		}
	}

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

	public unsafe bool Sprint移动
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sprint移动);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sprint移动) = value;
		}
	}

	public unsafe bool 悬浮上升
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮上升);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮上升) = value;
		}
	}

	public unsafe bool 悬浮下降
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮下降);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮下降) = value;
		}
	}

	public unsafe bool 是否悬浮贴地
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否悬浮贴地);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否悬浮贴地) = value;
		}
	}

	public unsafe bool 正在移动
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_正在移动);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_正在移动) = value;
		}
	}

	public unsafe bool 有移动输入
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_有移动输入);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_有移动输入) = value;
		}
	}

	public unsafe bool 启动四向移动
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启动四向移动);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启动四向移动) = value;
		}
	}

	public unsafe FVector 移动输入
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动输入));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动输入), value);
		}
	}

	public unsafe float 上升下降动画控制_目标值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_上升下降动画控制_目标值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_上升下降动画控制_目标值) = value;
		}
	}

	public unsafe float 悬浮相对输入方向_X
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮相对输入方向_X);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮相对输入方向_X) = value;
		}
	}

	public unsafe float 悬浮相对输入方向_Y
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮相对输入方向_Y);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮相对输入方向_Y) = value;
		}
	}

	public unsafe float MoveInput
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveInput);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveInput) = value;
		}
	}

	public unsafe float UpDownInput
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpDownInput);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpDownInput) = value;
		}
	}

	public unsafe float StopDir
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopDir);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopDir) = value;
		}
	}

	public unsafe bool SprintStop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintStop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintStop) = value;
		}
	}

	public unsafe bool 锁定中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定中) = value;
		}
	}

	public unsafe float FlyMode_UpDownLean
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyMode_UpDownLean);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyMode_UpDownLean) = value;
		}
	}

	public unsafe float FlyMode_LRLean
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyMode_LRLean);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyMode_LRLean) = value;
		}
	}

	public unsafe bool 冲刺触地
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺触地);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺触地) = value;
		}
	}

	public unsafe bool 冲刺下降
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺下降);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺下降) = value;
		}
	}

	public unsafe bool 冲刺上升
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺上升);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺上升) = value;
		}
	}

	public unsafe bool 冲刺右倾
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺右倾);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺右倾) = value;
		}
	}

	public unsafe bool 冲刺左倾
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺左倾);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺左倾) = value;
		}
	}

	public unsafe bool 冲刺前倾
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺前倾);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺前倾) = value;
		}
	}

	public unsafe UKuroCustomMovementHover? Custom_Movement_Hover
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroCustomMovementHover>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Custom_Movement_Hover));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Custom_Movement_Hover), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UKuroCustomMovementJetFlight? Custom_Movement_Jet_Flight
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroCustomMovementJetFlight>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Custom_Movement_Jet_Flight));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Custom_Movement_Jet_Flight), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float 飞行模式_水平混合速率
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_飞行模式_水平混合速率);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_飞行模式_水平混合速率) = value;
		}
	}

	public unsafe float 飞行模式_垂直混合速率
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_飞行模式_垂直混合速率);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_飞行模式_垂直混合速率) = value;
		}
	}

	public unsafe float 悬浮模式_垂直混合速率
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮模式_垂直混合速率);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮模式_垂直混合速率) = value;
		}
	}

	public unsafe FVector 悬浮移动混合
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮移动混合));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮移动混合), value);
		}
	}

	public unsafe FVector 飞行移动混合
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_飞行移动混合));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_飞行移动混合), value);
		}
	}

	public unsafe bool 处于水中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_处于水中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_处于水中) = value;
		}
	}

	public unsafe bool 飞行冲刺状态
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_飞行冲刺状态);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_飞行冲刺状态) = value;
		}
	}

	public unsafe float 左右输入
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_左右输入);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_左右输入) = value;
		}
	}

	public unsafe bool 向右翻滚
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_向右翻滚);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_向右翻滚) = value;
		}
	}

	public unsafe bool 向左翻滚
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_向左翻滚);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_向左翻滚) = value;
		}
	}

	public unsafe bool 专注模式
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_专注模式);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_专注模式) = value;
		}
	}

	public unsafe bool 下坠
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_下坠);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_下坠) = value;
		}
	}

	public unsafe bool 翻滚中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_翻滚中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_翻滚中) = value;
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

	public unsafe bool 重击循环中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_重击循环中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_重击循环中) = value;
		}
	}

	public unsafe float 飞行模式Pitch变化
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_飞行模式Pitch变化);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_飞行模式Pitch变化) = value;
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

	public unsafe bool Is_in_Plot_Blend
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Is_in_Plot_Blend);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Is_in_Plot_Blend) = value;
		}
	}

	public unsafe float Return_Value_Z__Yaw_
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Return_Value_Z__Yaw_);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Return_Value_Z__Yaw_) = value;
		}
	}

	public unsafe float Return_Value_Y__Pitch_
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Return_Value_Y__Pitch_);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Return_Value_Y__Pitch_) = value;
		}
	}

	public unsafe bool 有上下输入
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_有上下输入);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_有上下输入) = value;
		}
	}

	public unsafe float 重击镜头Pitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_重击镜头Pitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_重击镜头Pitch) = value;
		}
	}

	public unsafe FVector CachePrevVelocity
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachePrevVelocity));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachePrevVelocity), value);
		}
	}

	public unsafe float CachePitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachePitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachePitch) = value;
		}
	}

	public unsafe bool 钻洞特技阶段一
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_钻洞特技阶段一);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_钻洞特技阶段一) = value;
		}
	}

	public unsafe bool 钻洞特技阶段二
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_钻洞特技阶段二);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_钻洞特技阶段二) = value;
		}
	}

	public unsafe bool 钻洞特技阶段三
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_钻洞特技阶段三);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_钻洞特技阶段三) = value;
		}
	}

	public unsafe bool 钻洞特技中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_钻洞特技中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_钻洞特技中) = value;
		}
	}

	public unsafe bool 状态_水中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_水中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_水中) = value;
		}
	}

	public unsafe bool 上升停步
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_上升停步);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_上升停步) = value;
		}
	}

	public unsafe bool 下降停步
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_下降停步);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_下降停步) = value;
		}
	}

	public unsafe bool 上升
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_上升);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_上升) = value;
		}
	}

	public unsafe bool 二段前冲
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_二段前冲);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_二段前冲) = value;
		}
	}

	public unsafe bool 悬浮移动中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮移动中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮移动中) = value;
		}
	}

	public unsafe bool 武器隐藏中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_武器隐藏中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_武器隐藏中) = value;
		}
	}

	public unsafe bool 战斗待机中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_战斗待机中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_战斗待机中) = value;
		}
	}

	public unsafe bool 近地状态
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_近地状态);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_近地状态) = value;
		}
	}

	public unsafe bool E技能锁定中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_E技能锁定中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_E技能锁定中) = value;
		}
	}

	public unsafe float SpecPitchTarget
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecPitchTarget);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecPitchTarget) = value;
		}
	}

	public unsafe float SpecPitchLerpTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecPitchLerpTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecPitchLerpTime) = value;
		}
	}

	public SBaseCurve SpecPitchCurve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SpecPitchCurve ?? (_SpecPitchCurve = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_SpecPitchCurve, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SpecPitchCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float SpecPitchCurrent
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecPitchCurrent);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecPitchCurrent) = value;
		}
	}

	public unsafe float SpecPitchCurrentTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecPitchCurrentTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecPitchCurrentTime) = value;
		}
	}

	public unsafe bool 切换飞行循环
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_切换飞行循环);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_切换飞行循环) = value;
		}
	}

	public unsafe bool 切换形态中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_切换形态中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_切换形态中) = value;
		}
	}

	public unsafe bool 能量耗尽
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_能量耗尽);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_能量耗尽) = value;
		}
	}

	public unsafe bool 状态_全身技能中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_全身技能中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_全身技能中) = value;
		}
	}

	public unsafe bool 机甲悬浮移动中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_机甲悬浮移动中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_机甲悬浮移动中) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/MobilityKit/Mech/EMechaMd10011/ABP_MechaMd10011.ABP_MechaMd10011_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_MechaMd10011_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_MechaMd10011_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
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
		__InterfaceJumpPressed_FunctionParams* ptr = (__InterfaceJumpPressed_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceJumpPressed_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Speed = Speed;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceJumpPressed_NativeFunctionPtr, (void*)ptr);
		Speed = ptr->Speed;
	}

	[SkipLocalsInit]
	public unsafe virtual void 计算Yaw(FVector Velocity, ref float Yaw)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__计算Yaw_FunctionParams* ptr = (__计算Yaw_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__计算Yaw_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Velocity, Velocity);
		ptr->Yaw = Yaw;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __计算Yaw_NativeFunctionPtr, (void*)ptr);
		Yaw = ptr->Yaw;
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取飞行动作参数(float DeltaSeconds, ref float TargetPitchFirst, ref float OffsetYawFirst, ref float CurrentPitch)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__获取飞行动作参数_FunctionParams* ptr = (__获取飞行动作参数_FunctionParams*)(((long)stackalloc byte[247] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取飞行动作参数_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		ptr->TargetPitchFirst = TargetPitchFirst;
		ptr->OffsetYawFirst = OffsetYawFirst;
		ptr->CurrentPitch = CurrentPitch;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取飞行动作参数_NativeFunctionPtr, (void*)ptr);
		TargetPitchFirst = ptr->TargetPitchFirst;
		OffsetYawFirst = ptr->OffsetYawFirst;
		CurrentPitch = ptr->CurrentPitch;
	}

	[SkipLocalsInit]
	public unsafe virtual void 计算移动混合(float DeltaSeconds)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__计算移动混合_FunctionParams* ptr = (__计算移动混合_FunctionParams*)(((long)stackalloc byte[463] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__计算移动混合_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __计算移动混合_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取移动组件()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取移动组件_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void FlyMode_SetLeanData()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __FlyMode_SetLeanData_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 初始化Tag()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __初始化Tag_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 计算停步前的移动方向()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __计算停步前的移动方向_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 计算上下移动相关值()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __计算上下移动相关值_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 计算移动输入相关参数()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __计算移动输入相关参数_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SyncDataTemporary()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SyncDataTemporary_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void InterfaceManipulateInteractDirection(float 角度)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceManipulateInteractDirection_FunctionParams* ptr = (__InterfaceManipulateInteractDirection_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceManipulateInteractDirection_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角度 = 角度;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceManipulateInteractDirection_NativeFunctionPtr, (void*)ptr);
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
	public unsafe virtual void ClimbDash()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClimbDash_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void BeginPlotSwitchPose(USkeletalMeshComponent? FromMesh, float SwitchTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BeginPlotSwitchPose_FunctionParams* ptr = (__BeginPlotSwitchPose_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BeginPlotSwitchPose_NativeFunctionPtr), (void*)ptr, 1);
		ptr->FromMesh = ((FromMesh != null) ? ((UnrealObject)FromMesh).NativePtr : IntPtr.Zero);
		ptr->SwitchTime = SwitchTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BeginPlotSwitchPose_NativeFunctionPtr, (void*)ptr);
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
	public unsafe virtual void InterfaceSetBodyPitch(float TargetPitch, float Time, SBaseCurve? Curve)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceSetBodyPitch_FunctionParams* ptr = (__InterfaceSetBodyPitch_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceSetBodyPitch_NativeFunctionPtr), (void*)ptr, 1);
		ptr->TargetPitch = TargetPitch;
		ptr->Time = Time;
		if ((UnrealScriptStructProxy)(object)Curve != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), (nint)(&ptr->Curve), ((UnrealObject)Curve).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceSetBodyPitch_NativeFunctionPtr, (void*)ptr);
	}

	protected ABP_MechaMd10011_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
