using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.ActionFlatGroundCollision")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public class UActionFlatGroundCollision : UBulletActionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBulletCore.ActionFlatGroundCollision";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UActionFlatGroundCollision()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UActionFlatGroundCollision(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UActionFlatGroundCollision()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBulletCore.ActionFlatGroundCollision");
	}

	protected UActionFlatGroundCollision(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
