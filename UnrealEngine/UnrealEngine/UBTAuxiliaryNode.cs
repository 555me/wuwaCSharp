using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BTAuxiliaryNode")]
[UnrealStructLayout(120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 120)]
public abstract class UBTAuxiliaryNode : UBTNode, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AIModule.BTAuxiliaryNode";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UBTAuxiliaryNode()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.BTAuxiliaryNode");
	}

	protected UBTAuxiliaryNode()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UBTAuxiliaryNode(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
