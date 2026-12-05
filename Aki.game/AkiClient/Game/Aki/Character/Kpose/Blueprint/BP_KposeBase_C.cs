using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Kpose.Blueprint;

[UnrealObjectPath("/Game/Aki/Character/Kpose/Blueprint/BP_KposeBase.BP_KposeBase_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_KposeBase_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 224)]
	protected ref struct __PlayEffect_FunctionParams
	{
		[FieldOffset(0)]
		public byte EffectData;

		[FieldOffset(48)]
		public nint Component;

		[FieldOffset(56)]
		public FName AttachSocket;

		[FieldOffset(80)]
		public FTransform Transform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Kpose/Blueprint/BP_KposeBase.BP_KposeBase_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KuroPostProcess;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_IsInEditor;

	internal static int __PropertyOffset_MaterialPlayTime;

	internal static int __PropertyOffset_CachedHandles;

	private TArray<int>? _CachedHandles;

	internal static int __PropertyOffset_DynamicMaterials;

	private TArray<UMaterialInstanceDynamic>? _DynamicMaterials;

	internal static int __PropertyOffset_PassTime;

	internal static int __PropertyOffset_TempFloatValue;

	private TMap<FName, float>? _TempFloatValue;

	internal static int __PropertyOffset_TempColorValue;

	private TMap<FName, FLinearColor>? _TempColorValue;

	internal static int __PropertyOffset_TimeNormalized;

	internal static int __PropertyOffset_PlatformStaticMesh;

	internal static int __PropertyOffset_MaterialPrefix1_不可修改_;

	internal static int __PropertyOffset_CameraArmLength;

	internal static int __PropertyOffset_DA_UIWeather;

	private static nint __ChangePlatform_NativeFunctionPtr;

	private static nint __PlayEnd_NativeFunctionPtr;

	private static nint __PlayStart_NativeFunctionPtr;

	private static nint __PlayEffect_NativeFunctionPtr;

	private static nint __StopEffects_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __EditorInit_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	public unsafe UKuroPostProcessComponent? KuroPostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroPostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroPostProcess), (IUnrealUObject)(object)value);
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

	public unsafe bool IsInEditor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInEditor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInEditor) = value;
		}
	}

	public unsafe float MaterialPlayTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialPlayTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialPlayTime) = value;
		}
	}

	public TArray<int> CachedHandles
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CachedHandles ?? (_CachedHandles = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_CachedHandles, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(CachedHandles, value);
		}
	}

	public TArray<UMaterialInstanceDynamic> DynamicMaterials
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DynamicMaterials ?? (_DynamicMaterials = new TArray<UMaterialInstanceDynamic>(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicMaterials, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UMaterialInstanceDynamic>(DynamicMaterials, value);
		}
	}

	public unsafe float PassTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PassTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PassTime) = value;
		}
	}

	public TMap<FName, float> TempFloatValue
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TempFloatValue ?? (_TempFloatValue = new TMap<FName, float>(((UnrealObject)this).NativePtr + __PropertyOffset_TempFloatValue, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, float>(TempFloatValue, value);
		}
	}

	public TMap<FName, FLinearColor> TempColorValue
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TempColorValue ?? (_TempColorValue = new TMap<FName, FLinearColor>(((UnrealObject)this).NativePtr + __PropertyOffset_TempColorValue, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, FLinearColor>(TempColorValue, value);
		}
	}

	public unsafe float TimeNormalized
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeNormalized);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeNormalized) = value;
		}
	}

	public unsafe UStaticMesh? PlatformStaticMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PlatformStaticMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PlatformStaticMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe string MaterialPrefix1_不可修改_
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialPrefix1_不可修改_));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialPrefix1_不可修改_), value);
		}
	}

	public unsafe int CameraArmLength
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraArmLength);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraArmLength) = value;
		}
	}

	public unsafe UKuroWeatherDataAsset? DA_UIWeather
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroWeatherDataAsset>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DA_UIWeather));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DA_UIWeather), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Kpose/Blueprint/BP_KposeBase.BP_KposeBase_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_KposeBase_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_KposeBase_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void ChangePlatform()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ChangePlatform_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayEffect(TSoftObjectPtr<UEffectModelBase> EffectData, USkeletalMeshComponent? Component, FName AttachSocket, FTransform Transform)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		__PlayEffect_FunctionParams* ptr = (__PlayEffect_FunctionParams*)(((long)stackalloc byte[239] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__PlayEffect_NativeFunctionPtr), (void*)ptr, 1);
		if (EffectData != (TSoftObjectPtr<UEffectModelBase>)null)
		{
			FSoftObjectPtr.NativeCopy((nint)(&ptr->EffectData), ((UnrealObject)EffectData).NativePtr, 1);
		}
		ptr->Component = ((Component != null) ? ((UnrealObject)Component).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->AttachSocket, AttachSocket);
		Unsafe.Write(&ptr->Transform, Transform);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayEffect_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__PlayEffect_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void StopEffects()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __StopEffects_NativeFunctionPtr, (void*)null);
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
	public unsafe override void EditorInit()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorInit_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorInit_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorInit_NativeFunctionPtr, (void*)null);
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

	protected BP_KposeBase_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
