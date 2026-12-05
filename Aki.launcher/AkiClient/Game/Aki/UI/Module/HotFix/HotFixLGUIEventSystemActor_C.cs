using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Module.HotFix;

[UnrealObjectPath("/Game/Aki/UI/Module/HotFix/HotFixLGUIEventSystemActor.HotFixLGUIEventSystemActor_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class HotFixLGUIEventSystemActor_C : ALGUIEventSystemActor, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/UI/Module/HotFix/HotFixLGUIEventSystemActor.HotFixLGUIEventSystemActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnClickKey__DelegateSignature_NativeFunctionPtr;

	public static nint __OnTouchMove__DelegateSignature_NativeFunctionPtr;

	public static nint __OnTouch__DelegateSignature_NativeFunctionPtr;

	public static nint __OnMiddleMouseScroll__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_LGUI_TouchInputModule;

	internal static int __PropertyOffset_LGUI_StandaloneInputModule;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_ValidInputModule;

	internal static int __PropertyOffset_OnMiddleMouseScroll;

	private OnMiddleMouseScroll? _OnMiddleMouseScroll;

	internal static int __PropertyOffset_OnTouch;

	private OnTouch? _OnTouch;

	internal static int __PropertyOffset_OnTouchMove;

	private OnTouchMove? _OnTouchMove;

	internal static int __PropertyOffset_OnClickKey;

	private OnClickKey? _OnClickKey;

	public unsafe ULGUI_TouchInputModule? LGUI_TouchInputModule
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUI_TouchInputModule>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LGUI_TouchInputModule));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LGUI_TouchInputModule), (IUnrealUObject)(object)value);
		}
	}

	public unsafe ULGUI_StandaloneInputModule? LGUI_StandaloneInputModule
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUI_StandaloneInputModule>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LGUI_StandaloneInputModule));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LGUI_StandaloneInputModule), (IUnrealUObject)(object)value);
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

	public unsafe ULGUI_PointerInputModule? ValidInputModule
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUI_PointerInputModule>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ValidInputModule));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ValidInputModule), (IUnrealUObject)(object)value);
		}
	}

	public OnMiddleMouseScroll OnMiddleMouseScroll
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnMiddleMouseScroll ?? (_OnMiddleMouseScroll = new OnMiddleMouseScroll(((UnrealObject)this).NativePtr + __PropertyOffset_OnMiddleMouseScroll, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnMiddleMouseScroll, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public OnTouch OnTouch
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnTouch ?? (_OnTouch = new OnTouch(((UnrealObject)this).NativePtr + __PropertyOffset_OnTouch, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnTouch, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public OnTouchMove OnTouchMove
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnTouchMove ?? (_OnTouchMove = new OnTouchMove(((UnrealObject)this).NativePtr + __PropertyOffset_OnTouchMove, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnTouchMove, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public OnClickKey OnClickKey
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnClickKey ?? (_OnClickKey = new OnClickKey(((UnrealObject)this).NativePtr + __PropertyOffset_OnClickKey, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnClickKey, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/UI/Module/HotFix/HotFixLGUIEventSystemActor.HotFixLGUIEventSystemActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public HotFixLGUIEventSystemActor_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public HotFixLGUIEventSystemActor_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected HotFixLGUIEventSystemActor_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
