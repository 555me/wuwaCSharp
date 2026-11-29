using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Shape2D_Entity_Enemy")]
[UnrealStructLayout(1512, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1512)]
public class AKSC_Shape2D_Entity_Enemy : AKSC_Shape2D_Entity, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Shape2D_Entity_Enemy";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKSC_Shape2D_Entity_Enemy()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKSC_Shape2D_Entity_Enemy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static AKSC_Shape2D_Entity_Enemy()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Shape2D_Entity_Enemy");
	}

	protected AKSC_Shape2D_Entity_Enemy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
