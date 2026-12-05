using System;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroDataBag.KuroDataBag")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UKuroDataBag : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroDataBag.KuroDataBag";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RegisteredClass;

	public TSoftClassPtr<UObject> RegisteredClass
	{
		get
		{
			return new TSoftClassPtr<UObject>(NativePtr + __PropertyOffset_RegisteredClass, this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_RegisteredClass, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroDataBag()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroDataBag(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroDataBag()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroDataBag.KuroDataBag");
	}

	protected UKuroDataBag(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
