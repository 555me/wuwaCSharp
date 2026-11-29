#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.ObjectPoolConfig")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 72)]
public class UObjectPoolConfig : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.ObjectPoolConfig";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ShrinkFactor;

	internal static int __PropertyOffset_ScaleFactor;

	internal static int __PropertyOffset_InstanceConfigs;

	private TArray<FObjectPoolInstanceConfig>? _InstanceConfigs;

	public unsafe float ShrinkFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShrinkFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShrinkFactor) = value;
		}
	}

	public unsafe float ScaleFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScaleFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScaleFactor) = value;
		}
	}

	public TArray<FObjectPoolInstanceConfig> InstanceConfigs
	{
		get
		{
			FastCheckIsValid();
			return _InstanceConfigs ?? (_InstanceConfigs = new TArray<FObjectPoolInstanceConfig>(NativePtr + __PropertyOffset_InstanceConfigs, this));
		}
		set
		{
			InstanceConfigs.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UObjectPoolConfig()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UObjectPoolConfig(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UObjectPoolConfig()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.ObjectPoolConfig");
	}

	protected UObjectPoolConfig(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
