using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Vision;

[UnrealObjectPath("/Game/Aki/Character/Vision/BP_BaseVision.BP_BaseVision_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_BaseVision_C : __TsBaseCharacter_InheritProxy, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __获取召唤角色_FunctionParams
	{
		[FieldOffset(0)]
		public nint 召唤角色;
	}

	[StructLayout(LayoutKind.Explicit, Size = 352)]
	protected ref struct __获取幻象数据_FunctionParams
	{
		[FieldOffset(0)]
		public byte 幻象数据;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public new const string __ObjectPath = "/Game/Aki/Character/Vision/BP_BaseVision.BP_BaseVision_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_显像放大比例;

	internal static int __PropertyOffset_显像缩小比例;

	internal static int __PropertyOffset_显像时是否需要打开可视化;

	internal static int __PropertyOffset_显像时是否需要特殊pose;

	private static nint __获取召唤角色_NativeFunctionPtr;

	private static nint __获取幻象数据_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __显像初始化_NativeFunctionPtr;

	private static nint __显像结束_NativeFunctionPtr;

	public unsafe FVector 显像放大比例
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_显像放大比例));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_显像放大比例), value);
		}
	}

	public unsafe FVector 显像缩小比例
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_显像缩小比例));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_显像缩小比例), value);
		}
	}

	public unsafe bool 显像时是否需要打开可视化
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_显像时是否需要打开可视化);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_显像时是否需要打开可视化) = value;
		}
	}

	public unsafe bool 显像时是否需要特殊pose
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_显像时是否需要特殊pose);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_显像时是否需要特殊pose) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Vision/BP_BaseVision.BP_BaseVision_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_BaseVision_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_BaseVision_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取召唤角色(ref TsBaseCharacter? 召唤角色)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__获取召唤角色_FunctionParams* ptr = (__获取召唤角色_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取召唤角色_NativeFunctionPtr), (void*)ptr, 1);
		TsBaseCharacter? obj = 召唤角色;
		ptr->召唤角色 = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取召唤角色_NativeFunctionPtr, (void*)ptr);
		召唤角色 = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(ptr->召唤角色);
	}

	[SkipLocalsInit]
	public unsafe virtual void 获取幻象数据(ref SVisionData? 幻象数据)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		__获取幻象数据_FunctionParams* ptr = (__获取幻象数据_FunctionParams*)(((long)stackalloc byte[367] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取幻象数据_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)幻象数据 != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SVisionData.StaticStruct(), (nint)(&ptr->幻象数据), ((UnrealObject)幻象数据).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __获取幻象数据_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)幻象数据 != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SVisionData.StaticStruct(), ((UnrealObject)幻象数据).NativePtr, (nint)(&ptr->幻象数据), 1, false);
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取幻象数据_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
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

	[SkipLocalsInit]
	public unsafe virtual void 显像初始化()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __显像初始化_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 显像结束()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __显像结束_NativeFunctionPtr, (void*)null);
	}

	protected BP_BaseVision_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
