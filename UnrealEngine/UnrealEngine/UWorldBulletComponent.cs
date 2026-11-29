using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBullet.WorldBulletComponent")]
[UnrealStructLayout(208, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 208)]
public class UWorldBulletComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBullet.WorldBulletComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bEnable;

	internal static int __PropertyOffset_WorldBulletType;

	public unsafe bool bEnable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnable) = value;
		}
	}

	public unsafe EWorldBulletType WorldBulletType
	{
		get
		{
			return *(EWorldBulletType*)(NativePtr + __PropertyOffset_WorldBulletType);
		}
		set
		{
			*(EWorldBulletType*)(NativePtr + __PropertyOffset_WorldBulletType) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UWorldBulletComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UWorldBulletComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UWorldBulletComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBullet.WorldBulletComponent");
	}

	protected UWorldBulletComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
