#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroRenderQualityVolumeManager")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 104)]
public class UKuroRenderQualityVolumeManager : UEngineSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroRenderQualityVolumeManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnEnterVolumeBlueprintEvent;

	private FOnEnterVolumeBlueprintEvent? _OnEnterVolumeBlueprintEvent;

	internal static int __PropertyOffset_OnLeaveVolumeBlueprintEvent;

	private FOnLeaveVolumeBlueprintEvent? _OnLeaveVolumeBlueprintEvent;

	internal static int __PropertyOffset_OnApplyKuroRenderLocalSettingsBlueprintEvent;

	private FOnApplyKuroRenderLocalSettingsBlueprintEvent? _OnApplyKuroRenderLocalSettingsBlueprintEvent;

	public FOnEnterVolumeBlueprintEvent OnEnterVolumeBlueprintEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnEnterVolumeBlueprintEvent ?? (_OnEnterVolumeBlueprintEvent = new FOnEnterVolumeBlueprintEvent(NativePtr + __PropertyOffset_OnEnterVolumeBlueprintEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnEnterVolumeBlueprintEvent, value?.NativePtr ?? 0);
		}
	}

	public FOnLeaveVolumeBlueprintEvent OnLeaveVolumeBlueprintEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnLeaveVolumeBlueprintEvent ?? (_OnLeaveVolumeBlueprintEvent = new FOnLeaveVolumeBlueprintEvent(NativePtr + __PropertyOffset_OnLeaveVolumeBlueprintEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnLeaveVolumeBlueprintEvent, value?.NativePtr ?? 0);
		}
	}

	public FOnApplyKuroRenderLocalSettingsBlueprintEvent OnApplyKuroRenderLocalSettingsBlueprintEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnApplyKuroRenderLocalSettingsBlueprintEvent ?? (_OnApplyKuroRenderLocalSettingsBlueprintEvent = new FOnApplyKuroRenderLocalSettingsBlueprintEvent(NativePtr + __PropertyOffset_OnApplyKuroRenderLocalSettingsBlueprintEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnApplyKuroRenderLocalSettingsBlueprintEvent, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroRenderQualityVolumeManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroRenderQualityVolumeManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsLowMemoryMobile();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsLowMemoryDesktop();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsKuroRenderQualityVolumeEnable();

	static UKuroRenderQualityVolumeManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroRenderQualityVolumeManager");
	}

	protected UKuroRenderQualityVolumeManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
