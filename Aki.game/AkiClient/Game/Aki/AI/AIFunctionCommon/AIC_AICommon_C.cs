using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Monster.Common;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.AI.AIFunctionCommon;

[UnrealObjectPath("/Game/Aki/AI/AIFunctionCommon/AIC_AICommon.AIC_AICommon_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class AIC_AICommon_C : __TsAiController_InheritProxy, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected ref struct __通用关卡变量切换监听_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EAiLevelVarSource> 关卡变量监听类型;

		[FieldOffset(8)]
		public FString 关卡变量名称;

		[FieldOffset(24)]
		public int 关卡副本行为树id;

		[FieldOffset(32)]
		public byte 事件;
	}

	[StructLayout(LayoutKind.Explicit, Size = 424)]
	protected ref struct __角色怪射线检测_FunctionParams
	{
		[FieldOffset(0)]
		public bool 可以钩锁;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __区域监听事件函数_FunctionParams
	{
		[FieldOffset(0)]
		public FString 区域名称;

		[FieldOffset(16)]
		public byte 事件;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected new ref struct __状态切换时_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ECharacterState> oldState;

		[FieldOffset(1)]
		public TEnumAsByte<ECharacterState> newState;

		[FieldOffset(2)]
		public bool isAutonomousProxy;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __状态切换函数_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public TEnumAsByte<ECharacterState> 老状态;

		[FieldOffset(9)]
		public TEnumAsByte<ECharacterState> 新状态;

		[FieldOffset(10)]
		public bool 主控;

		[FieldOffset(16)]
		public nint 角色返回;

		[FieldOffset(24)]
		public TEnumAsByte<ECharacterState> 老状态返回;

		[FieldOffset(25)]
		public TEnumAsByte<ECharacterState> 新状态返回;

		[FieldOffset(26)]
		public bool 主控返回;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __通用战斗AI_FunctionParams
	{
		[FieldOffset(0)]
		public bool bContent;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __仇恨监听_FunctionParams
	{
		[FieldOffset(0)]
		public byte AddActor;

		[FieldOffset(16)]
		public byte RemoveActor;

		[FieldOffset(32)]
		public byte RemoveActorIds;

		[FieldOffset(48)]
		public int Num;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __感知监听_FunctionParams
	{
		[FieldOffset(0)]
		public byte AddActor;

		[FieldOffset(16)]
		public byte RemoveActor;

		[FieldOffset(32)]
		public byte RemoveActorIds;

		[FieldOffset(48)]
		public int Num;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __仇恨外受击_FunctionParams
	{
		[FieldOffset(0)]
		public byte AddActor;

		[FieldOffset(16)]
		public byte RemoveActor;

		[FieldOffset(32)]
		public byte RemoveActorIds;

		[FieldOffset(48)]
		public int Num;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __AicTriggerEvent_FunctionParams
	{
		[FieldOffset(0)]
		public FName Name;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __默认感知保底事件_FunctionParams
	{
		[FieldOffset(0)]
		public bool bContent;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __入战监听_FunctionParams
	{
		[FieldOffset(0)]
		public bool bContent;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __保底传送回调_FunctionParams
	{
		[FieldOffset(0)]
		public bool bContent;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __通用行为树条件_FunctionParams
	{
		[FieldOffset(0)]
		public bool bContent;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public new const string __ObjectPath = "/Game/Aki/AI/AIFunctionCommon/AIC_AICommon.AIC_AICommon_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_怪物自身对象;

	internal static int __PropertyOffset_出生位置;

	internal static int __PropertyOffset_行为树运行前置条件;

	private SAiConditions? _行为树运行前置条件;

	internal static int __PropertyOffset_默认感知保底;

	private SAiConditions? _默认感知保底;

	internal static int __PropertyOffset_战斗行为树前置;

	private SAiConditions? _战斗行为树前置;

	internal static int __PropertyOffset_仇恨添加对象数组;

	private TArray<AActor>? _仇恨添加对象数组;

	internal static int __PropertyOffset_仇恨删除对象数组;

	private TArray<AActor>? _仇恨删除对象数组;

	internal static int __PropertyOffset_当前仇恨列表数量;

	internal static int __PropertyOffset_感知添加对象数组;

	private TArray<AActor>? _感知添加对象数组;

	internal static int __PropertyOffset_感知删除对象数组;

	private TArray<AActor>? _感知删除对象数组;

	internal static int __PropertyOffset_当前感知列表数量;

	internal static int __PropertyOffset_仇恨外感知添加;

	private TArray<AActor>? _仇恨外感知添加;

	internal static int __PropertyOffset_仇恨外感知删除;

	private TArray<AActor>? _仇恨外感知删除;

	internal static int __PropertyOffset_仇恨外对象数组;

	internal static int __PropertyOffset_怪物类型;

	internal static int __PropertyOffset_入战监听1;

	private SAiConditions? _入战监听1;

	internal static int __PropertyOffset_区域监听对象数组;

	private TArray<AActor>? _区域监听对象数组;

	internal static int __PropertyOffset_当前仇恨对象;

	internal static int __PropertyOffset_区域监听;

	internal static int __PropertyOffset_碰撞通道名;

	private static nint __避开卡死的可集成函数_NativeFunctionPtr;

	private static nint __通用关卡变量切换监听_NativeFunctionPtr;

	private static nint __角色怪射线检测_NativeFunctionPtr;

	private static nint __区域监听事件函数_NativeFunctionPtr;

	private static nint __设置区域监听对象_NativeFunctionPtr;

	private static nint __获取控制权时_NativeFunctionPtr;

	private static nint __状态切换时_NativeFunctionPtr;

	private static nint __感知到仇恨目标_NativeFunctionPtr;

	private static nint __状态切换函数_NativeFunctionPtr;

	private static nint __通用战斗AI_NativeFunctionPtr;

	private static nint __仇恨监听_NativeFunctionPtr;

	private static nint __感知监听_NativeFunctionPtr;

	private static nint __仇恨外受击_NativeFunctionPtr;

	private static nint __AicTriggerEvent_NativeFunctionPtr;

	private static nint __默认感知保底事件_NativeFunctionPtr;

	private static nint __入战监听_NativeFunctionPtr;

	private static nint __区域监听事件_NativeFunctionPtr;

	private static nint __保底传送回调_NativeFunctionPtr;

	private static nint __通用行为树条件_NativeFunctionPtr;

	private static nint __OnStart_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	public unsafe TsBaseCharacter? 怪物自身对象
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsBaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_怪物自身对象));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_怪物自身对象), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVectorDouble 出生位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生位置), value);
		}
	}

	public SAiConditions 行为树运行前置条件
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _行为树运行前置条件 ?? (_行为树运行前置条件 = new SAiConditions(((UnrealObject)this).NativePtr + __PropertyOffset_行为树运行前置条件, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SAiConditions.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_行为树运行前置条件, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SAiConditions 默认感知保底
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _默认感知保底 ?? (_默认感知保底 = new SAiConditions(((UnrealObject)this).NativePtr + __PropertyOffset_默认感知保底, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SAiConditions.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_默认感知保底, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SAiConditions 战斗行为树前置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _战斗行为树前置 ?? (_战斗行为树前置 = new SAiConditions(((UnrealObject)this).NativePtr + __PropertyOffset_战斗行为树前置, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SAiConditions.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_战斗行为树前置, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<AActor> 仇恨添加对象数组
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _仇恨添加对象数组 ?? (_仇恨添加对象数组 = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_仇恨添加对象数组, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(仇恨添加对象数组, value);
		}
	}

	public TArray<AActor> 仇恨删除对象数组
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _仇恨删除对象数组 ?? (_仇恨删除对象数组 = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_仇恨删除对象数组, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(仇恨删除对象数组, value);
		}
	}

	public unsafe int 当前仇恨列表数量
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前仇恨列表数量);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前仇恨列表数量) = value;
		}
	}

	public TArray<AActor> 感知添加对象数组
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _感知添加对象数组 ?? (_感知添加对象数组 = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_感知添加对象数组, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(感知添加对象数组, value);
		}
	}

	public TArray<AActor> 感知删除对象数组
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _感知删除对象数组 ?? (_感知删除对象数组 = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_感知删除对象数组, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(感知删除对象数组, value);
		}
	}

	public unsafe int 当前感知列表数量
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前感知列表数量);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前感知列表数量) = value;
		}
	}

	public TArray<AActor> 仇恨外感知添加
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _仇恨外感知添加 ?? (_仇恨外感知添加 = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_仇恨外感知添加, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(仇恨外感知添加, value);
		}
	}

	public TArray<AActor> 仇恨外感知删除
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _仇恨外感知删除 ?? (_仇恨外感知删除 = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_仇恨外感知删除, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(仇恨外感知删除, value);
		}
	}

	public unsafe int 仇恨外对象数组
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_仇恨外对象数组);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_仇恨外对象数组) = value;
		}
	}

	public unsafe int 怪物类型
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_怪物类型);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_怪物类型) = value;
		}
	}

	public SAiConditions 入战监听1
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _入战监听1 ?? (_入战监听1 = new SAiConditions(((UnrealObject)this).NativePtr + __PropertyOffset_入战监听1, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SAiConditions.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_入战监听1, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<AActor> 区域监听对象数组
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _区域监听对象数组 ?? (_区域监听对象数组 = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_区域监听对象数组, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(区域监听对象数组, value);
		}
	}

	public unsafe AActor? 当前仇恨对象
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_当前仇恨对象));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_当前仇恨对象), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UKuroRegionDetectComponent? 区域监听
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroRegionDetectComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_区域监听));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_区域监听), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FName 碰撞通道名
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_碰撞通道名));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_碰撞通道名), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/AI/AIFunctionCommon/AIC_AICommon.AIC_AICommon_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public AIC_AICommon_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public AIC_AICommon_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void 避开卡死的可集成函数()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __避开卡死的可集成函数_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 通用关卡变量切换监听(EAiLevelVarSource 关卡变量监听类型, string 关卡变量名称, int 关卡副本行为树id, in FOnBooleanEventTrigger? 事件)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		__通用关卡变量切换监听_FunctionParams* ptr = (__通用关卡变量切换监听_FunctionParams*)(((long)stackalloc byte[127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__通用关卡变量切换监听_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->关卡变量监听类型, TEnumAsByte<EAiLevelVarSource>.op_Implicit(关卡变量监听类型));
		FString.CopyFrom((void*)(&ptr->关卡变量名称), 关卡变量名称);
		ptr->关卡副本行为树id = 关卡副本行为树id;
		byte* num = &ptr->事件;
		FOnBooleanEventTrigger? obj = 事件;
		FScriptDelegate.NativeCopy((nint)num, (obj != null) ? ((UnrealObject)obj).NativePtr : 0);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __通用关卡变量切换监听_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__通用关卡变量切换监听_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 角色怪射线检测(ref bool 可以钩锁)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__角色怪射线检测_FunctionParams* ptr = (__角色怪射线检测_FunctionParams*)(((long)stackalloc byte[439] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__角色怪射线检测_NativeFunctionPtr), (void*)ptr, 1);
		ptr->可以钩锁 = 可以钩锁;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __角色怪射线检测_NativeFunctionPtr, (void*)ptr);
		可以钩锁 = ptr->可以钩锁;
	}

	[SkipLocalsInit]
	public unsafe virtual void 区域监听事件函数(string 区域名称, in FRegionEventTrigger? 事件)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		__区域监听事件函数_FunctionParams* ptr = (__区域监听事件函数_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__区域监听事件函数_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->区域名称), 区域名称);
		byte* num = &ptr->事件;
		FRegionEventTrigger? obj = 事件;
		FScriptDelegate.NativeCopy((nint)num, (obj != null) ? ((UnrealObject)obj).NativePtr : 0);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __区域监听事件函数_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__区域监听事件函数_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置区域监听对象()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置区域监听对象_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void 获取控制权时()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取控制权时_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void 状态切换时(ECharacterState oldState, ECharacterState newState, bool isAutonomousProxy)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		__状态切换时_FunctionParams* ptr = (__状态切换时_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__状态切换时_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->oldState, TEnumAsByte<ECharacterState>.op_Implicit(oldState));
		Unsafe.Write(&ptr->newState, TEnumAsByte<ECharacterState>.op_Implicit(newState));
		ptr->isAutonomousProxy = isAutonomousProxy;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __状态切换时_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 感知到仇恨目标()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __感知到仇恨目标_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 状态切换函数(UObject? 角色, ECharacterState 老状态, ECharacterState 新状态, bool 主控, ref UObject? 角色返回, ref ECharacterState 老状态返回, ref ECharacterState 新状态返回, ref bool 主控返回)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		__状态切换函数_FunctionParams* ptr = (__状态切换函数_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__状态切换函数_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->老状态, TEnumAsByte<ECharacterState>.op_Implicit(老状态));
		Unsafe.Write(&ptr->新状态, TEnumAsByte<ECharacterState>.op_Implicit(新状态));
		ptr->主控 = 主控;
		UObject? obj = 角色返回;
		ptr->角色返回 = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->老状态返回, TEnumAsByte<ECharacterState>.op_Implicit(老状态返回));
		Unsafe.Write(&ptr->新状态返回, TEnumAsByte<ECharacterState>.op_Implicit(新状态返回));
		ptr->主控返回 = 主控返回;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __状态切换函数_NativeFunctionPtr, (void*)ptr);
		角色返回 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(ptr->角色返回);
		老状态返回 = TEnumAsByte<ECharacterState>.op_Implicit(ptr->老状态返回);
		新状态返回 = TEnumAsByte<ECharacterState>.op_Implicit(ptr->新状态返回);
		主控返回 = ptr->主控返回;
	}

	[SkipLocalsInit]
	public unsafe virtual void 通用战斗AI(bool bContent)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__通用战斗AI_FunctionParams* ptr = (__通用战斗AI_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__通用战斗AI_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bContent = bContent;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __通用战斗AI_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 仇恨监听(in TArray<AActor>? AddActor, in TArray<AActor>? RemoveActor, in TArray<int>? RemoveActorIds, int Num)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		__仇恨监听_FunctionParams* ptr = (__仇恨监听_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__仇恨监听_NativeFunctionPtr), (void*)ptr, 1);
		TArray<AActor>? obj = AddActor;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<AActor>(obj, (nint)(&ptr->AddActor));
		}
		TArray<AActor>? obj2 = RemoveActor;
		if (obj2 != null)
		{
			TArrayExtensions.MoveTo<AActor>(obj2, (nint)(&ptr->RemoveActor));
		}
		TArray<int>? obj3 = RemoveActorIds;
		if (obj3 != null)
		{
			TArrayExtensions.MoveTo<int>(obj3, (nint)(&ptr->RemoveActorIds));
		}
		ptr->Num = Num;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __仇恨监听_NativeFunctionPtr, (void*)ptr);
		TArray<AActor>? obj4 = AddActor;
		if (obj4 != null)
		{
			((UnrealProxyObject)obj4).MoveAssign((nint)(&ptr->AddActor));
		}
		TArray<AActor>? obj5 = RemoveActor;
		if (obj5 != null)
		{
			((UnrealProxyObject)obj5).MoveAssign((nint)(&ptr->RemoveActor));
		}
		TArray<int>? obj6 = RemoveActorIds;
		if (obj6 != null)
		{
			((UnrealProxyObject)obj6).MoveAssign((nint)(&ptr->RemoveActorIds));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__仇恨监听_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 感知监听(in TArray<AActor>? AddActor, in TArray<AActor>? RemoveActor, in TArray<int>? RemoveActorIds, int Num)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		__感知监听_FunctionParams* ptr = (__感知监听_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__感知监听_NativeFunctionPtr), (void*)ptr, 1);
		TArray<AActor>? obj = AddActor;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<AActor>(obj, (nint)(&ptr->AddActor));
		}
		TArray<AActor>? obj2 = RemoveActor;
		if (obj2 != null)
		{
			TArrayExtensions.MoveTo<AActor>(obj2, (nint)(&ptr->RemoveActor));
		}
		TArray<int>? obj3 = RemoveActorIds;
		if (obj3 != null)
		{
			TArrayExtensions.MoveTo<int>(obj3, (nint)(&ptr->RemoveActorIds));
		}
		ptr->Num = Num;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __感知监听_NativeFunctionPtr, (void*)ptr);
		TArray<AActor>? obj4 = AddActor;
		if (obj4 != null)
		{
			((UnrealProxyObject)obj4).MoveAssign((nint)(&ptr->AddActor));
		}
		TArray<AActor>? obj5 = RemoveActor;
		if (obj5 != null)
		{
			((UnrealProxyObject)obj5).MoveAssign((nint)(&ptr->RemoveActor));
		}
		TArray<int>? obj6 = RemoveActorIds;
		if (obj6 != null)
		{
			((UnrealProxyObject)obj6).MoveAssign((nint)(&ptr->RemoveActorIds));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__感知监听_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 仇恨外受击(in TArray<AActor>? AddActor, in TArray<AActor>? RemoveActor, in TArray<int>? RemoveActorIds, int Num)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		__仇恨外受击_FunctionParams* ptr = (__仇恨外受击_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__仇恨外受击_NativeFunctionPtr), (void*)ptr, 1);
		TArray<AActor>? obj = AddActor;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<AActor>(obj, (nint)(&ptr->AddActor));
		}
		TArray<AActor>? obj2 = RemoveActor;
		if (obj2 != null)
		{
			TArrayExtensions.MoveTo<AActor>(obj2, (nint)(&ptr->RemoveActor));
		}
		TArray<int>? obj3 = RemoveActorIds;
		if (obj3 != null)
		{
			TArrayExtensions.MoveTo<int>(obj3, (nint)(&ptr->RemoveActorIds));
		}
		ptr->Num = Num;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __仇恨外受击_NativeFunctionPtr, (void*)ptr);
		TArray<AActor>? obj4 = AddActor;
		if (obj4 != null)
		{
			((UnrealProxyObject)obj4).MoveAssign((nint)(&ptr->AddActor));
		}
		TArray<AActor>? obj5 = RemoveActor;
		if (obj5 != null)
		{
			((UnrealProxyObject)obj5).MoveAssign((nint)(&ptr->RemoveActor));
		}
		TArray<int>? obj6 = RemoveActorIds;
		if (obj6 != null)
		{
			((UnrealProxyObject)obj6).MoveAssign((nint)(&ptr->RemoveActorIds));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__仇恨外受击_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void AicTriggerEvent(FName Name)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__AicTriggerEvent_FunctionParams* ptr = (__AicTriggerEvent_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AicTriggerEvent_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Name, Name);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AicTriggerEvent_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 默认感知保底事件(bool bContent)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__默认感知保底事件_FunctionParams* ptr = (__默认感知保底事件_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__默认感知保底事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bContent = bContent;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __默认感知保底事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 入战监听(bool bContent)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__入战监听_FunctionParams* ptr = (__入战监听_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__入战监听_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bContent = bContent;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __入战监听_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 区域监听事件()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __区域监听事件_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 保底传送回调(bool bContent)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__保底传送回调_FunctionParams* ptr = (__保底传送回调_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__保底传送回调_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bContent = bContent;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __保底传送回调_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 通用行为树条件(bool bContent)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__通用行为树条件_FunctionParams* ptr = (__通用行为树条件_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__通用行为树条件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bContent = bContent;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __通用行为树条件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void OnStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	protected AIC_AICommon_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
