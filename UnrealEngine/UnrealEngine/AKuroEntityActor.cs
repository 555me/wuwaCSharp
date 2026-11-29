using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroEntityActor")]
[UnrealStructLayout(1048, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1048)]
public class AKuroEntityActor : AKuroActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroEntityActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_EntityId;

	public unsafe int EntityId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EntityId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EntityId) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroEntityActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroEntityActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static AKuroEntityActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroEntityActor");
	}

	protected AKuroEntityActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
