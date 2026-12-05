#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSceneUI.SceneUiAnchorSubsystem")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class USceneUiAnchorSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSceneUI.SceneUiAnchorSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnPreloadRequest;

	private FSceneUiPreloadRequest? _OnPreloadRequest;

	internal static int __PropertyOffset_OnOpenRequest;

	private FSceneUiOpenRequest? _OnOpenRequest;

	internal static int __PropertyOffset_OnOpenWithMapRequest;

	private FSceneUiOpenWithMapRequest? _OnOpenWithMapRequest;

	internal static int __PropertyOffset_OnHideRequest;

	private FSceneUiAnchorRequest? _OnHideRequest;

	internal static int __PropertyOffset_OnCloseRequest;

	private FSceneUiAnchorRequest? _OnCloseRequest;

	internal static int __PropertyOffset_OnAnchorEndPlay;

	private FSceneUiAnchorRequest? _OnAnchorEndPlay;

	public FSceneUiPreloadRequest OnPreloadRequest
	{
		get
		{
			FastCheckIsValid();
			return _OnPreloadRequest ?? (_OnPreloadRequest = new FSceneUiPreloadRequest(NativePtr + __PropertyOffset_OnPreloadRequest, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPreloadRequest, value?.NativePtr ?? 0);
		}
	}

	public FSceneUiOpenRequest OnOpenRequest
	{
		get
		{
			FastCheckIsValid();
			return _OnOpenRequest ?? (_OnOpenRequest = new FSceneUiOpenRequest(NativePtr + __PropertyOffset_OnOpenRequest, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnOpenRequest, value?.NativePtr ?? 0);
		}
	}

	public FSceneUiOpenWithMapRequest OnOpenWithMapRequest
	{
		get
		{
			FastCheckIsValid();
			return _OnOpenWithMapRequest ?? (_OnOpenWithMapRequest = new FSceneUiOpenWithMapRequest(NativePtr + __PropertyOffset_OnOpenWithMapRequest, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnOpenWithMapRequest, value?.NativePtr ?? 0);
		}
	}

	public FSceneUiAnchorRequest OnHideRequest
	{
		get
		{
			FastCheckIsValid();
			return _OnHideRequest ?? (_OnHideRequest = new FSceneUiAnchorRequest(NativePtr + __PropertyOffset_OnHideRequest, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnHideRequest, value?.NativePtr ?? 0);
		}
	}

	public FSceneUiAnchorRequest OnCloseRequest
	{
		get
		{
			FastCheckIsValid();
			return _OnCloseRequest ?? (_OnCloseRequest = new FSceneUiAnchorRequest(NativePtr + __PropertyOffset_OnCloseRequest, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnCloseRequest, value?.NativePtr ?? 0);
		}
	}

	public FSceneUiAnchorRequest OnAnchorEndPlay
	{
		get
		{
			FastCheckIsValid();
			return _OnAnchorEndPlay ?? (_OnAnchorEndPlay = new FSceneUiAnchorRequest(NativePtr + __PropertyOffset_OnAnchorEndPlay, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnAnchorEndPlay, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USceneUiAnchorSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USceneUiAnchorSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static USceneUiAnchorSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSceneUI.SceneUiAnchorSubsystem");
	}

	protected USceneUiAnchorSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
