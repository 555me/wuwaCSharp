using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBullet.BulletHitWorldEntityManager")]
[UnrealStructLayout(512, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 512)]
public class UBulletHitWorldEntityManager : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBullet.BulletHitWorldEntityManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_HitEffectManager;

	internal static int __PropertyOffset_BulletWorld;

	internal static int __PropertyOffset_BulletHitWorldEntityBridge;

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

	public unsafe UBulletHitWorldEntityBridge? BulletHitWorldEntityBridge
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBulletHitWorldEntityBridge>((void**)(NativePtr + __PropertyOffset_BulletHitWorldEntityBridge));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BulletHitWorldEntityBridge), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBulletHitWorldEntityManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBulletHitWorldEntityManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetEntityIgnoreEnemyBullet(int EntityId, bool bIgnoreEnemyBullet)
	{
		__SetEntityIgnoreEnemyBullet_Internal(NativePtr, EntityId, bIgnoreEnemyBullet);
	}

	public void SetEntityIgnoreBullet(int EntityId, bool bIgnoreBullet)
	{
		__SetEntityIgnoreBullet_Internal(NativePtr, EntityId, bIgnoreBullet);
	}

	public void SetEntityDying(int EntityId, bool bDying)
	{
		__SetEntityDying_Internal(NativePtr, EntityId, bDying);
	}

	public void SetEntityCanDodge(int EntityId, bool bCanDodge)
	{
		__SetEntityCanDodge_Internal(NativePtr, EntityId, bCanDodge);
	}

	public void SetEntityCamp(int EntityId, int Camp)
	{
		__SetEntityCamp_Internal(NativePtr, EntityId, Camp);
	}

	public void SetBulletHitWorldEntityBridge(UBulletHitWorldEntityBridge? Bridge)
	{
		__SetBulletHitWorldEntityBridge_Internal(NativePtr, Bridge?.NativePtr ?? IntPtr.Zero);
	}

	public void GetOperationList(ref TArray<FBulletHitWorldEntityOperation>? OutOperationList)
	{
		__GetOperationList_Internal(NativePtr, (OutOperationList ?? new TArray<FBulletHitWorldEntityOperation>()).NativePtr);
	}

	public static UBulletHitWorldEntityManager? GetInstance()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UBulletHitWorldEntityManager>(__GetInstance_Internal());
	}

	public bool GetEntityIgnoreEnemyBullet(int EntityId)
	{
		return __GetEntityIgnoreEnemyBullet_Internal(NativePtr, EntityId);
	}

	public bool GetEntityIgnoreBullet(int EntityId)
	{
		return __GetEntityIgnoreBullet_Internal(NativePtr, EntityId);
	}

	public bool GetEntityDying(int EntityId)
	{
		return __GetEntityDying_Internal(NativePtr, EntityId);
	}

	public bool GetEntityCanDodge(int EntityId)
	{
		return __GetEntityCanDodge_Internal(NativePtr, EntityId);
	}

	public UBulletHitWorldEntityBridge? GetBulletHitWorldEntityBridge()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UBulletHitWorldEntityBridge>(__GetBulletHitWorldEntityBridge_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyInstance();

	public static UBulletHitWorldEntityManager? CreateInstance(UObject? Outer)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UBulletHitWorldEntityManager>(__CreateInstance_Internal(Outer?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEntityIgnoreEnemyBullet_Internal(nint @this, int EntityId, bool bIgnoreEnemyBullet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEntityIgnoreBullet_Internal(nint @this, int EntityId, bool bIgnoreBullet);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEntityDying_Internal(nint @this, int EntityId, bool bDying);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEntityCanDodge_Internal(nint @this, int EntityId, bool bCanDodge);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEntityCamp_Internal(nint @this, int EntityId, int Camp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBulletHitWorldEntityBridge_Internal(nint @this, nint Bridge);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetOperationList_Internal(nint @this, nint OutOperationList);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInstance_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetEntityIgnoreEnemyBullet_Internal(nint @this, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetEntityIgnoreBullet_Internal(nint @this, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetEntityDying_Internal(nint @this, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetEntityCanDodge_Internal(nint @this, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBulletHitWorldEntityBridge_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateInstance_Internal(nint Outer);

	static UBulletHitWorldEntityManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBullet.BulletHitWorldEntityManager");
	}

	protected UBulletHitWorldEntityManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
