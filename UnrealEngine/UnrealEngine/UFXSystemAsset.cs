using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.FXSystemAsset")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public abstract class UFXSystemAsset : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.FXSystemAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MaxPoolSize;

	internal static int __PropertyOffset_PoolPrimeSize;

	public unsafe uint MaxPoolSize
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_MaxPoolSize);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_MaxPoolSize) = value;
		}
	}

	public unsafe uint PoolPrimeSize
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_PoolPrimeSize);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_PoolPrimeSize) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UFXSystemAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.FXSystemAsset");
	}

	protected UFXSystemAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UFXSystemAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
