#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UISelectableTransitionComponent")]
[UnrealStructLayout(296, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 296)]
public abstract class UUISelectableTransitionComponent : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnStartCustomTransitionBP_FunctionParams
	{
		[FieldOffset(0)]
		public FName InTransitionName;

		[FieldOffset(12)]
		public bool InImmediateSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __OnPressedBP_FunctionParams
	{
		[FieldOffset(0)]
		public bool InImmediateSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __OnNormalBP_FunctionParams
	{
		[FieldOffset(0)]
		public bool InImmediateSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __OnHighlightedBP_FunctionParams
	{
		[FieldOffset(0)]
		public bool InImmediateSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __OnDisabledBP_FunctionParams
	{
		[FieldOffset(0)]
		public bool InImmediateSet;
	}

	public new const string __ObjectPath = "/Script/LGUI.UISelectableTransitionComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TweenerCollection;

	private TArray<ULTweener>? _TweenerCollection;

	public TArray<ULTweener> TweenerCollection
	{
		get
		{
			FastCheckIsValid();
			return _TweenerCollection ?? (_TweenerCollection = new TArray<ULTweener>(NativePtr + __PropertyOffset_TweenerCollection, this));
		}
		set
		{
			TweenerCollection.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void StopTransition()
	{
		__StopTransition_Internal(NativePtr);
	}

	public virtual void OnStartCustomTransitionBP(FName InTransitionName, bool InImmediateSet)
	{
		__OnStartCustomTransitionBP_Internal(NativePtr, InTransitionName, InImmediateSet);
	}

	public virtual void OnPressedBP(bool InImmediateSet)
	{
		__OnPressedBP_Internal(NativePtr, InImmediateSet);
	}

	public virtual void OnNormalBP(bool InImmediateSet)
	{
		__OnNormalBP_Internal(NativePtr, InImmediateSet);
	}

	public virtual void OnHighlightedBP(bool InImmediateSet)
	{
		__OnHighlightedBP_Internal(NativePtr, InImmediateSet);
	}

	public virtual void OnDisabledBP(bool InImmediateSet)
	{
		__OnDisabledBP_Internal(NativePtr, InImmediateSet);
	}

	public void CollectTweeners(in TSet<ULTweener>? InItems)
	{
		__CollectTweeners_Internal(NativePtr, (InItems ?? new TSet<ULTweener>()).NativeSetPtr);
	}

	public void CollectTweener(ULTweener? InItem)
	{
		__CollectTweener_Internal(NativePtr, InItem?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopTransition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnStartCustomTransitionBP_Internal(nint @this, FName InTransitionName, bool InImmediateSet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPressedBP_Internal(nint @this, bool InImmediateSet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnNormalBP_Internal(nint @this, bool InImmediateSet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnHighlightedBP_Internal(nint @this, bool InImmediateSet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnDisabledBP_Internal(nint @this, bool InImmediateSet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CollectTweeners_Internal(nint @this, nint InItems);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CollectTweener_Internal(nint @this, nint InItem);

	static UUISelectableTransitionComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UISelectableTransitionComponent");
	}

	protected UUISelectableTransitionComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUISelectableTransitionComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
