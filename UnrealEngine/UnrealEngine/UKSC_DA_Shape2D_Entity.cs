using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DA_Shape2D_Entity")]
[UnrealStructLayout(400, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 400)]
public class UKSC_DA_Shape2D_Entity : UKSC_DA_Entity, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DA_Shape2D_Entity";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_DA_Shape2D_Entity()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_DA_Shape2D_Entity(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKSC_DA_Shape2D_Entity()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DA_Shape2D_Entity");
	}

	protected UKSC_DA_Shape2D_Entity(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
