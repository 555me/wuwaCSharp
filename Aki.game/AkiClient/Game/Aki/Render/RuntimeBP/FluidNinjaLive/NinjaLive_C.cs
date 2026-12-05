using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.FluidNinjaLive;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/FluidNinjaLive/NinjaLive.NinjaLive_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class NinjaLive_C : AUKuroCustomCookActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InpTchEvt_Released_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> FingerIndex;

		[FieldOffset(4)]
		public FVector Location;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InpTchEvt_Pressed_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> FingerIndex;

		[FieldOffset(4)]
		public FVector Location;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_1_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_0_FunctionParams
	{
		[FieldOffset(0)]
		public byte Key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __LiveActivation_FunctionParams
	{
		[FieldOffset(0)]
		public FName ParamName;

		[FieldOffset(12)]
		public float FadeTimeOfBrush;

		[FieldOffset(16)]
		public float FadeTimeOfCanvas;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __LiveFluidParams_FunctionParams
	{
		[FieldOffset(0)]
		public float BrushSize;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 184)]
	protected ref struct __BeginOverlapComponent_FunctionParams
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

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __EndOverlapComponent_FunctionParams
	{
		[FieldOffset(0)]
		public nint OverlappedComponent;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public nint OtherComp;

		[FieldOffset(24)]
		public int OtherBodyIndex;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveActorEndOverlap_FunctionParams
	{
		[FieldOffset(0)]
		public nint OtherActor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveActorBeginOverlap_FunctionParams
	{
		[FieldOffset(0)]
		public nint OtherActor;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/FluidNinjaLive/NinjaLive.NinjaLive_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OwnerRePlayEvent__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_InteractionVolume;

	internal static int __PropertyOffset_ActivationVolume;

	internal static int __PropertyOffset_TraceMesh;

	internal static int __PropertyOffset_Root;

	internal static int __PropertyOffset_RT_DensityPreview;

	internal static int __PropertyOffset_InactiveGrayMaterial;

	internal static int __PropertyOffset_DisableBlueprint;

	internal static int __PropertyOffset_TimeCounterForBrush;

	internal static int __PropertyOffset_DeltaSeconds;

	internal static int __PropertyOffset_MousePressed;

	internal static int __PropertyOffset_ShowTraceMeshInEditor;

	internal static int __PropertyOffset_TraceMeshSize;

	internal static int __PropertyOffset_OverlapBasedInteraction;

	internal static int __PropertyOffset_NinjaLIVECollisionExclude;

	private TArray<NinjaLive_C>? _NinjaLIVECollisionExclude;

	internal static int __PropertyOffset_Time;

	internal static int __PropertyOffset_SimActivatedByPawnProximity;

	internal static int __PropertyOffset_ShowActivationVolumeInEditor;

	internal static int __PropertyOffset_ActivationVolumeSize;

	internal static int __PropertyOffset_ActivatorProximityCheckFrequency;

	internal static int __PropertyOffset_ActivatorType;

	internal static int __PropertyOffset_Activator;

	internal static int __PropertyOffset_PawnInsideActivationBounds;

	internal static int __PropertyOffset_InitDone;

	internal static int __PropertyOffset_BeginPlaySupressed;

	internal static int __PropertyOffset_UseTraceMeshAsInteractionVolume;

	internal static int __PropertyOffset_ShowInteractionVolumeInEditor;

	internal static int __PropertyOffset_InteractionVolumeSize;

	internal static int __PropertyOffset_MultipleTouchLookup;

	private TArray<bool>? _MultipleTouchLookup;

	internal static int __PropertyOffset_TickRateCustom;

	internal static int __PropertyOffset_InteractionVolumeTemplate;

	internal static int __PropertyOffset_TrackActorPrimitiveComponentsWithTag;

	internal static int __PropertyOffset_TrackActorSkeletalMeshComponentsWithTag;

	internal static int __PropertyOffset_OverlapFilterInclusiveObjType;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _OverlapFilterInclusiveObjType;

	internal static int __PropertyOffset_OverlapFilterInclusiveBoneNameExact;

	private TArray<FName>? _OverlapFilterInclusiveBoneNameExact;

	internal static int __PropertyOffset_OverlapFilterInclusiveBoneNamePartial;

	private TArray<string>? _OverlapFilterInclusiveBoneNamePartial;

	internal static int __PropertyOffset_ExcludeSpecificActorsFromOverlap;

	private TArray<AActor>? _ExcludeSpecificActorsFromOverlap;

	internal static int __PropertyOffset_AutoExcludeLargeOverlappingObjects;

	internal static int __PropertyOffset_OverlapFilterInclusiveCollisionType;

	private TMap<TEnumAsByte<ECollisionChannel>, TEnumAsByte<EObjectTypeQuery>>? _OverlapFilterInclusiveCollisionType;

	internal static int __PropertyOffset_ActivationEventsDebugPrint;

	internal static int __PropertyOffset_SimContainerCapacityWarning;

	internal static int __PropertyOffset_SaveDebugTextToLog;

	internal static int __PropertyOffset_DebugTextLifeTimeLength;

	internal static int __PropertyOffset_OverlappingSkeletalMesh;

	internal static int __PropertyOffset_BrushStrengthTemp2;

	internal static int __PropertyOffset_InputFeedbackTemp1;

	internal static int __PropertyOffset_DisableAndNotTickBlock;

	internal static int __PropertyOffset_OverlappingComponents;

	private TArray<UPrimitiveComponent>? _OverlappingComponents;

	internal static int __PropertyOffset_OverlappingActors;

	private TArray<AActor>? _OverlappingActors;

	internal static int __PropertyOffset_SkeletalMesh_TempArray_Pairs;

	private TMap<int, UPrimitiveComponent>? _SkeletalMesh_TempArray_Pairs;

	internal static int __PropertyOffset_OverlappingActorsInitial;

	private TArray<AActor>? _OverlappingActorsInitial;

	internal static int __PropertyOffset_OwnerRePlayEvent;

	private OwnerRePlayEvent? _OwnerRePlayEvent;

	internal static int __PropertyOffset_OverrideComponentVariables;

	internal static int __PropertyOffset_AutoConnectToMemoryPool_IF_Found;

	internal static int __PropertyOffset_OutputFilterMaterialIndex;

	internal static int __PropertyOffset_ShowLODdebugMessagesOnScreen;

	internal static int __PropertyOffset_GlobalBrushScale;

	internal static int __PropertyOffset_LOD1_ReduceIterations;

	internal static int __PropertyOffset_LOD2_ReduceSamplingFPS;

	internal static int __PropertyOffset_LOD3_ReduceCollisionAmount;

	internal static int __PropertyOffset_MinSamplingFPS;

	internal static int __PropertyOffset_LOD_FarBound;

	internal static int __PropertyOffset_LOD_NearBound;

	internal static int __PropertyOffset_DownscaleCollisionPainterResolution;

	internal static int __PropertyOffset_DownscalePressureResolution;

	internal static int __PropertyOffset_SingleTargetMode;

	internal static int __PropertyOffset_InitialActorsProcessed;

	internal static int __PropertyOffset_SKMeshTagged;

	internal static int __PropertyOffset_bOnlySelfTraceMesh;

	internal static int __PropertyOffset_bOnlyFirstSkeletal;

	internal static int __PropertyOffset_tempArray;

	private TArray<USkeletalMeshComponent>? _tempArray;

	private static nint __ResetTempArrays_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __InpTchEvt_Released_NativeFunctionPtr;

	private static nint __InpTchEvt_Pressed_NativeFunctionPtr;

	private static nint __InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_1_NativeFunctionPtr;

	private static nint __InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_0_NativeFunctionPtr;

	private static nint __LiveActivation_NativeFunctionPtr;

	private static nint __LiveFluidParams_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __RePlay_NativeFunctionPtr;

	private static nint __BeforeCookForPC_NativeFunctionPtr;

	private static nint __BeforeCookForMobile_NativeFunctionPtr;

	private static nint __BeginOverlapComponent_NativeFunctionPtr;

	private static nint __EndOverlapComponent_NativeFunctionPtr;

	private static nint __ReceiveActorEndOverlap_NativeFunctionPtr;

	private static nint __ReceiveActorBeginOverlap_NativeFunctionPtr;

	public unsafe UBoxComponent? InteractionVolume
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionVolume));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionVolume), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UBoxComponent? ActivationVolume
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivationVolume));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivationVolume), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? TraceMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TraceMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TraceMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? Root
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Root));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Root), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTextureRenderTarget2D? RT_DensityPreview
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RT_DensityPreview));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RT_DensityPreview), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstance? InactiveGrayMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InactiveGrayMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InactiveGrayMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool DisableBlueprint
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableBlueprint);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableBlueprint) = value;
		}
	}

	public unsafe float TimeCounterForBrush
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeCounterForBrush);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeCounterForBrush) = value;
		}
	}

	public unsafe float DeltaSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaSeconds) = value;
		}
	}

	public unsafe bool MousePressed
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MousePressed);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MousePressed) = value;
		}
	}

	public unsafe bool ShowTraceMeshInEditor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowTraceMeshInEditor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowTraceMeshInEditor) = value;
		}
	}

	public unsafe FVector TraceMeshSize
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TraceMeshSize));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TraceMeshSize), value);
		}
	}

	public unsafe bool OverlapBasedInteraction
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverlapBasedInteraction);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverlapBasedInteraction) = value;
		}
	}

	public TArray<NinjaLive_C> NinjaLIVECollisionExclude
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NinjaLIVECollisionExclude ?? (_NinjaLIVECollisionExclude = new TArray<NinjaLive_C>(((UnrealObject)this).NativePtr + __PropertyOffset_NinjaLIVECollisionExclude, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<NinjaLive_C>(NinjaLIVECollisionExclude, value);
		}
	}

	public unsafe float Time
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time) = value;
		}
	}

	public unsafe bool SimActivatedByPawnProximity
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SimActivatedByPawnProximity);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SimActivatedByPawnProximity) = value;
		}
	}

	public unsafe bool ShowActivationVolumeInEditor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowActivationVolumeInEditor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowActivationVolumeInEditor) = value;
		}
	}

	public unsafe FVector ActivationVolumeSize
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivationVolumeSize));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivationVolumeSize), value);
		}
	}

	public unsafe float ActivatorProximityCheckFrequency
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivatorProximityCheckFrequency);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivatorProximityCheckFrequency) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionChannel> ActivatorType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECollisionChannel>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivatorType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivatorType), value);
		}
	}

	public unsafe AActor? Activator
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Activator));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Activator), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool PawnInsideActivationBounds
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PawnInsideActivationBounds);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PawnInsideActivationBounds) = value;
		}
	}

	public unsafe bool InitDone
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitDone);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitDone) = value;
		}
	}

	public unsafe bool BeginPlaySupressed
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeginPlaySupressed);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeginPlaySupressed) = value;
		}
	}

	public unsafe bool UseTraceMeshAsInteractionVolume
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseTraceMeshAsInteractionVolume);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseTraceMeshAsInteractionVolume) = value;
		}
	}

	public unsafe bool ShowInteractionVolumeInEditor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowInteractionVolumeInEditor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowInteractionVolumeInEditor) = value;
		}
	}

	public unsafe FVector InteractionVolumeSize
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionVolumeSize));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionVolumeSize), value);
		}
	}

	public TArray<bool> MultipleTouchLookup
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MultipleTouchLookup ?? (_MultipleTouchLookup = new TArray<bool>(((UnrealObject)this).NativePtr + __PropertyOffset_MultipleTouchLookup, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<bool>(MultipleTouchLookup, value);
		}
	}

	public unsafe float TickRateCustom
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TickRateCustom);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TickRateCustom) = value;
		}
	}

	public unsafe UPrimitiveComponent? InteractionVolumeTemplate
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPrimitiveComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionVolumeTemplate));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionVolumeTemplate), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FName TrackActorPrimitiveComponentsWithTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackActorPrimitiveComponentsWithTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackActorPrimitiveComponentsWithTag), value);
		}
	}

	public unsafe FName TrackActorSkeletalMeshComponentsWithTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackActorSkeletalMeshComponentsWithTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackActorSkeletalMeshComponentsWithTag), value);
		}
	}

	public TArray<TEnumAsByte<EObjectTypeQuery>> OverlapFilterInclusiveObjType
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OverlapFilterInclusiveObjType ?? (_OverlapFilterInclusiveObjType = new TArray<TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_OverlapFilterInclusiveObjType, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EObjectTypeQuery>>(OverlapFilterInclusiveObjType, value);
		}
	}

	public TArray<FName> OverlapFilterInclusiveBoneNameExact
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OverlapFilterInclusiveBoneNameExact ?? (_OverlapFilterInclusiveBoneNameExact = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_OverlapFilterInclusiveBoneNameExact, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(OverlapFilterInclusiveBoneNameExact, value);
		}
	}

	public TArray<string> OverlapFilterInclusiveBoneNamePartial
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OverlapFilterInclusiveBoneNamePartial ?? (_OverlapFilterInclusiveBoneNamePartial = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_OverlapFilterInclusiveBoneNamePartial, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(OverlapFilterInclusiveBoneNamePartial, value);
		}
	}

	public TArray<AActor> ExcludeSpecificActorsFromOverlap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ExcludeSpecificActorsFromOverlap ?? (_ExcludeSpecificActorsFromOverlap = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_ExcludeSpecificActorsFromOverlap, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(ExcludeSpecificActorsFromOverlap, value);
		}
	}

	public unsafe bool AutoExcludeLargeOverlappingObjects
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoExcludeLargeOverlappingObjects);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoExcludeLargeOverlappingObjects) = value;
		}
	}

	public TMap<TEnumAsByte<ECollisionChannel>, TEnumAsByte<EObjectTypeQuery>> OverlapFilterInclusiveCollisionType
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OverlapFilterInclusiveCollisionType ?? (_OverlapFilterInclusiveCollisionType = new TMap<TEnumAsByte<ECollisionChannel>, TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_OverlapFilterInclusiveCollisionType, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<ECollisionChannel>, TEnumAsByte<EObjectTypeQuery>>(OverlapFilterInclusiveCollisionType, value);
		}
	}

	public unsafe bool ActivationEventsDebugPrint
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivationEventsDebugPrint);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivationEventsDebugPrint) = value;
		}
	}

	public unsafe bool SimContainerCapacityWarning
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SimContainerCapacityWarning);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SimContainerCapacityWarning) = value;
		}
	}

	public unsafe bool SaveDebugTextToLog
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SaveDebugTextToLog);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SaveDebugTextToLog) = value;
		}
	}

	public unsafe float DebugTextLifeTimeLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugTextLifeTimeLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugTextLifeTimeLength) = value;
		}
	}

	public unsafe UPrimitiveComponent? OverlappingSkeletalMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPrimitiveComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OverlappingSkeletalMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OverlappingSkeletalMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float BrushStrengthTemp2
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BrushStrengthTemp2);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BrushStrengthTemp2) = value;
		}
	}

	public unsafe float InputFeedbackTemp1
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputFeedbackTemp1);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputFeedbackTemp1) = value;
		}
	}

	public unsafe bool DisableAndNotTickBlock
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableAndNotTickBlock);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableAndNotTickBlock) = value;
		}
	}

	public TArray<UPrimitiveComponent> OverlappingComponents
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OverlappingComponents ?? (_OverlappingComponents = new TArray<UPrimitiveComponent>(((UnrealObject)this).NativePtr + __PropertyOffset_OverlappingComponents, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UPrimitiveComponent>(OverlappingComponents, value);
		}
	}

	public TArray<AActor> OverlappingActors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OverlappingActors ?? (_OverlappingActors = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_OverlappingActors, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(OverlappingActors, value);
		}
	}

	public TMap<int, UPrimitiveComponent> SkeletalMesh_TempArray_Pairs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkeletalMesh_TempArray_Pairs ?? (_SkeletalMesh_TempArray_Pairs = new TMap<int, UPrimitiveComponent>(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_TempArray_Pairs, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, UPrimitiveComponent>(SkeletalMesh_TempArray_Pairs, value);
		}
	}

	public TArray<AActor> OverlappingActorsInitial
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OverlappingActorsInitial ?? (_OverlappingActorsInitial = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_OverlappingActorsInitial, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(OverlappingActorsInitial, value);
		}
	}

	public OwnerRePlayEvent OwnerRePlayEvent
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OwnerRePlayEvent ?? (_OwnerRePlayEvent = new OwnerRePlayEvent(((UnrealObject)this).NativePtr + __PropertyOffset_OwnerRePlayEvent, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OwnerRePlayEvent, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public unsafe bool OverrideComponentVariables
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideComponentVariables);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideComponentVariables) = value;
		}
	}

	public unsafe bool AutoConnectToMemoryPool_IF_Found
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoConnectToMemoryPool_IF_Found);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoConnectToMemoryPool_IF_Found) = value;
		}
	}

	public unsafe int OutputFilterMaterialIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutputFilterMaterialIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutputFilterMaterialIndex) = value;
		}
	}

	public unsafe bool ShowLODdebugMessagesOnScreen
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowLODdebugMessagesOnScreen);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowLODdebugMessagesOnScreen) = value;
		}
	}

	public unsafe float GlobalBrushScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalBrushScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalBrushScale) = value;
		}
	}

	public unsafe bool LOD1_ReduceIterations
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LOD1_ReduceIterations);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LOD1_ReduceIterations) = value;
		}
	}

	public unsafe bool LOD2_ReduceSamplingFPS
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LOD2_ReduceSamplingFPS);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LOD2_ReduceSamplingFPS) = value;
		}
	}

	public unsafe bool LOD3_ReduceCollisionAmount
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LOD3_ReduceCollisionAmount);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LOD3_ReduceCollisionAmount) = value;
		}
	}

	public unsafe int MinSamplingFPS
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinSamplingFPS);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinSamplingFPS) = value;
		}
	}

	public unsafe float LOD_FarBound
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LOD_FarBound);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LOD_FarBound) = value;
		}
	}

	public unsafe float LOD_NearBound
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LOD_NearBound);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LOD_NearBound) = value;
		}
	}

	public unsafe int DownscaleCollisionPainterResolution
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DownscaleCollisionPainterResolution);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DownscaleCollisionPainterResolution) = value;
		}
	}

	public unsafe int DownscalePressureResolution
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DownscalePressureResolution);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DownscalePressureResolution) = value;
		}
	}

	public unsafe bool SingleTargetMode
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SingleTargetMode);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SingleTargetMode) = value;
		}
	}

	public unsafe bool InitialActorsProcessed
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialActorsProcessed);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitialActorsProcessed) = value;
		}
	}

	public unsafe bool SKMeshTagged
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SKMeshTagged);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SKMeshTagged) = value;
		}
	}

	public unsafe bool bOnlySelfTraceMesh
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bOnlySelfTraceMesh);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bOnlySelfTraceMesh) = value;
		}
	}

	public unsafe bool bOnlyFirstSkeletal
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bOnlyFirstSkeletal);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bOnlyFirstSkeletal) = value;
		}
	}

	public TArray<USkeletalMeshComponent> tempArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _tempArray ?? (_tempArray = new TArray<USkeletalMeshComponent>(((UnrealObject)this).NativePtr + __PropertyOffset_tempArray, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<USkeletalMeshComponent>(tempArray, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/FluidNinjaLive/NinjaLive.NinjaLive_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public NinjaLive_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public NinjaLive_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void ResetTempArrays()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ResetTempArrays_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void InpTchEvt_Released(ETouchIndex FingerIndex, FVector Location)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__InpTchEvt_Released_FunctionParams* ptr = (__InpTchEvt_Released_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpTchEvt_Released_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->FingerIndex, TEnumAsByte<ETouchIndex>.op_Implicit(FingerIndex));
		Unsafe.Write(&ptr->Location, Location);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpTchEvt_Released_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpTchEvt_Pressed(ETouchIndex FingerIndex, FVector Location)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__InpTchEvt_Pressed_FunctionParams* ptr = (__InpTchEvt_Pressed_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpTchEvt_Pressed_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->FingerIndex, TEnumAsByte<ETouchIndex>.op_Implicit(FingerIndex));
		Unsafe.Write(&ptr->Location, Location);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpTchEvt_Pressed_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_1(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_1_FunctionParams* ptr = (__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_1_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_1_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_1_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_1_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_0(FKey? Key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_0_FunctionParams* ptr = (__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_0_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_0_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->Key), ((UnrealObject)Key).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_0_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__InpActEvt_LeftMouseButton_K2Node_InputKeyEvent_0_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void LiveActivation(FName ParamName, float FadeTimeOfBrush, float FadeTimeOfCanvas)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__LiveActivation_FunctionParams* ptr = (__LiveActivation_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LiveActivation_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->ParamName, ParamName);
		ptr->FadeTimeOfBrush = FadeTimeOfBrush;
		ptr->FadeTimeOfCanvas = FadeTimeOfCanvas;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __LiveActivation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void LiveFluidParams(float BrushSize)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__LiveFluidParams_FunctionParams* ptr = (__LiveFluidParams_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LiveFluidParams_NativeFunctionPtr), (void*)ptr, 1);
		ptr->BrushSize = BrushSize;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __LiveFluidParams_NativeFunctionPtr, (void*)ptr);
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
	public unsafe virtual void RePlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RePlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void BeforeCookForPC()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BeforeCookForPC_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe override void BeforeCookForPC_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BeforeCookForPC_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void BeforeCookForMobile()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BeforeCookForMobile_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe override void BeforeCookForMobile_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BeforeCookForMobile_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void BeginOverlapComponent(UPrimitiveComponent? OverlappedComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, int OtherBodyIndex, bool bFromSweep, in FHitResult? SweepResult)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		__BeginOverlapComponent_FunctionParams* ptr = (__BeginOverlapComponent_FunctionParams*)(((long)stackalloc byte[199] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BeginOverlapComponent_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OverlappedComponent = ((OverlappedComponent != null) ? ((UnrealObject)OverlappedComponent).NativePtr : IntPtr.Zero);
		ptr->OtherActor = ((OtherActor != null) ? ((UnrealObject)OtherActor).NativePtr : IntPtr.Zero);
		ptr->OtherComp = ((OtherComp != null) ? ((UnrealObject)OtherComp).NativePtr : IntPtr.Zero);
		ptr->OtherBodyIndex = OtherBodyIndex;
		ptr->bFromSweep = bFromSweep;
		if ((UnrealScriptStructProxy)(object)SweepResult != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), (nint)(&ptr->SweepResult), ((UnrealObject)SweepResult).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BeginOverlapComponent_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void EndOverlapComponent(UPrimitiveComponent? OverlappedComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, int OtherBodyIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EndOverlapComponent_FunctionParams* ptr = (__EndOverlapComponent_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EndOverlapComponent_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OverlappedComponent = ((OverlappedComponent != null) ? ((UnrealObject)OverlappedComponent).NativePtr : IntPtr.Zero);
		ptr->OtherActor = ((OtherActor != null) ? ((UnrealObject)OtherActor).NativePtr : IntPtr.Zero);
		ptr->OtherComp = ((OtherComp != null) ? ((UnrealObject)OtherComp).NativePtr : IntPtr.Zero);
		ptr->OtherBodyIndex = OtherBodyIndex;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EndOverlapComponent_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveActorEndOverlap(AActor? OtherActor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveActorEndOverlap_FunctionParams* ptr = (__ReceiveActorEndOverlap_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveActorEndOverlap_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OtherActor = ((OtherActor != null) ? ((UnrealObject)OtherActor).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveActorEndOverlap_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveActorEndOverlap_Implementation(AActor? OtherActor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveActorEndOverlap_FunctionParams* ptr = (__ReceiveActorEndOverlap_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveActorEndOverlap_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OtherActor = ((OtherActor != null) ? ((UnrealObject)OtherActor).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveActorEndOverlap_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveActorBeginOverlap(AActor? OtherActor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveActorBeginOverlap_FunctionParams* ptr = (__ReceiveActorBeginOverlap_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveActorBeginOverlap_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OtherActor = ((OtherActor != null) ? ((UnrealObject)OtherActor).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveActorBeginOverlap_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveActorBeginOverlap_Implementation(AActor? OtherActor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveActorBeginOverlap_FunctionParams* ptr = (__ReceiveActorBeginOverlap_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveActorBeginOverlap_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OtherActor = ((OtherActor != null) ? ((UnrealObject)OtherActor).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveActorBeginOverlap_NativeFunctionPtr, (void*)ptr);
	}

	protected NinjaLive_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
