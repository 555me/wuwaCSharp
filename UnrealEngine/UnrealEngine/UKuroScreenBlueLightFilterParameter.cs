using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroScreenBlueLightFilterParameter")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 88)]
public class UKuroScreenBlueLightFilterParameter : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroScreenBlueLightFilterParameter";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ScreenBlueLightFilterStrength;

	internal static int __PropertyOffset_ScreenBlueLightFilterTemperature;

	internal static int __PropertyOffset_ScreenBrightnessClampMax;

	internal static int __PropertyOffset_ScreenBrightnessClampSoftness;

	internal static int __PropertyOffset_ScreenBlueLightFilterTextureIntensity;

	public unsafe float ScreenBlueLightFilterStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScreenBlueLightFilterStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScreenBlueLightFilterStrength) = value;
		}
	}

	public unsafe float ScreenBlueLightFilterTemperature
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScreenBlueLightFilterTemperature);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScreenBlueLightFilterTemperature) = value;
		}
	}

	public unsafe float ScreenBrightnessClampMax
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScreenBrightnessClampMax);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScreenBrightnessClampMax) = value;
		}
	}

	public unsafe float ScreenBrightnessClampSoftness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScreenBrightnessClampSoftness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScreenBrightnessClampSoftness) = value;
		}
	}

	public unsafe float ScreenBlueLightFilterTextureIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScreenBlueLightFilterTextureIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScreenBlueLightFilterTextureIntensity) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroScreenBlueLightFilterParameter()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroScreenBlueLightFilterParameter(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroScreenBlueLightFilterParameter()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroScreenBlueLightFilterParameter");
	}

	protected UKuroScreenBlueLightFilterParameter(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
