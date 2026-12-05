using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBullet.ActionInitExplosionBulletPTT")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public class UActionInitExplosionBulletPTT : UBulletActionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBullet.ActionInitExplosionBulletPTT";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UActionInitExplosionBulletPTT()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UActionInitExplosionBulletPTT(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UActionInitExplosionBulletPTT()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBullet.ActionInitExplosionBulletPTT");
	}

	protected UActionInitExplosionBulletPTT(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
