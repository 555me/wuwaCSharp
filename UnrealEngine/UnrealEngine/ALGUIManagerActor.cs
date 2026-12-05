#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIManagerActor")]
[UnrealStructLayout(1984, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1984)]
public class ALGUIManagerActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIManagerActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AllUIItem;

	private TArray<TWeakObjectPtr<UUIItem>>? _AllUIItem;

	internal static int __PropertyOffset_AllCanvas;

	private TArray<ULGUICanvas>? _AllCanvas;

	internal static int __PropertyOffset_PostTickCanvas;

	private TArray<ULGUICanvas>? _PostTickCanvas;

	internal static int __PropertyOffset_raycasterArray;

	private TArray<ULGUIBaseRaycaster>? _raycasterArray;

	internal static int __PropertyOffset_currentInputModule;

	internal static int __PropertyOffset_allSelectableArray;

	private TArray<UUISelectableComponent>? _allSelectableArray;

	internal static int __PropertyOffset_SequencerManager;

	internal static int __PropertyOffset_DynamicSpriteAtlasMgr;

	internal static int __PropertyOffset_AllRaycastTarget;

	private TArray<TWeakObjectPtr<UUIItem>>? _AllRaycastTarget;

	internal static int __PropertyOffset_LGUIBehavioursForUpdate;

	private TArray<TWeakObjectPtr<ULGUIBehaviour>>? _LGUIBehavioursForUpdate;

	internal static int __PropertyOffset_LGUIBehavioursUpdateAfterGeometryUp;

	private TArray<TWeakObjectPtr<ULGUIBehaviour>>? _LGUIBehavioursUpdateAfterGeometryUp;

	internal static int __PropertyOffset_allUINiagara;

	private TArray<UUINiagara>? _allUINiagara;

	internal static int __PropertyOffset_ScreenRootPtr;

	internal static int __PropertyOffset_DebugRootLayer;

	internal static int __PropertyOffset_DirtyHierarchyRootSet;

	private TSet<UUIItem>? _DirtyHierarchyRootSet;

	internal static int __PropertyOffset_AutoLayoutRebuildList_ParentFirst;

	private TArray<UUILayoutBase>? _AutoLayoutRebuildList_ParentFirst;

	internal static int __PropertyOffset_AutoLayoutRebuildList_ChildrenFirst;

	private TArray<UUILayoutBase>? _AutoLayoutRebuildList_ChildrenFirst;

	internal static int __PropertyOffset_AutoLayoutPostRebuildList;

	private TSet<UUILayoutBase>? _AutoLayoutPostRebuildList;

	internal static int __PropertyOffset_AutoLayoutPostHasRebuildThisFrame;

	private TSet<UUILayoutBase>? _AutoLayoutPostHasRebuildThisFrame;

	internal static int __PropertyOffset_InternalHierarchyDirtyCanvases;

	private TArray<ULGUICanvas>? _InternalHierarchyDirtyCanvases;

	internal static int __PropertyOffset_DirtyRootCanvasSet;

	private TSet<ULGUICanvas>? _DirtyRootCanvasSet;

	public TArray<TWeakObjectPtr<UUIItem>> AllUIItem
	{
		get
		{
			FastCheckIsValid();
			return _AllUIItem ?? (_AllUIItem = new TArray<TWeakObjectPtr<UUIItem>>(NativePtr + __PropertyOffset_AllUIItem, this));
		}
		set
		{
			AllUIItem.CopyAssign(value);
		}
	}

	public TArray<ULGUICanvas> AllCanvas
	{
		get
		{
			FastCheckIsValid();
			return _AllCanvas ?? (_AllCanvas = new TArray<ULGUICanvas>(NativePtr + __PropertyOffset_AllCanvas, this));
		}
		set
		{
			AllCanvas.CopyAssign(value);
		}
	}

	public TArray<ULGUICanvas> PostTickCanvas
	{
		get
		{
			FastCheckIsValid();
			return _PostTickCanvas ?? (_PostTickCanvas = new TArray<ULGUICanvas>(NativePtr + __PropertyOffset_PostTickCanvas, this));
		}
		set
		{
			PostTickCanvas.CopyAssign(value);
		}
	}

	public TArray<ULGUIBaseRaycaster> raycasterArray
	{
		get
		{
			FastCheckIsValid();
			return _raycasterArray ?? (_raycasterArray = new TArray<ULGUIBaseRaycaster>(NativePtr + __PropertyOffset_raycasterArray, this));
		}
		set
		{
			raycasterArray.CopyAssign(value);
		}
	}

	public unsafe ULGUIBaseInputModule? currentInputModule
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUIBaseInputModule>((void**)(NativePtr + __PropertyOffset_currentInputModule));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_currentInputModule), value);
		}
	}

	public TArray<UUISelectableComponent> allSelectableArray
	{
		get
		{
			FastCheckIsValid();
			return _allSelectableArray ?? (_allSelectableArray = new TArray<UUISelectableComponent>(NativePtr + __PropertyOffset_allSelectableArray, this));
		}
		set
		{
			allSelectableArray.CopyAssign(value);
		}
	}

	public unsafe USequencerManager? SequencerManager
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USequencerManager>((void**)(NativePtr + __PropertyOffset_SequencerManager));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SequencerManager), value);
		}
	}

	public unsafe UUIDynamicSpriteAtlasMgr? DynamicSpriteAtlasMgr
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUIDynamicSpriteAtlasMgr>((void**)(NativePtr + __PropertyOffset_DynamicSpriteAtlasMgr));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DynamicSpriteAtlasMgr), value);
		}
	}

	public TArray<TWeakObjectPtr<UUIItem>> AllRaycastTarget
	{
		get
		{
			FastCheckIsValid();
			return _AllRaycastTarget ?? (_AllRaycastTarget = new TArray<TWeakObjectPtr<UUIItem>>(NativePtr + __PropertyOffset_AllRaycastTarget, this));
		}
		set
		{
			AllRaycastTarget.CopyAssign(value);
		}
	}

	public TArray<TWeakObjectPtr<ULGUIBehaviour>> LGUIBehavioursForUpdate
	{
		get
		{
			FastCheckIsValid();
			return _LGUIBehavioursForUpdate ?? (_LGUIBehavioursForUpdate = new TArray<TWeakObjectPtr<ULGUIBehaviour>>(NativePtr + __PropertyOffset_LGUIBehavioursForUpdate, this));
		}
		set
		{
			LGUIBehavioursForUpdate.CopyAssign(value);
		}
	}

	public TArray<TWeakObjectPtr<ULGUIBehaviour>> LGUIBehavioursUpdateAfterGeometryUp
	{
		get
		{
			FastCheckIsValid();
			return _LGUIBehavioursUpdateAfterGeometryUp ?? (_LGUIBehavioursUpdateAfterGeometryUp = new TArray<TWeakObjectPtr<ULGUIBehaviour>>(NativePtr + __PropertyOffset_LGUIBehavioursUpdateAfterGeometryUp, this));
		}
		set
		{
			LGUIBehavioursUpdateAfterGeometryUp.CopyAssign(value);
		}
	}

	public TArray<UUINiagara> allUINiagara
	{
		get
		{
			FastCheckIsValid();
			return _allUINiagara ?? (_allUINiagara = new TArray<UUINiagara>(NativePtr + __PropertyOffset_allUINiagara, this));
		}
		set
		{
			allUINiagara.CopyAssign(value);
		}
	}

	public unsafe TWeakObjectPtr<ULGUICanvas> ScreenRootPtr
	{
		get
		{
			return *(TWeakObjectPtr<ULGUICanvas>*)(NativePtr + __PropertyOffset_ScreenRootPtr);
		}
		set
		{
			*(TWeakObjectPtr<ULGUICanvas>*)(NativePtr + __PropertyOffset_ScreenRootPtr) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUIItem> DebugRootLayer
	{
		get
		{
			return *(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_DebugRootLayer);
		}
		set
		{
			*(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_DebugRootLayer) = value;
		}
	}

	public TSet<UUIItem> DirtyHierarchyRootSet
	{
		get
		{
			FastCheckIsValid();
			return _DirtyHierarchyRootSet ?? (_DirtyHierarchyRootSet = new TSet<UUIItem>(NativePtr + __PropertyOffset_DirtyHierarchyRootSet, this));
		}
		set
		{
			DirtyHierarchyRootSet.CopyAssign(value);
		}
	}

	public TArray<UUILayoutBase> AutoLayoutRebuildList_ParentFirst
	{
		get
		{
			FastCheckIsValid();
			return _AutoLayoutRebuildList_ParentFirst ?? (_AutoLayoutRebuildList_ParentFirst = new TArray<UUILayoutBase>(NativePtr + __PropertyOffset_AutoLayoutRebuildList_ParentFirst, this));
		}
		set
		{
			AutoLayoutRebuildList_ParentFirst.CopyAssign(value);
		}
	}

	public TArray<UUILayoutBase> AutoLayoutRebuildList_ChildrenFirst
	{
		get
		{
			FastCheckIsValid();
			return _AutoLayoutRebuildList_ChildrenFirst ?? (_AutoLayoutRebuildList_ChildrenFirst = new TArray<UUILayoutBase>(NativePtr + __PropertyOffset_AutoLayoutRebuildList_ChildrenFirst, this));
		}
		set
		{
			AutoLayoutRebuildList_ChildrenFirst.CopyAssign(value);
		}
	}

	public TSet<UUILayoutBase> AutoLayoutPostRebuildList
	{
		get
		{
			FastCheckIsValid();
			return _AutoLayoutPostRebuildList ?? (_AutoLayoutPostRebuildList = new TSet<UUILayoutBase>(NativePtr + __PropertyOffset_AutoLayoutPostRebuildList, this));
		}
		set
		{
			AutoLayoutPostRebuildList.CopyAssign(value);
		}
	}

	public TSet<UUILayoutBase> AutoLayoutPostHasRebuildThisFrame
	{
		get
		{
			FastCheckIsValid();
			return _AutoLayoutPostHasRebuildThisFrame ?? (_AutoLayoutPostHasRebuildThisFrame = new TSet<UUILayoutBase>(NativePtr + __PropertyOffset_AutoLayoutPostHasRebuildThisFrame, this));
		}
		set
		{
			AutoLayoutPostHasRebuildThisFrame.CopyAssign(value);
		}
	}

	public TArray<ULGUICanvas> InternalHierarchyDirtyCanvases
	{
		get
		{
			FastCheckIsValid();
			return _InternalHierarchyDirtyCanvases ?? (_InternalHierarchyDirtyCanvases = new TArray<ULGUICanvas>(NativePtr + __PropertyOffset_InternalHierarchyDirtyCanvases, this));
		}
		set
		{
			InternalHierarchyDirtyCanvases.CopyAssign(value);
		}
	}

	public TSet<ULGUICanvas> DirtyRootCanvasSet
	{
		get
		{
			FastCheckIsValid();
			return _DirtyRootCanvasSet ?? (_DirtyRootCanvasSet = new TSet<ULGUICanvas>(NativePtr + __PropertyOffset_DirtyRootCanvasSet, this));
		}
		set
		{
			DirtyRootCanvasSet.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ALGUIManagerActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ALGUIManagerActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void SetGlobalPlayRate(UObject? WorldContext, float PlayRate)
	{
		__SetGlobalPlayRate_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, PlayRate);
	}

	public static void SetDebugRootLayer(UObject? WorldContextObj, UUIItem? LayerItem)
	{
		__SetDebugRootLayer_Internal(WorldContextObj?.NativePtr ?? IntPtr.Zero, LayerItem?.NativePtr ?? IntPtr.Zero);
	}

	public static USequencerManager? GetSequencerManager(UObject? WorldContext)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USequencerManager>(__GetSequencerManager_Internal(WorldContext?.NativePtr ?? IntPtr.Zero));
	}

	public static int GetGlobalUiBlurIndex(UObject? WorldContextObject)
	{
		return __GetGlobalUiBlurIndex_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static UUIDynamicSpriteAtlasMgr? GetDynamicSpriteAtlasMgr(UObject? WorldContextObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIDynamicSpriteAtlasMgr>(__GetDynamicSpriteAtlasMgr_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ForceClearBatchDestroyUIBaseActors();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGlobalPlayRate_Internal(nint WorldContext, float PlayRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDebugRootLayer_Internal(nint WorldContextObj, nint LayerItem);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSequencerManager_Internal(nint WorldContext);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetGlobalUiBlurIndex_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDynamicSpriteAtlasMgr_Internal(nint WorldContextObject);

	static ALGUIManagerActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIManagerActor");
	}

	protected ALGUIManagerActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
