#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.World")]
[UnrealStructLayout(2608, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2608)]
public class UWorld : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.World";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PersistentLevel;

	internal static int __PropertyOffset_ExtraReferencedObjects;

	private TArray<UObject>? _ExtraReferencedObjects;

	internal static int __PropertyOffset_PerModuleDataObjects;

	private TArray<UObject>? _PerModuleDataObjects;

	internal static int __PropertyOffset_StreamingLevels;

	private TArray<ULevelStreaming>? _StreamingLevels;

	internal static int __PropertyOffset_StreamingLevelsPrefix;

	internal static int __PropertyOffset_CurrentLevelPendingVisibility;

	internal static int __PropertyOffset_CurrentLevelPendingInvisibility;

	internal static int __PropertyOffset_bAreConstraintsDirty;

	internal static byte __PropertyMask_bAreConstraintsDirty;

	internal static int __PropertyOffset_NavigationSystem;

	internal static int __PropertyOffset_StreamingDungeonNavSystem;

	internal static int __PropertyOffset_RoadNetNavigationSystem;

	internal static int __PropertyOffset_AuthorityGameMode;

	internal static int __PropertyOffset_Levels;

	private TArray<ULevel>? _Levels;

	internal static int __PropertyOffset_OwningGameInstance;

	internal static int __PropertyOffset_CanvasForRenderingToTarget;

	internal static int __PropertyOffset_CanvasForDrawMaterialToRenderTarget;

	internal static int __PropertyOffset_ComponentsThatNeedPreEndOfFrameSync;

	private TSet<UActorComponent>? _ComponentsThatNeedPreEndOfFrameSync;

	internal static int __PropertyOffset_ComponentsThatNeedEndOfFrameUpdate;

	private TArray<UActorComponent>? _ComponentsThatNeedEndOfFrameUpdate;

	internal static int __PropertyOffset_ComponentsThatNeedEndOfFrameUpdate_OnGameThread;

	private TArray<UActorComponent>? _ComponentsThatNeedEndOfFrameUpdate_OnGameThread;

	public unsafe ULevel? PersistentLevel
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULevel>((void**)(NativePtr + __PropertyOffset_PersistentLevel));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PersistentLevel), value);
		}
	}

	public TArray<UObject> ExtraReferencedObjects
	{
		get
		{
			FastCheckIsValid();
			return _ExtraReferencedObjects ?? (_ExtraReferencedObjects = new TArray<UObject>(NativePtr + __PropertyOffset_ExtraReferencedObjects, this));
		}
		set
		{
			ExtraReferencedObjects.CopyAssign(value);
		}
	}

	public TArray<UObject> PerModuleDataObjects
	{
		get
		{
			FastCheckIsValid();
			return _PerModuleDataObjects ?? (_PerModuleDataObjects = new TArray<UObject>(NativePtr + __PropertyOffset_PerModuleDataObjects, this));
		}
		set
		{
			PerModuleDataObjects.CopyAssign(value);
		}
	}

	public TArray<ULevelStreaming> StreamingLevels
	{
		get
		{
			FastCheckIsValid();
			return _StreamingLevels ?? (_StreamingLevels = new TArray<ULevelStreaming>(NativePtr + __PropertyOffset_StreamingLevels, this));
		}
		set
		{
			StreamingLevels.CopyAssign(value);
		}
	}

	public unsafe string StreamingLevelsPrefix
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_StreamingLevelsPrefix));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_StreamingLevelsPrefix), value);
		}
	}

	public unsafe ULevel? CurrentLevelPendingVisibility
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULevel>((void**)(NativePtr + __PropertyOffset_CurrentLevelPendingVisibility));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CurrentLevelPendingVisibility), value);
		}
	}

	public unsafe ULevel? CurrentLevelPendingInvisibility
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULevel>((void**)(NativePtr + __PropertyOffset_CurrentLevelPendingInvisibility));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CurrentLevelPendingInvisibility), value);
		}
	}

	public unsafe bool bAreConstraintsDirty
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAreConstraintsDirty) & __PropertyMask_bAreConstraintsDirty) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAreConstraintsDirty) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAreConstraintsDirty) & ~__PropertyMask_bAreConstraintsDirty) | (value ? __PropertyMask_bAreConstraintsDirty : 0));
		}
	}

	public unsafe UNavigationSystemBase? NavigationSystem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNavigationSystemBase>((void**)(NativePtr + __PropertyOffset_NavigationSystem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NavigationSystem), value);
		}
	}

	public unsafe UNavigationSystemBase? StreamingDungeonNavSystem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNavigationSystemBase>((void**)(NativePtr + __PropertyOffset_StreamingDungeonNavSystem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StreamingDungeonNavSystem), value);
		}
	}

	public unsafe URoadNetNavigationSystemBase? RoadNetNavigationSystem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<URoadNetNavigationSystemBase>((void**)(NativePtr + __PropertyOffset_RoadNetNavigationSystem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RoadNetNavigationSystem), value);
		}
	}

	public unsafe AGameModeBase? AuthorityGameMode
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AGameModeBase>((void**)(NativePtr + __PropertyOffset_AuthorityGameMode));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AuthorityGameMode), value);
		}
	}

	public TArray<ULevel> Levels
	{
		get
		{
			FastCheckIsValid();
			return _Levels ?? (_Levels = new TArray<ULevel>(NativePtr + __PropertyOffset_Levels, this));
		}
		set
		{
			Levels.CopyAssign(value);
		}
	}

	public unsafe UGameInstance? OwningGameInstance
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UGameInstance>((void**)(NativePtr + __PropertyOffset_OwningGameInstance));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OwningGameInstance), value);
		}
	}

	public unsafe UCanvas? CanvasForRenderingToTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCanvas>((void**)(NativePtr + __PropertyOffset_CanvasForRenderingToTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CanvasForRenderingToTarget), value);
		}
	}

	public unsafe UCanvas? CanvasForDrawMaterialToRenderTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCanvas>((void**)(NativePtr + __PropertyOffset_CanvasForDrawMaterialToRenderTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CanvasForDrawMaterialToRenderTarget), value);
		}
	}

	public TSet<UActorComponent> ComponentsThatNeedPreEndOfFrameSync
	{
		get
		{
			FastCheckIsValid();
			return _ComponentsThatNeedPreEndOfFrameSync ?? (_ComponentsThatNeedPreEndOfFrameSync = new TSet<UActorComponent>(NativePtr + __PropertyOffset_ComponentsThatNeedPreEndOfFrameSync, this));
		}
		set
		{
			ComponentsThatNeedPreEndOfFrameSync.CopyAssign(value);
		}
	}

	public TArray<UActorComponent> ComponentsThatNeedEndOfFrameUpdate
	{
		get
		{
			FastCheckIsValid();
			return _ComponentsThatNeedEndOfFrameUpdate ?? (_ComponentsThatNeedEndOfFrameUpdate = new TArray<UActorComponent>(NativePtr + __PropertyOffset_ComponentsThatNeedEndOfFrameUpdate, this));
		}
		set
		{
			ComponentsThatNeedEndOfFrameUpdate.CopyAssign(value);
		}
	}

	public TArray<UActorComponent> ComponentsThatNeedEndOfFrameUpdate_OnGameThread
	{
		get
		{
			FastCheckIsValid();
			return _ComponentsThatNeedEndOfFrameUpdate_OnGameThread ?? (_ComponentsThatNeedEndOfFrameUpdate_OnGameThread = new TArray<UActorComponent>(NativePtr + __PropertyOffset_ComponentsThatNeedEndOfFrameUpdate_OnGameThread, this));
		}
		set
		{
			ComponentsThatNeedEndOfFrameUpdate_OnGameThread.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UWorld()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UWorld(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetSeamlessTravelMidpointPause(bool bNowPaused)
	{
		__SetSeamlessTravelMidpointPause_Internal(NativePtr, bNowPaused);
	}

	public void ResetAllTimeSeconds(float Seconds)
	{
		__ResetAllTimeSeconds_Internal(NativePtr, Seconds);
	}

	public AWorldSettings? K2_GetWorldSettings()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AWorldSettings>(__K2_GetWorldSettings_Internal(NativePtr));
	}

	public void HandleTimelineScrubbed()
	{
		__HandleTimelineScrubbed_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSeamlessTravelMidpointPause_Internal(nint @this, bool bNowPaused);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetAllTimeSeconds_Internal(nint @this, float Seconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __K2_GetWorldSettings_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleTimelineScrubbed_Internal(nint @this);

	static UWorld()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.World");
	}

	protected UWorld(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
