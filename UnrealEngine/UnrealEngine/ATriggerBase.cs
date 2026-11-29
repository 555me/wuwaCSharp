using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.TriggerBase")]
[UnrealStructLayout(1056, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1056)]
public abstract class ATriggerBase : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.TriggerBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CollisionComponent;

	public unsafe UShapeComponent? CollisionComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UShapeComponent>((void**)(NativePtr + __PropertyOffset_CollisionComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CollisionComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static ATriggerBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.TriggerBase");
	}

	protected ATriggerBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ATriggerBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
