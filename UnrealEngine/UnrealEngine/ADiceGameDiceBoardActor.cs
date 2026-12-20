#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMagicDice.DiceGameDiceBoardActor")]
[UnrealStructLayout(1712, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1712)]
public class ADiceGameDiceBoardActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMagicDice.DiceGameDiceBoardActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnDieClicked;

	private FDiceGameDieClicked? _OnDieClicked;

	internal static int __PropertyOffset_OnDieDetailsRequested;

	private FDiceGameDieClicked? _OnDieDetailsRequested;

	internal static int __PropertyOffset_OnDiePressProgress;

	private FDiceGameDiePressProgress? _OnDiePressProgress;

	internal static int __PropertyOffset_BoardRoot;

	internal static int __PropertyOffset_DiceMesh;

	internal static int __PropertyOffset_MeshBaseScale;

	internal static int __PropertyOffset_LoadedDiceBlueprintClasses;

	private TMap<string, UClass>? _LoadedDiceBlueprintClasses;

	public FDiceGameDieClicked OnDieClicked
	{
		get
		{
			FastCheckIsValid();
			return _OnDieClicked ?? (_OnDieClicked = new FDiceGameDieClicked(NativePtr + __PropertyOffset_OnDieClicked, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnDieClicked, value?.NativePtr ?? 0);
		}
	}

	public FDiceGameDieClicked OnDieDetailsRequested
	{
		get
		{
			FastCheckIsValid();
			return _OnDieDetailsRequested ?? (_OnDieDetailsRequested = new FDiceGameDieClicked(NativePtr + __PropertyOffset_OnDieDetailsRequested, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnDieDetailsRequested, value?.NativePtr ?? 0);
		}
	}

	public FDiceGameDiePressProgress OnDiePressProgress
	{
		get
		{
			FastCheckIsValid();
			return _OnDiePressProgress ?? (_OnDiePressProgress = new FDiceGameDiePressProgress(NativePtr + __PropertyOffset_OnDiePressProgress, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnDiePressProgress, value?.NativePtr ?? 0);
		}
	}

	public unsafe USceneComponent? BoardRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_BoardRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BoardRoot), value);
		}
	}

	public unsafe USkeletalMesh? DiceMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(NativePtr + __PropertyOffset_DiceMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DiceMesh), value);
		}
	}

	public unsafe FVector MeshBaseScale
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_MeshBaseScale);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_MeshBaseScale) = value;
		}
	}

	public TMap<string, UClass> LoadedDiceBlueprintClasses
	{
		get
		{
			FastCheckIsValid();
			return _LoadedDiceBlueprintClasses ?? (_LoadedDiceBlueprintClasses = new TMap<string, UClass>(NativePtr + __PropertyOffset_LoadedDiceBlueprintClasses, this));
		}
		set
		{
			LoadedDiceBlueprintClasses.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ADiceGameDiceBoardActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ADiceGameDiceBoardActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool WasMeshResourceLoaded()
	{
		return __WasMeshResourceLoaded_Internal(NativePtr);
	}

	public unsafe bool TryHitDieAtScreenPosition(FVector2D ScreenPosition, ref long OutIncId)
	{
		fixed (long* ptr = &OutIncId)
		{
			void* ptr2 = ptr;
			return __TryHitDieAtScreenPosition_Internal(NativePtr, ScreenPosition, ref OutIncId);
		}
	}

	public bool StartPlayerDiceVisibility(int PlayerIndex, bool bVisible, float Duration, in FKuroCurveFloat? Curve)
	{
		return __StartPlayerDiceVisibility_Internal(NativePtr, PlayerIndex, bVisible, Duration, (Curve ?? new FKuroCurveFloat()).NativePtr);
	}

	public void SetMeshBaseScale(FVector InMeshBaseScale)
	{
		__SetMeshBaseScale_Internal(NativePtr, InMeshBaseScale);
	}

	public bool SetDieSelected(long IncId, bool bSelected)
	{
		return __SetDieSelected_Internal(NativePtr, IncId, bSelected);
	}

	public void SetDiceMesh(USkeletalMesh? InDiceMesh)
	{
		__SetDiceMesh_Internal(NativePtr, InDiceMesh?.NativePtr ?? IntPtr.Zero);
	}

	public void RebuildDiceEntities(in TArray<FDiceGameBoardDieInfo>? DiceInfos)
	{
		__RebuildDiceEntities_Internal(NativePtr, (DiceInfos ?? new TArray<FDiceGameBoardDieInfo>()).NativePtr);
	}

	public bool IsPlayerDiceVisibilityFinished(int PlayerIndex)
	{
		return __IsPlayerDiceVisibilityFinished_Internal(NativePtr, PlayerIndex);
	}

	public int GetDieCount()
	{
		return __GetDieCount_Internal(NativePtr);
	}

	public USkeletalMeshComponent? GetDieComponent(long IncId)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__GetDieComponent_Internal(NativePtr, IncId));
	}

	public unsafe bool FindDieGlobalIndex(long IncId, ref int OutGlobalIndex)
	{
		fixed (int* ptr = &OutGlobalIndex)
		{
			void* ptr2 = ptr;
			return __FindDieGlobalIndex_Internal(NativePtr, IncId, ref OutGlobalIndex);
		}
	}

	public void ApplyFlowTransforms(in TArray<FTransform>? ManagerLocalTransforms)
	{
		__ApplyFlowTransforms_Internal(NativePtr, (ManagerLocalTransforms ?? new TArray<FTransform>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __WasMeshResourceLoaded_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TryHitDieAtScreenPosition_Internal(nint @this, FVector2D ScreenPosition, ref long OutIncId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartPlayerDiceVisibility_Internal(nint @this, int PlayerIndex, bool bVisible, float Duration, nint Curve);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMeshBaseScale_Internal(nint @this, FVector InMeshBaseScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetDieSelected_Internal(nint @this, long IncId, bool bSelected);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDiceMesh_Internal(nint @this, nint InDiceMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RebuildDiceEntities_Internal(nint @this, nint DiceInfos);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPlayerDiceVisibilityFinished_Internal(nint @this, int PlayerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetDieCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDieComponent_Internal(nint @this, long IncId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __FindDieGlobalIndex_Internal(nint @this, long IncId, ref int OutGlobalIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyFlowTransforms_Internal(nint @this, nint ManagerLocalTransforms);

	static ADiceGameDiceBoardActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMagicDice.DiceGameDiceBoardActor");
	}

	protected ADiceGameDiceBoardActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
