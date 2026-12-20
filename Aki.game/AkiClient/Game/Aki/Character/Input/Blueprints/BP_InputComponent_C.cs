using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Input.Blueprints;

[UnrealObjectPath("/Game/Aki/Character/Input/Blueprints/BP_InputComponent.BP_InputComponent_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_InputComponent_C : BP_InputBase_C, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected new ref struct __下降抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected new ref struct __下降按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected new ref struct __下降抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected new ref struct __下降按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __特殊探索技能_FunctionParams
	{
		[FieldOffset(0)]
		public bool Result;

		[FieldOffset(4)]
		public byte 指令;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected new ref struct __瞄准按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 44)]
	protected new ref struct __幻象2长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 44)]
	protected new ref struct __瞄准按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 44)]
	protected new ref struct __幻象2抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 44)]
	protected new ref struct __技能1按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected new ref struct __锁定目标按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected new ref struct __通用交互按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected new ref struct __攻击长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 120)]
	protected new ref struct __攻击按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected new ref struct __锁定目标抬起事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected new ref struct __GetUnrealHoldConfig_FunctionParams
	{
		[FieldOffset(0)]
		public int action;

		[FieldOffset(4)]
		public SInputHoldConfig __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 52)]
	protected new ref struct __GetUnrealCacheConfig_FunctionParams
	{
		[FieldOffset(0)]
		public int action;

		[FieldOffset(4)]
		public SInputCaches __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected new ref struct __幻象2按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 44)]
	protected new ref struct __幻象1长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 264)]
	protected new ref struct __幻象1抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 264)]
	protected new ref struct __幻象1按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 152)]
	protected new ref struct __闪避抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 824)]
	protected new ref struct __闪避按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 52)]
	protected new ref struct __攀爬抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected new ref struct __跳跃按下事件_FunctionParams
	{
		[FieldOffset(0)]
		public float time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected new ref struct __锁定目标长按_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected new ref struct __走跑切换按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 52)]
	protected new ref struct __攀爬按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 44)]
	protected new ref struct __跳跃抬起_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 168)]
	protected new ref struct __跳跃按下_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte __Result;
	}

	public new const string __ObjectPath = "/Game/Aki/Character/Input/Blueprints/BP_InputComponent.BP_InputComponent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_输入缓存;

	private TMap<TEnumAsByte<EInputAction>, SInputCaches>? _输入缓存;

	internal static int __PropertyOffset_长按配置;

	private TMap<TEnumAsByte<EInputAction>, SInputHoldConfig>? _长按配置;

	internal static int __PropertyOffset_通用_攻击按下;

	internal static int __PropertyOffset_锁定退出;

	internal static int __PropertyOffset_通用_技能1按下;

	internal static int __PropertyOffset_锁定切换;

	internal static int __PropertyOffset_通用_瞄准按下;

	internal static int __PropertyOffset_是否进入闪避通用;

	internal static int __PropertyOffset_通用_攻击长按;

	private static nint __下降抬起事件_NativeFunctionPtr;

	private static nint __下降按下事件_NativeFunctionPtr;

	private static nint __下降抬起_NativeFunctionPtr;

	private static nint __下降按下_NativeFunctionPtr;

	private static nint __特殊探索技能_NativeFunctionPtr;

	private static nint __瞄准按下事件_NativeFunctionPtr;

	private static nint __幻象2长按_NativeFunctionPtr;

	private static nint __瞄准按下_NativeFunctionPtr;

	private static nint __幻象2抬起_NativeFunctionPtr;

	private static nint __技能1按下_NativeFunctionPtr;

	private static nint __锁定目标按下事件_NativeFunctionPtr;

	private static nint __通用交互按下_NativeFunctionPtr;

	private static nint __攻击长按_NativeFunctionPtr;

	private static nint __攻击按下_NativeFunctionPtr;

	private static nint __锁定目标抬起事件_NativeFunctionPtr;

	private static nint __GetUnrealHoldConfig_NativeFunctionPtr;

	private static nint __GetUnrealCacheConfig_NativeFunctionPtr;

	private static nint __幻象2按下_NativeFunctionPtr;

	private static nint __幻象1长按_NativeFunctionPtr;

	private static nint __幻象1抬起_NativeFunctionPtr;

	private static nint __幻象1按下_NativeFunctionPtr;

	private static nint __闪避抬起_NativeFunctionPtr;

	private static nint __闪避按下_NativeFunctionPtr;

	private static nint __攀爬抬起_NativeFunctionPtr;

	private static nint __跳跃按下事件_NativeFunctionPtr;

	private static nint __锁定目标长按_NativeFunctionPtr;

	private static nint __走跑切换按下_NativeFunctionPtr;

	private static nint __攀爬按下_NativeFunctionPtr;

	private static nint __跳跃抬起_NativeFunctionPtr;

	private static nint __跳跃按下_NativeFunctionPtr;

	public TMap<TEnumAsByte<EInputAction>, SInputCaches> 输入缓存
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _输入缓存 ?? (_输入缓存 = new TMap<TEnumAsByte<EInputAction>, SInputCaches>(((UnrealObject)this).NativePtr + __PropertyOffset_输入缓存, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EInputAction>, SInputCaches>(输入缓存, value);
		}
	}

	public TMap<TEnumAsByte<EInputAction>, SInputHoldConfig> 长按配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _长按配置 ?? (_长按配置 = new TMap<TEnumAsByte<EInputAction>, SInputHoldConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_长按配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EInputAction>, SInputHoldConfig>(长按配置, value);
		}
	}

	public unsafe bool 通用_攻击按下
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_通用_攻击按下);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_通用_攻击按下) = value;
		}
	}

	public unsafe bool 锁定退出
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定退出);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定退出) = value;
		}
	}

	public unsafe bool 通用_技能1按下
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_通用_技能1按下);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_通用_技能1按下) = value;
		}
	}

	public unsafe bool 锁定切换
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定切换);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定切换) = value;
		}
	}

	public unsafe bool 通用_瞄准按下
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_通用_瞄准按下);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_通用_瞄准按下) = value;
		}
	}

	public unsafe bool 是否进入闪避通用
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否进入闪避通用);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否进入闪避通用) = value;
		}
	}

	public unsafe bool 通用_攻击长按
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_通用_攻击长按);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_通用_攻击长按) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Input/Blueprints/BP_InputComponent.BP_InputComponent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_InputComponent_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_InputComponent_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe override void 下降抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__下降抬起事件_FunctionParams* ptr = (__下降抬起事件_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__下降抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __下降抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void 下降按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__下降按下事件_FunctionParams* ptr = (__下降按下事件_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__下降按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __下降按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 下降抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__下降抬起_FunctionParams* ptr = (__下降抬起_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__下降抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __下降抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 下降按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__下降按下_FunctionParams* ptr = (__下降按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__下降按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __下降按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe virtual void 特殊探索技能(ref bool Result, ref SInputCommand? 指令)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		__特殊探索技能_FunctionParams* ptr = (__特殊探索技能_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__特殊探索技能_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Result = Result;
		if ((UnrealScriptStructProxy)(object)指令 != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SInputCommand.StaticStruct(), (nint)(&ptr->指令), ((UnrealObject)指令).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __特殊探索技能_NativeFunctionPtr, (void*)ptr);
		Result = ptr->Result;
		if ((UnrealScriptStructProxy)(object)指令 != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SInputCommand.StaticStruct(), ((UnrealObject)指令).NativePtr, (nint)(&ptr->指令), 1, false);
		}
	}

	[SkipLocalsInit]
	public unsafe override void 瞄准按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__瞄准按下事件_FunctionParams* ptr = (__瞄准按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__瞄准按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __瞄准按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 幻象2长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象2长按_FunctionParams* ptr = (__幻象2长按_FunctionParams*)(((long)stackalloc byte[59] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象2长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象2长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 瞄准按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__瞄准按下_FunctionParams* ptr = (__瞄准按下_FunctionParams*)(((long)stackalloc byte[59] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__瞄准按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __瞄准按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 幻象2抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象2抬起_FunctionParams* ptr = (__幻象2抬起_FunctionParams*)(((long)stackalloc byte[59] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象2抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象2抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 技能1按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__技能1按下_FunctionParams* ptr = (__技能1按下_FunctionParams*)(((long)stackalloc byte[59] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__技能1按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __技能1按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override void 锁定目标按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__锁定目标按下事件_FunctionParams* ptr = (__锁定目标按下事件_FunctionParams*)(((long)stackalloc byte[127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__锁定目标按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __锁定目标按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 通用交互按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__通用交互按下_FunctionParams* ptr = (__通用交互按下_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__通用交互按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __通用交互按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 攻击长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__攻击长按_FunctionParams* ptr = (__攻击长按_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攻击长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攻击长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 攻击按下(float time)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__攻击按下_FunctionParams* ptr = (__攻击按下_FunctionParams*)(((long)stackalloc byte[135] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攻击按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攻击按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override void 锁定目标抬起事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__锁定目标抬起事件_FunctionParams* ptr = (__锁定目标抬起事件_FunctionParams*)(((long)stackalloc byte[127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__锁定目标抬起事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __锁定目标抬起事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override SInputHoldConfig GetUnrealHoldConfig(int action)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetUnrealHoldConfig_FunctionParams* ptr = (__GetUnrealHoldConfig_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetUnrealHoldConfig_NativeFunctionPtr), (void*)ptr, 1);
		ptr->action = action;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetUnrealHoldConfig_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe override SInputCaches GetUnrealCacheConfig(int action)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetUnrealCacheConfig_FunctionParams* ptr = (__GetUnrealCacheConfig_FunctionParams*)(((long)stackalloc byte[67] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetUnrealCacheConfig_NativeFunctionPtr), (void*)ptr, 1);
		ptr->action = action;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetUnrealCacheConfig_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 幻象2按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象2按下_FunctionParams* ptr = (__幻象2按下_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象2按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象2按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 幻象1长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__幻象1长按_FunctionParams* ptr = (__幻象1长按_FunctionParams*)(((long)stackalloc byte[59] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象1长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象1长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 幻象1抬起(float time)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__幻象1抬起_FunctionParams* ptr = (__幻象1抬起_FunctionParams*)(((long)stackalloc byte[279] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象1抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象1抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 幻象1按下(float time)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__幻象1按下_FunctionParams* ptr = (__幻象1按下_FunctionParams*)(((long)stackalloc byte[279] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__幻象1按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __幻象1按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 闪避抬起(float time)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__闪避抬起_FunctionParams* ptr = (__闪避抬起_FunctionParams*)(((long)stackalloc byte[167] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__闪避抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __闪避抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 闪避按下(float time)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__闪避按下_FunctionParams* ptr = (__闪避按下_FunctionParams*)(((long)stackalloc byte[839] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__闪避按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __闪避按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 攀爬抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__攀爬抬起_FunctionParams* ptr = (__攀爬抬起_FunctionParams*)(((long)stackalloc byte[67] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攀爬抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攀爬抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override void 跳跃按下事件(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__跳跃按下事件_FunctionParams* ptr = (__跳跃按下事件_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__跳跃按下事件_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __跳跃按下事件_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 锁定目标长按(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__锁定目标长按_FunctionParams* ptr = (__锁定目标长按_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__锁定目标长按_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __锁定目标长按_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 走跑切换按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__走跑切换按下_FunctionParams* ptr = (__走跑切换按下_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__走跑切换按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __走跑切换按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 攀爬按下(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__攀爬按下_FunctionParams* ptr = (__攀爬按下_FunctionParams*)(((long)stackalloc byte[67] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__攀爬按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __攀爬按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 跳跃抬起(float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__跳跃抬起_FunctionParams* ptr = (__跳跃抬起_FunctionParams*)(((long)stackalloc byte[59] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__跳跃抬起_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __跳跃抬起_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe override SInputCommand 跳跃按下(float time)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__跳跃按下_FunctionParams* ptr = (__跳跃按下_FunctionParams*)(((long)stackalloc byte[183] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__跳跃按下_NativeFunctionPtr), (void*)ptr, 1);
		ptr->time = time;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __跳跃按下_NativeFunctionPtr, (void*)ptr);
		return new SInputCommand((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	protected BP_InputComponent_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
