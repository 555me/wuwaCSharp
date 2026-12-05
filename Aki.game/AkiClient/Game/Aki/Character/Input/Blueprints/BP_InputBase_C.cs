using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Input.Blueprints;

[UnrealObjectPath("/Game/Aki/Character/Input/Blueprints/BP_InputBase.BP_InputBase_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_InputBase_C : UActorComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __移动输入抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public float yaw;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __移动输入按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public float yaw;
	}

	[StructLayout(LayoutKind.Explicit, Size = 28)]
	protected ref struct __移动输入长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public float yaw;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 28)]
	protected ref struct __移动输入抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public float yaw;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 28)]
	protected ref struct __移动输入按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public float yaw;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __下降抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __下降按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __下降长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __下降抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __下降按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetMoveVector_FunctionParams
	{
		[FieldOffset(0)]
		public FVector2D ReturnVaule;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __通用交互按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __锁定目标长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __瞄准长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __瞄准抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __瞄准按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __切换角色3长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __切换角色3抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __切换角色3按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __切换角色2长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __切换角色2抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __切换角色2按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __切换角色1长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __切换角色1抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __切换角色1按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __幻象2长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __幻象2抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __幻象2按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __大招长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __大招抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __大招按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __幻象1长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __幻象1抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __幻象1按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __技能1长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __技能1抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __技能1按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __闪避长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __闪避抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __闪避按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __攻击长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __攻击抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __攻击按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __走跑切换长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __走跑切换抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __走跑切换按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __攀爬长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __攀爬抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __攀爬按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __跳跃长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __跳跃抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __跳跃按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __瞄准抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __瞄准按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __锁定目标抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __锁定目标按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __切换角色3抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __切换角色3按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __切换角色2抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __切换角色2按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __切换角色1抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __切换角色1按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __幻象2抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __幻象2按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __大招抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __大招按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __幻象1抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __幻象1按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __技能1抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __技能1按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __闪避抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __闪避按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __攻击抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __攻击按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __走跑切换抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __走跑切换按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __攀爬抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __攀爬按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __跳跃抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __跳跃按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetUnrealHoldConfig_FunctionParams
	{
		[FieldOffset(0)]
		public int action;

		[FieldOffset(4)]
		public SInputHoldConfig __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetUnrealCacheConfig_FunctionParams
	{
		[FieldOffset(0)]
		public int action;

		[FieldOffset(4)]
		public SInputCaches __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Input/Blueprints/BP_InputBase.BP_InputBase_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OwnerActor;

	internal static int __PropertyOffset_UnlockLongPressTime;

	internal static int __PropertyOffset_IsLockOnState;

	internal static int __PropertyOffset_激活移动输入映射按键事件;

	private SInputActive? _激活移动输入映射按键事件;

	internal static int __PropertyOffset_输入蓝图覆盖模式;

	private static nint __移动输入抬起事件_NativeFunctionPtr;

	private static nint __移动输入按下事件_NativeFunctionPtr;

	private static nint __移动输入长按_NativeFunctionPtr;

	private static nint __移动输入抬起_NativeFunctionPtr;

	private static nint __移动输入按下_NativeFunctionPtr;

	private static nint __下降抬起事件_NativeFunctionPtr;

	private static nint __下降按下事件_NativeFunctionPtr;

	private static nint __下降长按_NativeFunctionPtr;

	private static nint __下降抬起_NativeFunctionPtr;

	private static nint __下降按下_NativeFunctionPtr;

	private static nint __GetMoveVector_NativeFunctionPtr;

	private static nint __通用交互按下_NativeFunctionPtr;

	private static nint __锁定目标长按_NativeFunctionPtr;

	private static nint __瞄准长按_NativeFunctionPtr;

	private static nint __瞄准抬起_NativeFunctionPtr;

	private static nint __瞄准按下_NativeFunctionPtr;

	private static nint __切换角色3长按_NativeFunctionPtr;

	private static nint __切换角色3抬起_NativeFunctionPtr;

	private static nint __切换角色3按下_NativeFunctionPtr;

	private static nint __切换角色2长按_NativeFunctionPtr;

	private static nint __切换角色2抬起_NativeFunctionPtr;

	private static nint __切换角色2按下_NativeFunctionPtr;

	private static nint __切换角色1长按_NativeFunctionPtr;

	private static nint __切换角色1抬起_NativeFunctionPtr;

	private static nint __切换角色1按下_NativeFunctionPtr;

	private static nint __幻象2长按_NativeFunctionPtr;

	private static nint __幻象2抬起_NativeFunctionPtr;

	private static nint __幻象2按下_NativeFunctionPtr;

	private static nint __大招长按_NativeFunctionPtr;

	private static nint __大招抬起_NativeFunctionPtr;

	private static nint __大招按下_NativeFunctionPtr;

	private static nint __幻象1长按_NativeFunctionPtr;

	private static nint __幻象1抬起_NativeFunctionPtr;

	private static nint __幻象1按下_NativeFunctionPtr;

	private static nint __技能1长按_NativeFunctionPtr;

	private static nint __技能1抬起_NativeFunctionPtr;

	private static nint __技能1按下_NativeFunctionPtr;

	private static nint __闪避长按_NativeFunctionPtr;

	private static nint __闪避抬起_NativeFunctionPtr;

	private static nint __闪避按下_NativeFunctionPtr;

	private static nint __攻击长按_NativeFunctionPtr;

	private static nint __攻击抬起_NativeFunctionPtr;

	private static nint __攻击按下_NativeFunctionPtr;

	private static nint __走跑切换长按_NativeFunctionPtr;

	private static nint __走跑切换抬起_NativeFunctionPtr;

	private static nint __走跑切换按下_NativeFunctionPtr;

	private static nint __攀爬长按_NativeFunctionPtr;

	private static nint __攀爬抬起_NativeFunctionPtr;

	private static nint __攀爬按下_NativeFunctionPtr;

	private static nint __跳跃长按_NativeFunctionPtr;

	private static nint __跳跃抬起_NativeFunctionPtr;

	private static nint __跳跃按下_NativeFunctionPtr;

	private static nint __瞄准抬起事件_NativeFunctionPtr;

	private static nint __瞄准按下事件_NativeFunctionPtr;

	private static nint __锁定目标抬起事件_NativeFunctionPtr;

	private static nint __锁定目标按下事件_NativeFunctionPtr;

	private static nint __切换角色3抬起事件_NativeFunctionPtr;

	private static nint __切换角色3按下事件_NativeFunctionPtr;

	private static nint __切换角色2抬起事件_NativeFunctionPtr;

	private static nint __切换角色2按下事件_NativeFunctionPtr;

	private static nint __切换角色1抬起事件_NativeFunctionPtr;

	private static nint __切换角色1按下事件_NativeFunctionPtr;

	private static nint __幻象2抬起事件_NativeFunctionPtr;

	private static nint __幻象2按下事件_NativeFunctionPtr;

	private static nint __大招抬起事件_NativeFunctionPtr;

	private static nint __大招按下事件_NativeFunctionPtr;

	private static nint __幻象1抬起事件_NativeFunctionPtr;

	private static nint __幻象1按下事件_NativeFunctionPtr;

	private static nint __技能1抬起事件_NativeFunctionPtr;

	private static nint __技能1按下事件_NativeFunctionPtr;

	private static nint __闪避抬起事件_NativeFunctionPtr;

	private static nint __闪避按下事件_NativeFunctionPtr;

	private static nint __攻击抬起事件_NativeFunctionPtr;

	private static nint __攻击按下事件_NativeFunctionPtr;

	private static nint __走跑切换抬起事件_NativeFunctionPtr;

	private static nint __走跑切换按下事件_NativeFunctionPtr;

	private static nint __攀爬抬起事件_NativeFunctionPtr;

	private static nint __攀爬按下事件_NativeFunctionPtr;

	private static nint __跳跃抬起事件_NativeFunctionPtr;

	private static nint __跳跃按下事件_NativeFunctionPtr;

	private static nint __GetUnrealHoldConfig_NativeFunctionPtr;

	private static nint __GetUnrealCacheConfig_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	public unsafe ABaseCharacter? OwnerActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ABaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OwnerActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OwnerActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float UnlockLongPressTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UnlockLongPressTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UnlockLongPressTime) = value;
		}
	}

	public unsafe float IsLockOnState
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLockOnState);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLockOnState) = value;
		}
	}

	public SInputActive 激活移动输入映射按键事件
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _激活移动输入映射按键事件 ?? (_激活移动输入映射按键事件 = new SInputActive(((UnrealObject)this).NativePtr + __PropertyOffset_激活移动输入映射按键事件, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SInputActive.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_激活移动输入映射按键事件, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe TEnumAsByte<EInputCompSwallowMode> 输入蓝图覆盖模式
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EInputCompSwallowMode>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_输入蓝图覆盖模式));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_输入蓝图覆盖模式), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Input/Blueprints/BP_InputBase.BP_InputBase_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_InputBase_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_InputBase_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void 移动输入抬起事件(float time, float yaw)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__移动输入抬起事件_FunctionParams* ptr = (__移动输入抬起事件_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__移动输入抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		ptr->yaw = yaw;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __移动输入抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 移动输入按下事件(float time, float yaw)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__移动输入按下事件_FunctionParams* ptr = (__移动输入按下事件_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__移动输入按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		ptr->yaw = yaw;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __移动输入按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 移动输入长按(float time, float yaw)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__移动输入长按_FunctionParams* ptr = (__移动输入长按_FunctionParams*)(((long)stackalloc byte[43] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__移动输入长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		ptr->yaw = yaw;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __移动输入长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 移动输入抬起(float time, float yaw)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__移动输入抬起_FunctionParams* ptr = (__移动输入抬起_FunctionParams*)(((long)stackalloc byte[43] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__移动输入抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		ptr->yaw = yaw;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __移动输入抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 移动输入按下(float time, float yaw)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__移动输入按下_FunctionParams* ptr = (__移动输入按下_FunctionParams*)(((long)stackalloc byte[43] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__移动输入按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		ptr->yaw = yaw;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __移动输入按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual void 下降抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__下降抬起事件_FunctionParams* ptr = (__下降抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__下降抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __下降抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 下降按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__下降按下事件_FunctionParams* ptr = (__下降按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__下降按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __下降按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 下降长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__下降长按_FunctionParams* ptr = (__下降长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__下降长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __下降长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 下降抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__下降抬起_FunctionParams* ptr = (__下降抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__下降抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __下降抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 下降按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__下降按下_FunctionParams* ptr = (__下降按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__下降按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __下降按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetMoveVector(ref FVector2D ReturnVaule)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		__GetMoveVector_FunctionParams* ptr = (__GetMoveVector_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetMoveVector_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->ReturnVaule, ReturnVaule);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetMoveVector_NativeFunctionPtr, (void*)ptr);
		ReturnVaule = ptr->ReturnVaule;
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 通用交互按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__通用交互按下_FunctionParams* ptr = (__通用交互按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__通用交互按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __通用交互按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 锁定目标长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__锁定目标长按_FunctionParams* ptr = (__锁定目标长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__锁定目标长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __锁定目标长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 瞄准长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__瞄准长按_FunctionParams* ptr = (__瞄准长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__瞄准长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __瞄准长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 瞄准抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__瞄准抬起_FunctionParams* ptr = (__瞄准抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__瞄准抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __瞄准抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 瞄准按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__瞄准按下_FunctionParams* ptr = (__瞄准按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__瞄准按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __瞄准按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 切换角色3长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色3长按_FunctionParams* ptr = (__切换角色3长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色3长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色3长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 切换角色3抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色3抬起_FunctionParams* ptr = (__切换角色3抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色3抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色3抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 切换角色3按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色3按下_FunctionParams* ptr = (__切换角色3按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色3按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色3按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 切换角色2长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色2长按_FunctionParams* ptr = (__切换角色2长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色2长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色2长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 切换角色2抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色2抬起_FunctionParams* ptr = (__切换角色2抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色2抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色2抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 切换角色2按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色2按下_FunctionParams* ptr = (__切换角色2按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色2按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色2按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 切换角色1长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色1长按_FunctionParams* ptr = (__切换角色1长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色1长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色1长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 切换角色1抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色1抬起_FunctionParams* ptr = (__切换角色1抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色1抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色1抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 切换角色1按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色1按下_FunctionParams* ptr = (__切换角色1按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色1按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色1按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 幻象2长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象2长按_FunctionParams* ptr = (__幻象2长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象2长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象2长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 幻象2抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象2抬起_FunctionParams* ptr = (__幻象2抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象2抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象2抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 幻象2按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象2按下_FunctionParams* ptr = (__幻象2按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象2按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象2按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 大招长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__大招长按_FunctionParams* ptr = (__大招长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__大招长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __大招长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 大招抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__大招抬起_FunctionParams* ptr = (__大招抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__大招抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __大招抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 大招按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__大招按下_FunctionParams* ptr = (__大招按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__大招按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __大招按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 幻象1长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象1长按_FunctionParams* ptr = (__幻象1长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象1长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象1长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 幻象1抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象1抬起_FunctionParams* ptr = (__幻象1抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象1抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象1抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 幻象1按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象1按下_FunctionParams* ptr = (__幻象1按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象1按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象1按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 技能1长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__技能1长按_FunctionParams* ptr = (__技能1长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__技能1长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __技能1长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 技能1抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__技能1抬起_FunctionParams* ptr = (__技能1抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__技能1抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __技能1抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 技能1按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__技能1按下_FunctionParams* ptr = (__技能1按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__技能1按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __技能1按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 闪避长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__闪避长按_FunctionParams* ptr = (__闪避长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__闪避长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __闪避长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 闪避抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__闪避抬起_FunctionParams* ptr = (__闪避抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__闪避抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __闪避抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 闪避按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__闪避按下_FunctionParams* ptr = (__闪避按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__闪避按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __闪避按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 攻击长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__攻击长按_FunctionParams* ptr = (__攻击长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攻击长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攻击长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 攻击抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__攻击抬起_FunctionParams* ptr = (__攻击抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攻击抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攻击抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 攻击按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__攻击按下_FunctionParams* ptr = (__攻击按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攻击按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攻击按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 走跑切换长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__走跑切换长按_FunctionParams* ptr = (__走跑切换长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__走跑切换长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __走跑切换长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 走跑切换抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__走跑切换抬起_FunctionParams* ptr = (__走跑切换抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__走跑切换抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __走跑切换抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 走跑切换按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__走跑切换按下_FunctionParams* ptr = (__走跑切换按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__走跑切换按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __走跑切换按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 攀爬长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__攀爬长按_FunctionParams* ptr = (__攀爬长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攀爬长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攀爬长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 攀爬抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__攀爬抬起_FunctionParams* ptr = (__攀爬抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攀爬抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攀爬抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 攀爬按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__攀爬按下_FunctionParams* ptr = (__攀爬按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攀爬按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攀爬按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 跳跃长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__跳跃长按_FunctionParams* ptr = (__跳跃长按_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__跳跃长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __跳跃长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 跳跃抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__跳跃抬起_FunctionParams* ptr = (__跳跃抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__跳跃抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __跳跃抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCommand 跳跃按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__跳跃按下_FunctionParams* ptr = (__跳跃按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__跳跃按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __跳跃按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual void 瞄准抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__瞄准抬起事件_FunctionParams* ptr = (__瞄准抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__瞄准抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __瞄准抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 瞄准按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__瞄准按下事件_FunctionParams* ptr = (__瞄准按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__瞄准按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __瞄准按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 锁定目标抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__锁定目标抬起事件_FunctionParams* ptr = (__锁定目标抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__锁定目标抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __锁定目标抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 锁定目标按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__锁定目标按下事件_FunctionParams* ptr = (__锁定目标按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__锁定目标按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __锁定目标按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 切换角色3抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色3抬起事件_FunctionParams* ptr = (__切换角色3抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色3抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色3抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 切换角色3按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色3按下事件_FunctionParams* ptr = (__切换角色3按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色3按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色3按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 切换角色2抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色2抬起事件_FunctionParams* ptr = (__切换角色2抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色2抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色2抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 切换角色2按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色2按下事件_FunctionParams* ptr = (__切换角色2按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色2按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色2按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 切换角色1抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色1抬起事件_FunctionParams* ptr = (__切换角色1抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色1抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色1抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 切换角色1按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__切换角色1按下事件_FunctionParams* ptr = (__切换角色1按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__切换角色1按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __切换角色1按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 幻象2抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象2抬起事件_FunctionParams* ptr = (__幻象2抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象2抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象2抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 幻象2按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象2按下事件_FunctionParams* ptr = (__幻象2按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象2按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象2按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 大招抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__大招抬起事件_FunctionParams* ptr = (__大招抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__大招抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __大招抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 大招按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__大招按下事件_FunctionParams* ptr = (__大招按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__大招按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __大招按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 幻象1抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象1抬起事件_FunctionParams* ptr = (__幻象1抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象1抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象1抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 幻象1按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象1按下事件_FunctionParams* ptr = (__幻象1按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象1按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象1按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 技能1抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__技能1抬起事件_FunctionParams* ptr = (__技能1抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__技能1抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __技能1抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 技能1按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__技能1按下事件_FunctionParams* ptr = (__技能1按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__技能1按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __技能1按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 闪避抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__闪避抬起事件_FunctionParams* ptr = (__闪避抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__闪避抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __闪避抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 闪避按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__闪避按下事件_FunctionParams* ptr = (__闪避按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__闪避按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __闪避按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 攻击抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__攻击抬起事件_FunctionParams* ptr = (__攻击抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攻击抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攻击抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 攻击按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__攻击按下事件_FunctionParams* ptr = (__攻击按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攻击按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攻击按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 走跑切换抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__走跑切换抬起事件_FunctionParams* ptr = (__走跑切换抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__走跑切换抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __走跑切换抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 走跑切换按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__走跑切换按下事件_FunctionParams* ptr = (__走跑切换按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__走跑切换按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __走跑切换按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 攀爬抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__攀爬抬起事件_FunctionParams* ptr = (__攀爬抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攀爬抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攀爬抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 攀爬按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__攀爬按下事件_FunctionParams* ptr = (__攀爬按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攀爬按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攀爬按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 跳跃抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__跳跃抬起事件_FunctionParams* ptr = (__跳跃抬起事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__跳跃抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __跳跃抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 跳跃按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__跳跃按下事件_FunctionParams* ptr = (__跳跃按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__跳跃按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __跳跃按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual SInputHoldConfig GetUnrealHoldConfig(int action)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetUnrealHoldConfig_FunctionParams* ptr = (__GetUnrealHoldConfig_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetUnrealHoldConfig_NativeFunctionPtr), (void*)ptr, 1);
		ptr->action = action;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetUnrealHoldConfig_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual SInputCaches GetUnrealCacheConfig(int action)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetUnrealCacheConfig_FunctionParams* ptr = (__GetUnrealCacheConfig_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetUnrealCacheConfig_NativeFunctionPtr), (void*)ptr, 1);
		ptr->action = action;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetUnrealCacheConfig_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_InputBase_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
