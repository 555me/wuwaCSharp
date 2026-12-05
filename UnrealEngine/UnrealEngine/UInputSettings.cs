#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.InputSettings")]
[UnrealStructLayout(360, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 360)]
public class UInputSettings : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.InputSettings";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bAltEnterTogglesFullscreen;

	internal static byte __PropertyMask_bAltEnterTogglesFullscreen;

	internal static int __PropertyOffset_bF11TogglesFullscreen;

	internal static byte __PropertyMask_bF11TogglesFullscreen;

	internal static int __PropertyOffset_bUseMouseForTouch;

	internal static byte __PropertyMask_bUseMouseForTouch;

	internal static int __PropertyOffset_bEnableMouseSmoothing;

	internal static byte __PropertyMask_bEnableMouseSmoothing;

	internal static int __PropertyOffset_bEnableFOVScaling;

	internal static byte __PropertyMask_bEnableFOVScaling;

	internal static int __PropertyOffset_bCaptureMouseOnLaunch;

	internal static byte __PropertyMask_bCaptureMouseOnLaunch;

	internal static int __PropertyOffset_bDefaultViewportMouseLock_DEPRECATED;

	internal static byte __PropertyMask_bDefaultViewportMouseLock_DEPRECATED;

	internal static int __PropertyOffset_bAlwaysShowTouchInterface;

	internal static byte __PropertyMask_bAlwaysShowTouchInterface;

	internal static int __PropertyOffset_bShowConsoleOnFourFingerTap;

	internal static byte __PropertyMask_bShowConsoleOnFourFingerTap;

	internal static int __PropertyOffset_bEnableGestureRecognizer;

	internal static byte __PropertyMask_bEnableGestureRecognizer;

	internal static int __PropertyOffset_bUseAutocorrect;

	internal static int __PropertyOffset_ExcludedAutocorrectOS;

	private TArray<string>? _ExcludedAutocorrectOS;

	internal static int __PropertyOffset_ExcludedAutocorrectCultures;

	private TArray<string>? _ExcludedAutocorrectCultures;

	internal static int __PropertyOffset_ExcludedAutocorrectDeviceModels;

	private TArray<string>? _ExcludedAutocorrectDeviceModels;

	internal static int __PropertyOffset_FOVScale;

	internal static int __PropertyOffset_DoubleClickTime;

	internal static int __PropertyOffset_ActionMappings;

	private TArray<FInputActionKeyMapping>? _ActionMappings;

	internal static int __PropertyOffset_AxisMappings;

	private TArray<FInputAxisKeyMapping>? _AxisMappings;

	internal static int __PropertyOffset_DefaultTouchInterface;

	private FSoftObjectPath? _DefaultTouchInterface;

	internal static int __PropertyOffset_ConsoleKey_DEPRECATED;

	private FKey? _ConsoleKey_DEPRECATED;

	internal static int __PropertyOffset_ConsoleKeys;

	private TArray<FKey>? _ConsoleKeys;

	public unsafe bool bAltEnterTogglesFullscreen
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAltEnterTogglesFullscreen) & __PropertyMask_bAltEnterTogglesFullscreen) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAltEnterTogglesFullscreen) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAltEnterTogglesFullscreen) & ~__PropertyMask_bAltEnterTogglesFullscreen) | (value ? __PropertyMask_bAltEnterTogglesFullscreen : 0));
		}
	}

	public unsafe bool bF11TogglesFullscreen
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bF11TogglesFullscreen) & __PropertyMask_bF11TogglesFullscreen) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bF11TogglesFullscreen) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bF11TogglesFullscreen) & ~__PropertyMask_bF11TogglesFullscreen) | (value ? __PropertyMask_bF11TogglesFullscreen : 0));
		}
	}

	public unsafe bool bUseMouseForTouch
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseMouseForTouch) & __PropertyMask_bUseMouseForTouch) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseMouseForTouch) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseMouseForTouch) & ~__PropertyMask_bUseMouseForTouch) | (value ? __PropertyMask_bUseMouseForTouch : 0));
		}
	}

	public unsafe bool bEnableMouseSmoothing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableMouseSmoothing) & __PropertyMask_bEnableMouseSmoothing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableMouseSmoothing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableMouseSmoothing) & ~__PropertyMask_bEnableMouseSmoothing) | (value ? __PropertyMask_bEnableMouseSmoothing : 0));
		}
	}

	public unsafe bool bEnableFOVScaling
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableFOVScaling) & __PropertyMask_bEnableFOVScaling) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableFOVScaling) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableFOVScaling) & ~__PropertyMask_bEnableFOVScaling) | (value ? __PropertyMask_bEnableFOVScaling : 0));
		}
	}

	public unsafe bool bCaptureMouseOnLaunch
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCaptureMouseOnLaunch) & __PropertyMask_bCaptureMouseOnLaunch) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCaptureMouseOnLaunch) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCaptureMouseOnLaunch) & ~__PropertyMask_bCaptureMouseOnLaunch) | (value ? __PropertyMask_bCaptureMouseOnLaunch : 0));
		}
	}

	public unsafe bool bDefaultViewportMouseLock_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDefaultViewportMouseLock_DEPRECATED) & __PropertyMask_bDefaultViewportMouseLock_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDefaultViewportMouseLock_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDefaultViewportMouseLock_DEPRECATED) & ~__PropertyMask_bDefaultViewportMouseLock_DEPRECATED) | (value ? __PropertyMask_bDefaultViewportMouseLock_DEPRECATED : 0));
		}
	}

	public unsafe bool bAlwaysShowTouchInterface
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAlwaysShowTouchInterface) & __PropertyMask_bAlwaysShowTouchInterface) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAlwaysShowTouchInterface) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAlwaysShowTouchInterface) & ~__PropertyMask_bAlwaysShowTouchInterface) | (value ? __PropertyMask_bAlwaysShowTouchInterface : 0));
		}
	}

	public unsafe bool bShowConsoleOnFourFingerTap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShowConsoleOnFourFingerTap) & __PropertyMask_bShowConsoleOnFourFingerTap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShowConsoleOnFourFingerTap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShowConsoleOnFourFingerTap) & ~__PropertyMask_bShowConsoleOnFourFingerTap) | (value ? __PropertyMask_bShowConsoleOnFourFingerTap : 0));
		}
	}

	public unsafe bool bEnableGestureRecognizer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableGestureRecognizer) & __PropertyMask_bEnableGestureRecognizer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableGestureRecognizer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableGestureRecognizer) & ~__PropertyMask_bEnableGestureRecognizer) | (value ? __PropertyMask_bEnableGestureRecognizer : 0));
		}
	}

	public unsafe bool bUseAutocorrect
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseAutocorrect);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseAutocorrect) = value;
		}
	}

	public TArray<string> ExcludedAutocorrectOS
	{
		get
		{
			FastCheckIsValid();
			return _ExcludedAutocorrectOS ?? (_ExcludedAutocorrectOS = new TArray<string>(NativePtr + __PropertyOffset_ExcludedAutocorrectOS, this));
		}
		set
		{
			ExcludedAutocorrectOS.CopyAssign(value);
		}
	}

	public TArray<string> ExcludedAutocorrectCultures
	{
		get
		{
			FastCheckIsValid();
			return _ExcludedAutocorrectCultures ?? (_ExcludedAutocorrectCultures = new TArray<string>(NativePtr + __PropertyOffset_ExcludedAutocorrectCultures, this));
		}
		set
		{
			ExcludedAutocorrectCultures.CopyAssign(value);
		}
	}

	public TArray<string> ExcludedAutocorrectDeviceModels
	{
		get
		{
			FastCheckIsValid();
			return _ExcludedAutocorrectDeviceModels ?? (_ExcludedAutocorrectDeviceModels = new TArray<string>(NativePtr + __PropertyOffset_ExcludedAutocorrectDeviceModels, this));
		}
		set
		{
			ExcludedAutocorrectDeviceModels.CopyAssign(value);
		}
	}

	public unsafe float FOVScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FOVScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FOVScale) = value;
		}
	}

	public unsafe float DoubleClickTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DoubleClickTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DoubleClickTime) = value;
		}
	}

	public TArray<FInputActionKeyMapping> ActionMappings
	{
		get
		{
			FastCheckIsValid();
			return _ActionMappings ?? (_ActionMappings = new TArray<FInputActionKeyMapping>(NativePtr + __PropertyOffset_ActionMappings, this));
		}
		set
		{
			ActionMappings.CopyAssign(value);
		}
	}

	public TArray<FInputAxisKeyMapping> AxisMappings
	{
		get
		{
			FastCheckIsValid();
			return _AxisMappings ?? (_AxisMappings = new TArray<FInputAxisKeyMapping>(NativePtr + __PropertyOffset_AxisMappings, this));
		}
		set
		{
			AxisMappings.CopyAssign(value);
		}
	}

	public FSoftObjectPath DefaultTouchInterface
	{
		get
		{
			FastCheckIsValid();
			return _DefaultTouchInterface ?? (_DefaultTouchInterface = new FSoftObjectPath(NativePtr + __PropertyOffset_DefaultTouchInterface, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), NativePtr + __PropertyOffset_DefaultTouchInterface, value.NativePtr);
		}
	}

	public FKey ConsoleKey_DEPRECATED
	{
		get
		{
			FastCheckIsValid();
			return _ConsoleKey_DEPRECATED ?? (_ConsoleKey_DEPRECATED = new FKey(NativePtr + __PropertyOffset_ConsoleKey_DEPRECATED, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), NativePtr + __PropertyOffset_ConsoleKey_DEPRECATED, value.NativePtr);
		}
	}

	public TArray<FKey> ConsoleKeys
	{
		get
		{
			FastCheckIsValid();
			return _ConsoleKeys ?? (_ConsoleKeys = new TArray<FKey>(NativePtr + __PropertyOffset_ConsoleKeys, this));
		}
		set
		{
			ConsoleKeys.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UInputSettings()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UInputSettings(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetGameIsFakingTouchEvents(bool bIsFaking);

	public void SaveKeyMappingsNotSort()
	{
		__SaveKeyMappingsNotSort_Internal(NativePtr);
	}

	public void SaveKeyMappings()
	{
		__SaveKeyMappings_Internal(NativePtr);
	}

	public void RemoveAxisMappings(in TArray<FInputAxisKeyMapping>? KeyMappings, bool bForceRebuildKeymaps = true)
	{
		__RemoveAxisMappings_Internal(NativePtr, (KeyMappings ?? new TArray<FInputAxisKeyMapping>()).NativePtr, bForceRebuildKeymaps);
	}

	public void RemoveAxisMapping(in FInputAxisKeyMapping? KeyMapping, bool bForceRebuildKeymaps = true)
	{
		__RemoveAxisMapping_Internal(NativePtr, (KeyMapping ?? new FInputAxisKeyMapping()).NativePtr, bForceRebuildKeymaps);
	}

	public void RemoveActionMappings(in TArray<FInputActionKeyMapping>? KeyMappings, bool bForceRebuildKeymaps = true)
	{
		__RemoveActionMappings_Internal(NativePtr, (KeyMappings ?? new TArray<FInputActionKeyMapping>()).NativePtr, bForceRebuildKeymaps);
	}

	public void RemoveActionMapping(in FInputActionKeyMapping? KeyMapping, bool bForceRebuildKeymaps = true)
	{
		__RemoveActionMapping_Internal(NativePtr, (KeyMapping ?? new FInputActionKeyMapping()).NativePtr, bForceRebuildKeymaps);
	}

	public FName GetKeyboardPrimaryLangId()
	{
		return __GetKeyboardPrimaryLangId_Internal(NativePtr);
	}

	public static UInputSettings? GetInputSettings()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UInputSettings>(__GetInputSettings_Internal());
	}

	public void GetAxisNames(ref TArray<FName>? AxisNames)
	{
		__GetAxisNames_Internal(NativePtr, (AxisNames ?? new TArray<FName>()).NativePtr);
	}

	public void GetAxisMappingByName(FName InAxisName, ref TArray<FInputAxisKeyMapping>? OutMappings)
	{
		__GetAxisMappingByName_Internal(NativePtr, InAxisName, (OutMappings ?? new TArray<FInputAxisKeyMapping>()).NativePtr);
	}

	public void GetActionNames(ref TArray<FName>? ActionNames)
	{
		__GetActionNames_Internal(NativePtr, (ActionNames ?? new TArray<FName>()).NativePtr);
	}

	public void GetActionMappingByName(FName InActionName, ref TArray<FInputActionKeyMapping>? OutMappings)
	{
		__GetActionMappingByName_Internal(NativePtr, InActionName, (OutMappings ?? new TArray<FInputActionKeyMapping>()).NativePtr);
	}

	public void ForceRebuildKeymaps()
	{
		__ForceRebuildKeymaps_Internal(NativePtr);
	}

	public void AddAxisMappings(in TArray<FInputAxisKeyMapping>? KeyMappings, bool bForceRebuildKeymaps = true)
	{
		__AddAxisMappings_Internal(NativePtr, (KeyMappings ?? new TArray<FInputAxisKeyMapping>()).NativePtr, bForceRebuildKeymaps);
	}

	public void AddAxisMapping(in FInputAxisKeyMapping? KeyMapping, bool bForceRebuildKeymaps = true)
	{
		__AddAxisMapping_Internal(NativePtr, (KeyMapping ?? new FInputAxisKeyMapping()).NativePtr, bForceRebuildKeymaps);
	}

	public void AddActionMappings(in TArray<FInputActionKeyMapping>? KeyMappings, bool bForceRebuildKeymaps = true)
	{
		__AddActionMappings_Internal(NativePtr, (KeyMappings ?? new TArray<FInputActionKeyMapping>()).NativePtr, bForceRebuildKeymaps);
	}

	public void AddActionMapping(in FInputActionKeyMapping? KeyMapping, bool bForceRebuildKeymaps = true)
	{
		__AddActionMapping_Internal(NativePtr, (KeyMapping ?? new FInputActionKeyMapping()).NativePtr, bForceRebuildKeymaps);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SaveKeyMappingsNotSort_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SaveKeyMappings_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveAxisMappings_Internal(nint @this, nint KeyMappings, bool bForceRebuildKeymaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveAxisMapping_Internal(nint @this, nint KeyMapping, bool bForceRebuildKeymaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveActionMappings_Internal(nint @this, nint KeyMappings, bool bForceRebuildKeymaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveActionMapping_Internal(nint @this, nint KeyMapping, bool bForceRebuildKeymaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetKeyboardPrimaryLangId_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInputSettings_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAxisNames_Internal(nint @this, nint AxisNames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAxisMappingByName_Internal(nint @this, FName InAxisName, nint OutMappings);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActionNames_Internal(nint @this, nint ActionNames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActionMappingByName_Internal(nint @this, FName InActionName, nint OutMappings);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ForceRebuildKeymaps_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddAxisMappings_Internal(nint @this, nint KeyMappings, bool bForceRebuildKeymaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddAxisMapping_Internal(nint @this, nint KeyMapping, bool bForceRebuildKeymaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddActionMappings_Internal(nint @this, nint KeyMappings, bool bForceRebuildKeymaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddActionMapping_Internal(nint @this, nint KeyMapping, bool bForceRebuildKeymaps);

	static UInputSettings()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.InputSettings");
	}

	protected UInputSettings(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
