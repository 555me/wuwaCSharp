using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.KuroBulletCoreSubsystem")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public class UKuroBulletCoreSubsystem : UGameInstanceSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBulletCore.KuroBulletCoreSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroBulletCoreSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroBulletCoreSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public UBulletWorld? GetBulletWorld()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UBulletWorld>(__GetBulletWorld_Internal(NativePtr));
	}

	public void DestroyWorld()
	{
		__DestroyWorld_Internal(NativePtr);
	}

	public UBulletWorld? CreateWorld()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UBulletWorld>(__CreateWorld_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBulletWorld_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyWorld_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateWorld_Internal(nint @this);

	static UKuroBulletCoreSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBulletCore.KuroBulletCoreSubsystem");
	}

	protected UKuroBulletCoreSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
