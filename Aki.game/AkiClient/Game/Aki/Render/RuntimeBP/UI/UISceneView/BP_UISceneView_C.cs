using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.UI.UISceneView;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/UI/UISceneView/BP_UISceneView.BP_UISceneView_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_UISceneView_C : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetFov_FunctionParams
	{
		[FieldOffset(0)]
		public float Fov;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetSceneViewMaterailSingleParameter_FunctionParams
	{
		[FieldOffset(0)]
		public FString ParameterName;

		[FieldOffset(16)]
		public float value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetSceneViewMaterialParams_FunctionParams
	{
		[FieldOffset(0)]
		public float CenterOffsetX;

		[FieldOffset(4)]
		public float CenterOffsetY;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetSceneViewMaterialParameters_FunctionParams
	{
		[FieldOffset(0)]
		public float AlphaExp;

		[FieldOffset(4)]
		public float AlphaPosition;

		[FieldOffset(8)]
		public float CenterOffsetX;

		[FieldOffset(12)]
		public float CenterOffsetY;

		[FieldOffset(16)]
		public float FlowSpeed;

		[FieldOffset(20)]
		public float NoiseScale;
	}

	[StructLayout(LayoutKind.Explicit, Size = 336)]
	protected ref struct __GetPlayer0CameraTransformWithOffset_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble RelativeOffset;

		[FieldOffset(32)]
		public FTransformDouble Transform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __AppendSceneView_FunctionParams
	{
		[FieldOffset(0)]
		public nint AttachActor;

		[FieldOffset(16)]
		public FTransformDouble Transform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 184)]
	protected ref struct __BndEvt__BP_UISceneView_Box_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_FunctionParams
	{
		[FieldOffset(0)]
		public nint OverlappedComponent;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public nint OtherComp;

		[FieldOffset(24)]
		public int OtherBodyIndex;

		[FieldOffset(28)]
		public bool bFromSweep;

		[FieldOffset(32)]
		public byte SweepResult;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/UI/UISceneView/BP_UISceneView.BP_UISceneView_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Box;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_TimeLine_Alpha;

	internal static int __PropertyOffset_ScreenSpaceUIRoot;

	internal static int __PropertyOffset_RelativeLoc;

	internal static int __PropertyOffset_RelativeRoc;

	internal static int __PropertyOffset_Fov;

	internal static int __PropertyOffset_FadeInDuration;

	internal static int __PropertyOffset_minAlpha;

	internal static int __PropertyOffset_maxAlpha;

	internal static int __PropertyOffset_isInit_;

	internal static int __PropertyOffset_Show_Flag_Settings;

	private TArray<FEngineShowFlagsSetting>? _Show_Flag_Settings;

	private static nint __SetFov_NativeFunctionPtr;

	private static nint __SetSceneViewMaterailSingleParameter_NativeFunctionPtr;

	private static nint __SetSceneViewMaterialParams_NativeFunctionPtr;

	private static nint __SetSceneViewMaterialParameters_NativeFunctionPtr;

	private static nint __GetPlayer0CameraTransformWithOffset_NativeFunctionPtr;

	private static nint __TimeLine_Alpha__FinishedFunc_NativeFunctionPtr;

	private static nint __TimeLine_Alpha__UpdateFunc_NativeFunctionPtr;

	private static nint __AppendSceneView_NativeFunctionPtr;

	private static nint __InitCapture2DActor_NativeFunctionPtr;

	private static nint __BndEvt__BP_UISceneView_Box_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_NativeFunctionPtr;

	private static nint __CustomInit_NativeFunctionPtr;

	private static nint __StopSceneView_NativeFunctionPtr;

	public unsafe UBoxComponent? Box
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Box));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Box), (IUnrealUObject)(object)value);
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

	public unsafe UTimelineComponent? TimeLine_Alpha
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTimelineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeLine_Alpha));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeLine_Alpha), (IUnrealUObject)(object)value);
		}
	}

	public unsafe AUIContainerActor? ScreenSpaceUIRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AUIContainerActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenSpaceUIRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenSpaceUIRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVector RelativeLoc
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeLoc));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeLoc), value);
		}
	}

	public unsafe FRotator RelativeRoc
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeRoc));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeRoc), value);
		}
	}

	public unsafe float Fov
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fov);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fov) = value;
		}
	}

	public unsafe float FadeInDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeInDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeInDuration) = value;
		}
	}

	public unsafe float minAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_minAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_minAlpha) = value;
		}
	}

	public unsafe float maxAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_maxAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_maxAlpha) = value;
		}
	}

	public unsafe bool isInit_
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_isInit_);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_isInit_) = value;
		}
	}

	public TArray<FEngineShowFlagsSetting> Show_Flag_Settings
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Show_Flag_Settings ?? (_Show_Flag_Settings = new TArray<FEngineShowFlagsSetting>(((UnrealObject)this).NativePtr + __PropertyOffset_Show_Flag_Settings, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FEngineShowFlagsSetting>(Show_Flag_Settings, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/UI/UISceneView/BP_UISceneView.BP_UISceneView_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_UISceneView_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_UISceneView_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void SetFov(float Fov)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetFov_FunctionParams* ptr = (__SetFov_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetFov_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Fov = Fov;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetFov_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetSceneViewMaterailSingleParameter(string ParameterName, float value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		__SetSceneViewMaterailSingleParameter_FunctionParams* ptr = (__SetSceneViewMaterailSingleParameter_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetSceneViewMaterailSingleParameter_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->ParameterName), ParameterName);
		ptr->value = value;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetSceneViewMaterailSingleParameter_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetSceneViewMaterailSingleParameter_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetSceneViewMaterialParams(float CenterOffsetX, float CenterOffsetY)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetSceneViewMaterialParams_FunctionParams* ptr = (__SetSceneViewMaterialParams_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetSceneViewMaterialParams_NativeFunctionPtr), (void*)ptr, 1);
		ptr->CenterOffsetX = CenterOffsetX;
		ptr->CenterOffsetY = CenterOffsetY;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetSceneViewMaterialParams_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetSceneViewMaterialParameters(float AlphaExp, float AlphaPosition, float CenterOffsetX, float CenterOffsetY, float FlowSpeed, float NoiseScale)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetSceneViewMaterialParameters_FunctionParams* ptr = (__SetSceneViewMaterialParameters_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetSceneViewMaterialParameters_NativeFunctionPtr), (void*)ptr, 1);
		ptr->AlphaExp = AlphaExp;
		ptr->AlphaPosition = AlphaPosition;
		ptr->CenterOffsetX = CenterOffsetX;
		ptr->CenterOffsetY = CenterOffsetY;
		ptr->FlowSpeed = FlowSpeed;
		ptr->NoiseScale = NoiseScale;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetSceneViewMaterialParameters_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetPlayer0CameraTransformWithOffset(FVectorDouble RelativeOffset, ref FTransformDouble Transform)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		__GetPlayer0CameraTransformWithOffset_FunctionParams* ptr = (__GetPlayer0CameraTransformWithOffset_FunctionParams*)(((long)stackalloc byte[351] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetPlayer0CameraTransformWithOffset_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->RelativeOffset, RelativeOffset);
		Unsafe.Write(&ptr->Transform, Transform);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetPlayer0CameraTransformWithOffset_NativeFunctionPtr, (void*)ptr);
		Transform = ptr->Transform;
	}

	[SkipLocalsInit]
	public unsafe virtual void TimeLine_Alpha__FinishedFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TimeLine_Alpha__FinishedFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TimeLine_Alpha__UpdateFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TimeLine_Alpha__UpdateFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void AppendSceneView(AUIContainerActor? AttachActor, FTransformDouble Transform)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		__AppendSceneView_FunctionParams* ptr = (__AppendSceneView_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AppendSceneView_NativeFunctionPtr), (void*)ptr, 1);
		ptr->AttachActor = ((AttachActor != null) ? ((UnrealObject)AttachActor).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->Transform, Transform);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AppendSceneView_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void InitCapture2DActor()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InitCapture2DActor_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void BndEvt__BP_UISceneView_Box_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature(UPrimitiveComponent? OverlappedComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, int OtherBodyIndex, bool bFromSweep, in FHitResult? SweepResult)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		__BndEvt__BP_UISceneView_Box_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_FunctionParams* ptr = (__BndEvt__BP_UISceneView_Box_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_FunctionParams*)(((long)stackalloc byte[199] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BndEvt__BP_UISceneView_Box_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OverlappedComponent = ((OverlappedComponent != null) ? ((UnrealObject)OverlappedComponent).NativePtr : IntPtr.Zero);
		ptr->OtherActor = ((OtherActor != null) ? ((UnrealObject)OtherActor).NativePtr : IntPtr.Zero);
		ptr->OtherComp = ((OtherComp != null) ? ((UnrealObject)OtherComp).NativePtr : IntPtr.Zero);
		ptr->OtherBodyIndex = OtherBodyIndex;
		ptr->bFromSweep = bFromSweep;
		if ((UnrealScriptStructProxy)(object)SweepResult != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), (nint)(&ptr->SweepResult), ((UnrealObject)SweepResult).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BndEvt__BP_UISceneView_Box_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void CustomInit()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CustomInit_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void StopSceneView()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __StopSceneView_NativeFunctionPtr, (void*)null);
	}

	protected BP_UISceneView_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
