using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Effect.BluePrint.BP_FX_Common;

[UnrealObjectPath("/Game/Aki/Effect/BluePrint/BP_FX_Common/BP_Fx_Scanning_2_7.BP_Fx_Scanning_2_7_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_Fx_Scanning_2_7_C : __TsBpFxEffect_InheritProxy, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StaticVariableRuleIgnore]
	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	public new const string __ObjectPath = "/Game/Aki/Effect/BluePrint/BP_FX_Common/BP_Fx_Scanning_2_7.BP_Fx_Scanning_2_7_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PostProcess;

	internal static int __PropertyOffset_Timeline_0;

	internal static int __PropertyOffset_衰退范围;

	internal static int __PropertyOffset_轮廓强度;

	internal static int __PropertyOffset_扫描带强度;

	internal static int __PropertyOffset_扫描范围;

	internal static int __PropertyOffset_ScanMaterial;

	internal static int __PropertyOffset_反向;

	internal static int __PropertyOffset_Play_Time;

	internal static int __PropertyOffset_ScanMaterialMID;

	internal static int __PropertyOffset_PlaySpeed;

	internal static int __PropertyOffset_StartTicking;

	internal static int __PropertyOffset_IsUsedForSeq;

	internal static int __PropertyOffset_SeqLifeCycle;

	private static nint __StartScanEffect_NativeFunctionPtr;

	private static nint __SetRevert_NativeFunctionPtr;

	private static nint __扫描范围__FinishedFunc_NativeFunctionPtr;

	private static nint __扫描范围__UpdateFunc_NativeFunctionPtr;

	private static nint __扫描带强度__FinishedFunc_NativeFunctionPtr;

	private static nint __扫描带强度__UpdateFunc_NativeFunctionPtr;

	private static nint __轮廓强度__FinishedFunc_NativeFunctionPtr;

	private static nint __轮廓强度__UpdateFunc_NativeFunctionPtr;

	private static nint __衰退范围__FinishedFunc_NativeFunctionPtr;

	private static nint __衰退范围__UpdateFunc_NativeFunctionPtr;

	private static nint __Timeline_0__FinishedFunc_NativeFunctionPtr;

	private static nint __Timeline_0__UpdateFunc_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	public unsafe UPostProcessComponent? PostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PostProcess), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTimelineComponent? Timeline_0
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTimelineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Timeline_0));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Timeline_0), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTimelineComponent? 衰退范围
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTimelineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_衰退范围));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_衰退范围), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTimelineComponent? 轮廓强度
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTimelineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_轮廓强度));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_轮廓强度), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTimelineComponent? 扫描带强度
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTimelineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_扫描带强度));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_扫描带强度), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTimelineComponent? 扫描范围
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTimelineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_扫描范围));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_扫描范围), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInterface? ScanMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool 反向
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_反向);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_反向) = value;
		}
	}

	public unsafe float Play_Time
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Play_Time);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Play_Time) = value;
		}
	}

	public unsafe UMaterialInstanceDynamic? ScanMaterialMID
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanMaterialMID));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanMaterialMID), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float PlaySpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlaySpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlaySpeed) = value;
		}
	}

	public unsafe bool StartTicking
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartTicking);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartTicking) = value;
		}
	}

	public unsafe bool IsUsedForSeq
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUsedForSeq);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUsedForSeq) = value;
		}
	}

	public unsafe float SeqLifeCycle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqLifeCycle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqLifeCycle) = value;
		}
	}

	[SkipLocalsInit]
	public new unsafe void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected new unsafe void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Effect/BluePrint/BP_FX_Common/BP_Fx_Scanning_2_7.BP_Fx_Scanning_2_7_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_Fx_Scanning_2_7_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_Fx_Scanning_2_7_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void StartScanEffect()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __StartScanEffect_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetRevert()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetRevert_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 扫描范围__FinishedFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __扫描范围__FinishedFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 扫描范围__UpdateFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __扫描范围__UpdateFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 扫描带强度__FinishedFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __扫描带强度__FinishedFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 扫描带强度__UpdateFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __扫描带强度__UpdateFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 轮廓强度__FinishedFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __轮廓强度__FinishedFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 轮廓强度__UpdateFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __轮廓强度__UpdateFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 衰退范围__FinishedFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __衰退范围__FinishedFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 衰退范围__UpdateFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __衰退范围__UpdateFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Timeline_0__FinishedFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Timeline_0__FinishedFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Timeline_0__UpdateFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Timeline_0__UpdateFunc_NativeFunctionPtr, (void*)null);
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

	protected BP_Fx_Scanning_2_7_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
