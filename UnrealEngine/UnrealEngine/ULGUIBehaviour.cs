#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIBehaviour")]
[UnrealStructLayout(272, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 272)]
public abstract class ULGUIBehaviour : UActorComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __UpdateBP_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __OnUIInteractionStateChangedBP_FunctionParams
	{
		[FieldOffset(0)]
		public bool interactableOrNot;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __OnUIDimensionsChangedBP_FunctionParams
	{
		[FieldOffset(0)]
		public bool positionChanged;

		[FieldOffset(1)]
		public bool sizeChanged;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OnUIChildHierarchyIndexChangedBP_FunctionParams
	{
		[FieldOffset(0)]
		public nint child;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnUIChildAttachmentChangedBP_FunctionParams
	{
		[FieldOffset(0)]
		public nint child;

		[FieldOffset(8)]
		public bool attachOrDetach;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnUIChildAcitveInHierarchyBP_FunctionParams
	{
		[FieldOffset(0)]
		public nint child;

		[FieldOffset(8)]
		public bool ativeOrInactive;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __OnUIActiveInHierarchyBP_FunctionParams
	{
		[FieldOffset(0)]
		public bool activeOrInactive;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __LateUpdateBP_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	public new const string __ObjectPath = "/Script/LGUI.LGUIBehaviour";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_enable;

	internal static int __PropertyOffset_OnLateUpdate;

	private FLGUIBehaviourLateUpdateDelegate? _OnLateUpdate;

	internal static int __PropertyOffset_RootUIComp;

	public unsafe bool enable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_enable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_enable) = value;
		}
	}

	public FLGUIBehaviourLateUpdateDelegate OnLateUpdate
	{
		get
		{
			FastCheckIsValid();
			return _OnLateUpdate ?? (_OnLateUpdate = new FLGUIBehaviourLateUpdateDelegate(NativePtr + __PropertyOffset_OnLateUpdate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnLateUpdate, value?.NativePtr ?? 0);
		}
	}

	public unsafe TWeakObjectPtr<UUIItem> RootUIComp
	{
		get
		{
			return *(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_RootUIComp);
		}
		set
		{
			*(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_RootUIComp) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public virtual void UpdateBP(float DeltaTime)
	{
		__UpdateBP_Internal(NativePtr, DeltaTime);
	}

	public virtual void StartBP()
	{
		__StartBP_Internal(NativePtr);
	}

	public void SetEnable(bool value)
	{
		__SetEnable_Internal(NativePtr, value);
	}

	public virtual void OnUIInteractionStateChangedBP(bool interactableOrNot)
	{
		__OnUIInteractionStateChangedBP_Internal(NativePtr, interactableOrNot);
	}

	public virtual void OnUIDimensionsChangedBP(bool positionChanged, bool sizeChanged)
	{
		__OnUIDimensionsChangedBP_Internal(NativePtr, positionChanged, sizeChanged);
	}

	public virtual void OnUIChildHierarchyIndexChangedBP(UUIItem? child)
	{
		__OnUIChildHierarchyIndexChangedBP_Internal(NativePtr, child?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void OnUIChildAttachmentChangedBP(UUIItem? child, bool attachOrDetach)
	{
		__OnUIChildAttachmentChangedBP_Internal(NativePtr, child?.NativePtr ?? IntPtr.Zero, attachOrDetach);
	}

	public virtual void OnUIChildAcitveInHierarchyBP(UUIItem? child, bool ativeOrInactive)
	{
		__OnUIChildAcitveInHierarchyBP_Internal(NativePtr, child?.NativePtr ?? IntPtr.Zero, ativeOrInactive);
	}

	public virtual void OnUIAttachmentChangedBP()
	{
		__OnUIAttachmentChangedBP_Internal(NativePtr);
	}

	public virtual void OnUIActiveInHierarchyBP(bool activeOrInactive)
	{
		__OnUIActiveInHierarchyBP_Internal(NativePtr, activeOrInactive);
	}

	public virtual void OnPreDestroyBP()
	{
		__OnPreDestroyBP_Internal(NativePtr);
	}

	public virtual void OnEnableBP()
	{
		__OnEnableBP_Internal(NativePtr);
	}

	public virtual void OnDisableBP()
	{
		__OnDisableBP_Internal(NativePtr);
	}

	public virtual void OnDestroyBP()
	{
		__OnDestroyBP_Internal(NativePtr);
	}

	public virtual void LateUpdateBP(float DeltaTime)
	{
		__LateUpdateBP_Internal(NativePtr, DeltaTime);
	}

	public AActor? InstantiatePrefabWithTransform(ULGUIPrefab? OriginObject, USceneComponent? Parent, FVector Location, FRotator Rotation, FVector Scale)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__InstantiatePrefabWithTransform_Internal(NativePtr, OriginObject?.NativePtr ?? IntPtr.Zero, Parent?.NativePtr ?? IntPtr.Zero, Location, Rotation, Scale));
	}

	public AActor? InstantiatePrefab(ULGUIPrefab? OriginObject, USceneComponent? Parent)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__InstantiatePrefab_Internal(NativePtr, OriginObject?.NativePtr ?? IntPtr.Zero, Parent?.NativePtr ?? IntPtr.Zero));
	}

	public AActor? InstantiateActor(AActor? OriginObject, USceneComponent? Parent)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__InstantiateActor_Internal(NativePtr, OriginObject?.NativePtr ?? IntPtr.Zero, Parent?.NativePtr ?? IntPtr.Zero));
	}

	public USceneComponent? GetRootSceneComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(__GetRootSceneComponent_Internal(NativePtr));
	}

	public UUIItem? GetRootComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIItem>(__GetRootComponent_Internal(NativePtr));
	}

	public bool GetIsActiveAndEnable()
	{
		return __GetIsActiveAndEnable_Internal(NativePtr);
	}

	public bool GetEnable()
	{
		return __GetEnable_Internal(NativePtr);
	}

	public bool CheckRootUIComponent()
	{
		return __CheckRootUIComponent_Internal(NativePtr);
	}

	public virtual void AwakeBP()
	{
		__AwakeBP_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateBP_Internal(nint @this, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartBP_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnable_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnUIInteractionStateChangedBP_Internal(nint @this, bool interactableOrNot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnUIDimensionsChangedBP_Internal(nint @this, bool positionChanged, bool sizeChanged);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnUIChildHierarchyIndexChangedBP_Internal(nint @this, nint child);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnUIChildAttachmentChangedBP_Internal(nint @this, nint child, bool attachOrDetach);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnUIChildAcitveInHierarchyBP_Internal(nint @this, nint child, bool ativeOrInactive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnUIAttachmentChangedBP_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnUIActiveInHierarchyBP_Internal(nint @this, bool activeOrInactive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPreDestroyBP_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnEnableBP_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnDisableBP_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnDestroyBP_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LateUpdateBP_Internal(nint @this, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __InstantiatePrefabWithTransform_Internal(nint @this, nint OriginObject, nint Parent, FVector Location, FRotator Rotation, FVector Scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __InstantiatePrefab_Internal(nint @this, nint OriginObject, nint Parent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __InstantiateActor_Internal(nint @this, nint OriginObject, nint Parent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRootSceneComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRootComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetIsActiveAndEnable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetEnable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CheckRootUIComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AwakeBP_Internal(nint @this);

	static ULGUIBehaviour()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIBehaviour");
	}

	protected ULGUIBehaviour()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ULGUIBehaviour(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
