using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BTDecorator")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public abstract class UBTDecorator : UBTAuxiliaryNode, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AIModule.BTDecorator";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bInverseCondition;

	internal static byte __PropertyMask_bInverseCondition;

	public unsafe bool bInverseCondition
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bInverseCondition) & __PropertyMask_bInverseCondition) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bInverseCondition) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bInverseCondition) & ~__PropertyMask_bInverseCondition) | (value ? __PropertyMask_bInverseCondition : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UBTDecorator()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.BTDecorator");
	}

	protected UBTDecorator()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UBTDecorator(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
