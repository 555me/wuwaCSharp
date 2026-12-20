#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroPostProcessVolume")]
[UnrealStructLayout(10400, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 10400)]
public class AKuroPostProcessVolume : APostProcessVolume, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroPostProcessVolume";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_WeatherDataAsset;

	internal static int __PropertyOffset_PPTODDataAsset;

	internal static int __PropertyOffset_bUpdateOverrideWithTOD;

	internal static int __PropertyOffset_DatalayerLabel;

	private TArray<FName>? _DatalayerLabel;

	public unsafe UKuroWeatherDataAsset? WeatherDataAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroWeatherDataAsset>((void**)(NativePtr + __PropertyOffset_WeatherDataAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_WeatherDataAsset), value);
		}
	}

	public unsafe UKuroTODData? PPTODDataAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroTODData>((void**)(NativePtr + __PropertyOffset_PPTODDataAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PPTODDataAsset), value);
		}
	}

	public unsafe bool bUpdateOverrideWithTOD
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUpdateOverrideWithTOD);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUpdateOverrideWithTOD) = value;
		}
	}

	public TArray<FName> DatalayerLabel
	{
		get
		{
			FastCheckIsValid();
			return _DatalayerLabel ?? (_DatalayerLabel = new TArray<FName>(NativePtr + __PropertyOffset_DatalayerLabel, this));
		}
		set
		{
			DatalayerLabel.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroPostProcessVolume()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroPostProcessVolume(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetWeatherDataAsset(UKuroWeatherDataAsset? InWeatherDataAsset)
	{
		__SetWeatherDataAsset_Internal(NativePtr, InWeatherDataAsset?.NativePtr ?? IntPtr.Zero);
	}

	public void SetPPTODDataAsset(UKuroTODData? InPPTODDataAsset)
	{
		__SetPPTODDataAsset_Internal(NativePtr, InPPTODDataAsset?.NativePtr ?? IntPtr.Zero);
	}

	public void PostModify()
	{
		__PostModify_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWeatherDataAsset_Internal(nint @this, nint InWeatherDataAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPPTODDataAsset_Internal(nint @this, nint InPPTODDataAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostModify_Internal(nint @this);

	static AKuroPostProcessVolume()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroPostProcessVolume");
	}

	protected AKuroPostProcessVolume(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
