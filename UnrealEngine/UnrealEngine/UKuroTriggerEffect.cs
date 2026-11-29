using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/TriggerEffect.KuroTriggerEffect")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 104)]
public class UKuroTriggerEffect : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/TriggerEffect.KuroTriggerEffect";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bUseEffectForThreshold;

	internal static int __PropertyOffset_AnalogThreshold;

	public unsafe bool bUseEffectForThreshold
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseEffectForThreshold);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseEffectForThreshold) = value;
		}
	}

	public unsafe byte AnalogThreshold
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_AnalogThreshold);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_AnalogThreshold) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroTriggerEffect()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroTriggerEffect(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroTriggerEffect()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/TriggerEffect.KuroTriggerEffect");
	}

	protected UKuroTriggerEffect(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
