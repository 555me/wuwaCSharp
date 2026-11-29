using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroGridLevelActor")]
[UnrealStructLayout(1240, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1240)]
public class AKuroGridLevelActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroGridLevelActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_WorldAsset;

	internal static int __PropertyOffset_GridSize;

	internal static int __PropertyOffset_OccupiedGrid;

	internal static int __PropertyOffset_OccupiedCoords;

	internal static int __PropertyOffset_OccupiedDegree;

	public TSoftObjectPtr<UWorld> WorldAsset
	{
		get
		{
			return new TSoftObjectPtr<UWorld>(NativePtr + __PropertyOffset_WorldAsset, this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_WorldAsset, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public unsafe FKuroBuildingGridCellVector GridSize
	{
		get
		{
			return *(FKuroBuildingGridCellVector*)(NativePtr + __PropertyOffset_GridSize);
		}
		set
		{
			*(FKuroBuildingGridCellVector*)(NativePtr + __PropertyOffset_GridSize) = value;
		}
	}

	public unsafe TWeakObjectPtr<AKuroBuildingGrid> OccupiedGrid
	{
		get
		{
			return *(TWeakObjectPtr<AKuroBuildingGrid>*)(NativePtr + __PropertyOffset_OccupiedGrid);
		}
		set
		{
			*(TWeakObjectPtr<AKuroBuildingGrid>*)(NativePtr + __PropertyOffset_OccupiedGrid) = value;
		}
	}

	public unsafe FKuroBuildingGridCellVector OccupiedCoords
	{
		get
		{
			return *(FKuroBuildingGridCellVector*)(NativePtr + __PropertyOffset_OccupiedCoords);
		}
		set
		{
			*(FKuroBuildingGridCellVector*)(NativePtr + __PropertyOffset_OccupiedCoords) = value;
		}
	}

	public unsafe float OccupiedDegree
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OccupiedDegree);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OccupiedDegree) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroGridLevelActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroGridLevelActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool SetState(FName StateName, float InPlayRate = 1f)
	{
		return __SetState_Internal(NativePtr, StateName, InPlayRate);
	}

	public bool SetLayerState(FName LayerName, FName StateName, float InPlayRate = 1f)
	{
		return __SetLayerState_Internal(NativePtr, LayerName, StateName, InPlayRate);
	}

	public void SetDirection(FVector Direction)
	{
		__SetDirection_Internal(NativePtr, Direction);
	}

	public virtual void OnLevelShown()
	{
		__OnLevelShown_Internal(NativePtr);
	}

	protected virtual void OnLevelShown_Implementation()
	{
		__OnLevelShown_Implementation_Internal(NativePtr);
	}

	public void OnLevelLoaded()
	{
		__OnLevelLoaded_Internal(NativePtr);
	}

	public bool IsLevelShown()
	{
		return __IsLevelShown_Internal(NativePtr);
	}

	public bool IsLevelLoaded()
	{
		return __IsLevelLoaded_Internal(NativePtr);
	}

	public void Initialize(TSoftObjectPtr<UWorld> InWorldAsset, in FKuroBuildingGridCellVector InGridSize)
	{
		__Initialize_Internal(NativePtr, (InWorldAsset ?? new TSoftObjectPtr<UWorld>()).NativePtr, in InGridSize);
	}

	public FName GetLayerState(FName LayerName)
	{
		return __GetLayerState_Internal(NativePtr, LayerName);
	}

	public FName GetCurrentState()
	{
		return __GetCurrentState_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetState_Internal(nint @this, FName StateName, float InPlayRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetLayerState_Internal(nint @this, FName LayerName, FName StateName, float InPlayRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDirection_Internal(nint @this, FVector Direction);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnLevelShown_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnLevelShown_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnLevelLoaded_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLevelShown_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLevelLoaded_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Initialize_Internal(nint @this, nint InWorldAsset, in FKuroBuildingGridCellVector InGridSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetLayerState_Internal(nint @this, FName LayerName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetCurrentState_Internal(nint @this);

	static AKuroGridLevelActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroGridLevelActor");
	}

	protected AKuroGridLevelActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
