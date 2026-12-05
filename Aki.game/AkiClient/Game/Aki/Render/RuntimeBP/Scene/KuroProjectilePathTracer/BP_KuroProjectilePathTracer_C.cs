using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.KuroProjectilePathTracer;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/KuroProjectilePathTracer/BP_KuroProjectilePathTracer.BP_KuroProjectilePathTracer_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_KuroProjectilePathTracer_C : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 328)]
	protected ref struct __SetPredictProjectileInfo_FunctionParams
	{
		[FieldOffset(0)]
		public bool ReturnValue;

		[FieldOffset(8)]
		public byte OutPathPosition;

		[FieldOffset(24)]
		public FVector OutLastTraceDestination;

		[FieldOffset(36)]
		public byte OutHit;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetVisible_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsVisible;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/KuroProjectilePathTracer/BP_KuroProjectilePathTracer.BP_KuroProjectilePathTracer_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Decal;

	internal static int __PropertyOffset_Spline;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_Visible;

	internal static int __PropertyOffset_DistanceRecordMesh;

	internal static int __PropertyOffset_DisplayDistancePerRecord;

	internal static int __PropertyOffset_MaxPlaceCount;

	internal static int __PropertyOffset_RecordDeltaAngle;

	internal static int __PropertyOffset_AnimationDelta;

	internal static int __PropertyOffset_AnimationSpeed;

	internal static int __PropertyOffset_CachedPathPositions;

	private TArray<FVector>? _CachedPathPositions;

	internal static int __PropertyOffset_CachedLastTraceDestination;

	internal static int __PropertyOffset_CachedReturnValue;

	internal static int __PropertyOffset_CachedImpactPoint;

	internal static int __PropertyOffset_CachedImpactNormal;

	internal static int __PropertyOffset_CachedEnable;

	internal static int __PropertyOffset_TargetDeltaAngle;

	internal static int __PropertyOffset_TargetSize;

	internal static int __PropertyOffset_TargetThreshold;

	internal static int __PropertyOffset_RecordSize;

	internal static int __PropertyOffset_UseTargetDecal;

	internal static int __PropertyOffset_TargetDecalMat;

	private static nint __UpdateDataAsset_NativeFunctionPtr;

	private static nint __SetPredictProjectileInfo_NativeFunctionPtr;

	private static nint __UpdateDisplay_NativeFunctionPtr;

	private static nint __ClearCache_NativeFunctionPtr;

	private static nint __SetVisible_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	public unsafe UDecalComponent? Decal
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDecalComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Decal));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Decal), (IUnrealUObject)(object)value);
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

	public unsafe bool Visible
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Visible);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Visible) = value;
		}
	}

	public unsafe UStaticMesh? DistanceRecordMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceRecordMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceRecordMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float DisplayDistancePerRecord
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisplayDistancePerRecord);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisplayDistancePerRecord) = value;
		}
	}

	public unsafe int MaxPlaceCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxPlaceCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxPlaceCount) = value;
		}
	}

	public unsafe float RecordDeltaAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RecordDeltaAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RecordDeltaAngle) = value;
		}
	}

	public unsafe float AnimationDelta
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimationDelta);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimationDelta) = value;
		}
	}

	public unsafe float AnimationSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimationSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimationSpeed) = value;
		}
	}

	public TArray<FVector> CachedPathPositions
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CachedPathPositions ?? (_CachedPathPositions = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_CachedPathPositions, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector>(CachedPathPositions, value);
		}
	}

	public unsafe FVector CachedLastTraceDestination
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedLastTraceDestination));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedLastTraceDestination), value);
		}
	}

	public unsafe bool CachedReturnValue
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedReturnValue);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedReturnValue) = value;
		}
	}

	public unsafe FVector CachedImpactPoint
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedImpactPoint));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedImpactPoint), value);
		}
	}

	public unsafe FVector CachedImpactNormal
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedImpactNormal));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedImpactNormal), value);
		}
	}

	public unsafe bool CachedEnable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedEnable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedEnable) = value;
		}
	}

	public unsafe float TargetDeltaAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetDeltaAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetDeltaAngle) = value;
		}
	}

	public unsafe float TargetSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetSize) = value;
		}
	}

	public unsafe float TargetThreshold
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetThreshold);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetThreshold) = value;
		}
	}

	public unsafe float RecordSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RecordSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RecordSize) = value;
		}
	}

	public unsafe bool UseTargetDecal
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseTargetDecal);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseTargetDecal) = value;
		}
	}

	public unsafe UMaterialInstance? TargetDecalMat
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetDecalMat));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetDecalMat), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Scene/KuroProjectilePathTracer/BP_KuroProjectilePathTracer.BP_KuroProjectilePathTracer_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_KuroProjectilePathTracer_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_KuroProjectilePathTracer_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateDataAsset()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateDataAsset_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPredictProjectileInfo(bool ReturnValue, ref TArray<FVector>? OutPathPosition, FVector OutLastTraceDestination, FHitResult? OutHit)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		__SetPredictProjectileInfo_FunctionParams* ptr = (__SetPredictProjectileInfo_FunctionParams*)(((long)stackalloc byte[343] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPredictProjectileInfo_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ReturnValue = ReturnValue;
		TArray<FVector>? obj = OutPathPosition;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FVector>(obj, (nint)(&ptr->OutPathPosition));
		}
		Unsafe.Write(&ptr->OutLastTraceDestination, OutLastTraceDestination);
		if ((UnrealScriptStructProxy)(object)OutHit != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), (nint)(&ptr->OutHit), ((UnrealObject)OutHit).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPredictProjectileInfo_NativeFunctionPtr, (void*)ptr);
		TArray<FVector>? obj2 = OutPathPosition;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->OutPathPosition));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPredictProjectileInfo_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateDisplay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateDisplay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearCache()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearCache_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetVisible(bool IsVisible)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetVisible_FunctionParams* ptr = (__SetVisible_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetVisible_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsVisible = IsVisible;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetVisible_NativeFunctionPtr, (void*)ptr);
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

	protected BP_KuroProjectilePathTracer_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
