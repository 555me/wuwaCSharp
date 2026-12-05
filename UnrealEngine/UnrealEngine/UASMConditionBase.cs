using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SMSystem.ASMConditionBase")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public abstract class UASMConditionBase : UASMConfigBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SMSystem.ASMConditionBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Reverse;

	public unsafe bool Reverse
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Reverse);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Reverse) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UASMConditionBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SMSystem.ASMConditionBase");
	}

	protected UASMConditionBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UASMConditionBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
