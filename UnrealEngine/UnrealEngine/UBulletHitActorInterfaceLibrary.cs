using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.BulletHitActorInterfaceLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UBulletHitActorInterfaceLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.BulletHitActorInterfaceLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBulletHitActorInterfaceLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBulletHitActorInterfaceLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void Execute_OnBulletHit(UObject? Object, int BulletEntityId, FVector HitPoint)
	{
		__Execute_OnBulletHit_Internal(Object?.NativePtr ?? IntPtr.Zero, BulletEntityId, HitPoint);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Execute_OnBulletHit_Internal(nint Object, int BulletEntityId, FVector HitPoint);

	static UBulletHitActorInterfaceLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.BulletHitActorInterfaceLibrary");
	}

	protected UBulletHitActorInterfaceLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
