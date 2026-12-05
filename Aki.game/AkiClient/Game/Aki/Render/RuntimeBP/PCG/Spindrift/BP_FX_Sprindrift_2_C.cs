using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.PCG.Spindrift;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/PCG/Spindrift/BP_FX_Sprindrift_2.BP_FX_Sprindrift_2_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_FX_Sprindrift_2_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject, IBPI_EffectInterface_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int Handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 232)]
	protected ref struct __DayAndNight_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsDayTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int Handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/PCG/Spindrift/BP_FX_Sprindrift_2.BP_FX_Sprindrift_2_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Arrow;

	internal static int __PropertyOffset_Niagara;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_粒子特效;

	internal static int __PropertyOffset_全局时间;

	internal static int __PropertyOffset_浪花数量;

	internal static int __PropertyOffset_浪花范围;

	internal static int __PropertyOffset_浪花颜色_白天_;

	internal static int __PropertyOffset_浪花颜色_夜晚_;

	internal static int __PropertyOffset_浪花周期;

	internal static int __PropertyOffset_周期偏移_白天_夜晚_;

	internal static int __PropertyOffset_Activate;

	internal static int __PropertyOffset_IsDayTime;

	internal static int __PropertyOffset_CaptureMeshComponent;

	internal static int __PropertyOffset_RTCaptureWaveLine;

	internal static int __PropertyOffset_ActivateTime;

	internal static int __PropertyOffset_SceneCaptureComponent;

	private static nint __GetHandle_NativeFunctionPtr;

	private static nint __CaptureWaveLine_NativeFunctionPtr;

	private static nint __DayAndNight_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __SetHandle_NativeFunctionPtr;

	private static nint __RemoveHandle_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	public unsafe UArrowComponent? Arrow
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UArrowComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Arrow));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Arrow), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraComponent? Niagara
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Niagara));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Niagara), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraSystem? 粒子特效
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraSystem>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_粒子特效));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_粒子特效), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int 全局时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_全局时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_全局时间) = value;
		}
	}

	public unsafe int 浪花数量
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_浪花数量);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_浪花数量) = value;
		}
	}

	public unsafe float 浪花范围
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_浪花范围);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_浪花范围) = value;
		}
	}

	public unsafe FLinearColor 浪花颜色_白天_
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_浪花颜色_白天_));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_浪花颜色_白天_), value);
		}
	}

	public unsafe FLinearColor 浪花颜色_夜晚_
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_浪花颜色_夜晚_));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_浪花颜色_夜晚_), value);
		}
	}

	public unsafe float 浪花周期
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_浪花周期);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_浪花周期) = value;
		}
	}

	public unsafe FVector2D 周期偏移_白天_夜晚_
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_周期偏移_白天_夜晚_));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_周期偏移_白天_夜晚_), value);
		}
	}

	public unsafe bool Activate
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Activate);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Activate) = value;
		}
	}

	public unsafe bool IsDayTime
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDayTime);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDayTime) = value;
		}
	}

	public unsafe UStaticMeshComponent? CaptureMeshComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureMeshComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureMeshComponent), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTextureRenderTarget2D? RTCaptureWaveLine
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RTCaptureWaveLine));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RTCaptureWaveLine), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float ActivateTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivateTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivateTime) = value;
		}
	}

	public unsafe USceneCaptureComponent2D? SceneCaptureComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneCaptureComponent2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneCaptureComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneCaptureComponent), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/PCG/Spindrift/BP_FX_Sprindrift_2.BP_FX_Sprindrift_2_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_FX_Sprindrift_2_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_FX_Sprindrift_2_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void GetHandle(ref int Handle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetHandle_FunctionParams* ptr = (__GetHandle_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetHandle_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Handle = Handle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetHandle_NativeFunctionPtr, (void*)ptr);
		Handle = ptr->Handle;
	}

	[SkipLocalsInit]
	public unsafe virtual void CaptureWaveLine()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CaptureWaveLine_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void DayAndNight(bool IsDayTime)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__DayAndNight_FunctionParams* ptr = (__DayAndNight_FunctionParams*)(((long)stackalloc byte[247] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DayAndNight_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsDayTime = IsDayTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DayAndNight_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetHandle(int Handle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetHandle_FunctionParams* ptr = (__SetHandle_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetHandle_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Handle = Handle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetHandle_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void RemoveHandle()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RemoveHandle_NativeFunctionPtr, (void*)null);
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
	public unsafe override void EditorTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_FX_Sprindrift_2_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
