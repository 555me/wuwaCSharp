using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBullet.KscBulletManager")]
[UnrealStructLayout(224, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 224)]
public class UKscBulletManager : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBullet.KscBulletManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KscWorld;

	internal static int __PropertyOffset_BulletWorld;

	internal static int __PropertyOffset_HitEffectManager;

	public unsafe UKSC_World? KscWorld
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_World>((void**)(NativePtr + __PropertyOffset_KscWorld));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KscWorld), value);
		}
	}

	public unsafe UBulletWorld? BulletWorld
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBulletWorld>((void**)(NativePtr + __PropertyOffset_BulletWorld));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BulletWorld), value);
		}
	}

	public unsafe UHitEffectManager? HitEffectManager
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UHitEffectManager>((void**)(NativePtr + __PropertyOffset_HitEffectManager));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_HitEffectManager), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKscBulletManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKscBulletManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static UKscBulletManager? GetInstance()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKscBulletManager>(__GetInstance_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyInstance();

	public static UKscBulletManager? CreateInstance(UObject? Outer)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKscBulletManager>(__CreateInstance_Internal(Outer?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInstance_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateInstance_Internal(nint Outer);

	static UKscBulletManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBullet.KscBulletManager");
	}

	protected UKscBulletManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
