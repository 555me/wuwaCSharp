using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BTNode")]
[UnrealStructLayout(112, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 112)]
public abstract class UBTNode : UObject, IUnrealUObject, IUnrealObject, IGameplayTaskOwnerInterface, IUnrealNativeInterface, IUnrealInterface
{
	internal static int __InterfaceOffset_IGameplayTaskOwnerInterface;

	public new const string __ObjectPath = "/Script/AIModule.BTNode";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NodeName;

	internal static int __PropertyOffset_NodeId;

	internal static int __PropertyOffset_TreeAsset;

	internal static int __PropertyOffset_ParentNode;

	public unsafe string NodeName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_NodeName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_NodeName), value);
		}
	}

	public unsafe int NodeId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NodeId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NodeId) = value;
		}
	}

	public unsafe UBehaviorTree? TreeAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBehaviorTree>((void**)(NativePtr + __PropertyOffset_TreeAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TreeAsset), value);
		}
	}

	public unsafe UBTCompositeNode? ParentNode
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBTCompositeNode>((void**)(NativePtr + __PropertyOffset_ParentNode));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ParentNode), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	int IGameplayTaskOwnerInterface.InterfaceOffset()
	{
		return __InterfaceOffset_IGameplayTaskOwnerInterface;
	}

	static UBTNode()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.BTNode");
	}

	protected UBTNode()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UBTNode(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
