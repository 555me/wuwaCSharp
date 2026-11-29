using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interface;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.SceneCapture_3To2;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/SceneCapture_3To2/BP_SceneCapture_3To2.BP_SceneCapture_3To2_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SceneCapture_3To2_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject, IBPI_SceneBp_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetAoiRange_FunctionParams
	{
		[FieldOffset(0)]
		public int ret;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ShouldStopOnHide_FunctionParams
	{
		[FieldOffset(0)]
		public bool ret;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetEnablePPV_FunctionParams
	{
		[FieldOffset(0)]
		public float Enable3To2Toggle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/SceneCapture_3To2/BP_SceneCapture_3To2.BP_SceneCapture_3To2_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SceneCaptureComponent2D;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_HiddenActor;

	private TArray<AActor>? _HiddenActor;

	internal static int __PropertyOffset_ActorPosition;

	private TArray<AActor>? _ActorPosition;

	internal static int __PropertyOffset_Capture;

	internal static int __PropertyOffset_PPV;

	internal static int __PropertyOffset_RTSoft;

	internal static int __PropertyOffset_RT;

	internal static int __PropertyOffset_First;

	private static nint __GetAoiRange_NativeFunctionPtr;

	private static nint __ShouldStopOnHide_NativeFunctionPtr;

	private static nint __DisableToonDepth_NativeFunctionPtr;

	private static nint __EnableToonDepth_NativeFunctionPtr;

	private static nint __AllowOcclusionQueries_NativeFunctionPtr;

	private static nint __ClearRT_NativeFunctionPtr;

	private static nint __SetEnablePPV_NativeFunctionPtr;

	private static nint __CaptureScene_Running_NativeFunctionPtr;

	private static nint __TickOutside_NativeFunctionPtr;

	private static nint __Start_NativeFunctionPtr;

	private static nint __Stop_NativeFunctionPtr;

	private static nint __Pause_NativeFunctionPtr;

	private static nint __Resume_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __ReceiveDestroyed_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	public unsafe USceneCaptureComponent2D? SceneCaptureComponent2D
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneCaptureComponent2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneCaptureComponent2D));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneCaptureComponent2D), (IUnrealUObject)(object)value);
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

	public TArray<AActor> HiddenActor
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HiddenActor ?? (_HiddenActor = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_HiddenActor, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(HiddenActor, value);
		}
	}

	public TArray<AActor> ActorPosition
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ActorPosition ?? (_ActorPosition = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_ActorPosition, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(ActorPosition, value);
		}
	}

	public unsafe bool Capture
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Capture);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Capture) = value;
		}
	}

	public unsafe AKuroPostProcessVolume? PPV
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AKuroPostProcessVolume>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PPV));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PPV), (IUnrealUObject)(object)value);
		}
	}

	public TSoftObjectPtr<UTextureRenderTarget2D> RTSoft
	{
		get
		{
			return new TSoftObjectPtr<UTextureRenderTarget2D>(((UnrealObject)this).NativePtr + __PropertyOffset_RTSoft, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_RTSoft, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe UTextureRenderTarget2D? RT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RT), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool First
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_First);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_First) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/SceneCapture_3To2/BP_SceneCapture_3To2.BP_SceneCapture_3To2_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SceneCapture_3To2_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SceneCapture_3To2_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void GetAoiRange(ref int ret)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetAoiRange_FunctionParams* ptr = (__GetAoiRange_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAoiRange_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ret = ret;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetAoiRange_NativeFunctionPtr, (void*)ptr);
		ret = ptr->ret;
	}

	[SkipLocalsInit]
	public unsafe virtual void ShouldStopOnHide(ref bool ret)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ShouldStopOnHide_FunctionParams* ptr = (__ShouldStopOnHide_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ShouldStopOnHide_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ret = ret;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ShouldStopOnHide_NativeFunctionPtr, (void*)ptr);
		ret = ptr->ret;
	}

	[SkipLocalsInit]
	public unsafe virtual void DisableToonDepth()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DisableToonDepth_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void EnableToonDepth()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EnableToonDepth_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void AllowOcclusionQueries()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AllowOcclusionQueries_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearRT()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearRT_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetEnablePPV(float Enable3To2Toggle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetEnablePPV_FunctionParams* ptr = (__SetEnablePPV_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetEnablePPV_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Enable3To2Toggle = Enable3To2Toggle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetEnablePPV_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void CaptureScene_Running()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CaptureScene_Running_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TickOutside()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TickOutside_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Start()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Start_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Stop()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Stop_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Pause()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Pause_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Resume()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Resume_NativeFunctionPtr, (void*)null);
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

	[SkipLocalsInit]
	public unsafe override void ReceiveDestroyed()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveDestroyed_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveDestroyed_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveDestroyed_NativeFunctionPtr, (void*)null);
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

	protected BP_SceneCapture_3To2_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
