using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BTTask_RunBehavior")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UBTTask_RunBehavior : UBTTaskNode, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AIModule.BTTask_RunBehavior";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BehaviorAsset;

	public unsafe UBehaviorTree? BehaviorAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBehaviorTree>((void**)(NativePtr + __PropertyOffset_BehaviorAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BehaviorAsset), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBTTask_RunBehavior()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBTTask_RunBehavior(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UBTTask_RunBehavior()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.BTTask_RunBehavior");
	}

	protected UBTTask_RunBehavior(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
