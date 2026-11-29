using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroPostProcessComponent")]
[UnrealStructLayout(9792, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 9792)]
public class UKuroPostProcessComponent : UPostProcessComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroPostProcessComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_WeatherDataAsset;

	internal static int __PropertyOffset_PPTODDataAsset;

	internal static int __PropertyOffset_ReferencedVolumeActor;

	internal static int __PropertyOffset_bUpdateOverrideWithTOD;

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

	public unsafe AVolume? ReferencedVolumeActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AVolume>((void**)(NativePtr + __PropertyOffset_ReferencedVolumeActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ReferencedVolumeActor), value);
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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroPostProcessComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPostProcessComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetWeatherDataAsset(UKuroWeatherDataAsset? InWeatherDataAsset)
	{
		__SetWeatherDataAsset_Internal(NativePtr, InWeatherDataAsset?.NativePtr ?? IntPtr.Zero);
	}

	public void SetReferencedVolumeActor(AVolume? InReferencedVolumeActor)
	{
		__SetReferencedVolumeActor_Internal(NativePtr, InReferencedVolumeActor?.NativePtr ?? IntPtr.Zero);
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
	private static extern void __SetReferencedVolumeActor_Internal(nint @this, nint InReferencedVolumeActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPPTODDataAsset_Internal(nint @this, nint InPPTODDataAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostModify_Internal(nint @this);

	static UKuroPostProcessComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroPostProcessComponent");
	}

	protected UKuroPostProcessComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
