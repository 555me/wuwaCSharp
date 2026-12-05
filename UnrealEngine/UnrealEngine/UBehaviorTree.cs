#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BehaviorTree")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public class UBehaviorTree : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AIModule.BehaviorTree";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RootNode;

	internal static int __PropertyOffset_RootDecorators;

	private TArray<UBTDecorator>? _RootDecorators;

	public unsafe UBTCompositeNode? RootNode
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBTCompositeNode>((void**)(NativePtr + __PropertyOffset_RootNode));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RootNode), value);
		}
	}

	public TArray<UBTDecorator> RootDecorators
	{
		get
		{
			FastCheckIsValid();
			return _RootDecorators ?? (_RootDecorators = new TArray<UBTDecorator>(NativePtr + __PropertyOffset_RootDecorators, this));
		}
		set
		{
			RootDecorators.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBehaviorTree()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBehaviorTree(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UBehaviorTree()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.BehaviorTree");
	}

	protected UBehaviorTree(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
