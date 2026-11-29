using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Effect.BluePrint.BP_FX_Common;

[UnrealObjectPath("/Game/Aki/Effect/BluePrint/BP_FX_Common/BP_Fx_WayFinding.BP_Fx_WayFinding_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_Fx_WayFinding_C : AKuroBPActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Effect/BluePrint/BP_FX_Common/BP_Fx_WayFinding.BP_Fx_WayFinding_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NS_Fx_WayFinding;

	internal static int __PropertyOffset_Spline;

	internal static int __PropertyOffset_Distance;

	internal static int __PropertyOffset_MinFragmentsNum;

	internal static int __PropertyOffset_Deactivating;

	internal static int __PropertyOffset_DeactiveAlpha;

	internal static int __PropertyOffset_DeactiveAlphaSpeed;

	private static nint __StopEffect_NativeFunctionPtr;

	private static nint __EnsureEffect_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	public unsafe UNiagaraComponent? NS_Fx_WayFinding
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_WayFinding));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_WayFinding), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USplineComponent? Spline
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Spline));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Spline), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Distance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance) = value;
		}
	}

	public unsafe int MinFragmentsNum
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinFragmentsNum);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinFragmentsNum) = value;
		}
	}

	public unsafe bool Deactivating
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Deactivating);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Deactivating) = value;
		}
	}

	public unsafe float DeactiveAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeactiveAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeactiveAlpha) = value;
		}
	}

	public unsafe float DeactiveAlphaSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeactiveAlphaSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeactiveAlphaSpeed) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Effect/BluePrint/BP_FX_Common/BP_Fx_WayFinding.BP_Fx_WayFinding_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_Fx_WayFinding_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_Fx_WayFinding_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void StopEffect()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __StopEffect_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void EnsureEffect()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EnsureEffect_NativeFunctionPtr, (void*)null);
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

	protected BP_Fx_WayFinding_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
