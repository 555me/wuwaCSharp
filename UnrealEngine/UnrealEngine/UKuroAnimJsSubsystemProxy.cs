using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroAnimJsSubsystemProxy")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAnimJsSubsystemProxy : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroAnimJsSubsystemProxy";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAnimJsSubsystemProxy()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAnimJsSubsystemProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void UnregisterUpdateAnimInfoFunction(UGameInstance? World)
	{
		__UnregisterUpdateAnimInfoFunction_Internal(World?.NativePtr ?? IntPtr.Zero);
	}

	public static void UnregisterEntity(UGameInstance? World, int EntityId)
	{
		__UnregisterEntity_Internal(World?.NativePtr ?? IntPtr.Zero, EntityId);
	}

	public static void RegisterUpdateNpcInfoCsFunction(UGameInstance? World, FUpdateAnimInfoDelegate? UpdateAnimInfoCsFunction)
	{
		__RegisterUpdateNpcInfoCsFunction_Internal(World?.NativePtr ?? IntPtr.Zero, UpdateAnimInfoCsFunction?.NativePtr ?? 0);
	}

	public static void RegisterUpdateMonsterInfoCsFunction(UGameInstance? World, FUpdateAnimInfoDelegate? UpdateAnimInfoCsFunction)
	{
		__RegisterUpdateMonsterInfoCsFunction_Internal(World?.NativePtr ?? IntPtr.Zero, UpdateAnimInfoCsFunction?.NativePtr ?? 0);
	}

	public static void RegisterUpdateAnimInfoCsFunction(UGameInstance? World, FUpdateAnimInfoDelegate? UpdateAnimInfoCsFunction)
	{
		__RegisterUpdateAnimInfoCsFunction_Internal(World?.NativePtr ?? IntPtr.Zero, UpdateAnimInfoCsFunction?.NativePtr ?? 0);
	}

	public static void RegisterEntity(UGameInstance? World, int EntityId)
	{
		__RegisterEntity_Internal(World?.NativePtr ?? IntPtr.Zero, EntityId);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterUpdateAnimInfoFunction_Internal(nint World);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterEntity_Internal(nint World, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterUpdateNpcInfoCsFunction_Internal(nint World, nint UpdateAnimInfoCsFunction);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterUpdateMonsterInfoCsFunction_Internal(nint World, nint UpdateAnimInfoCsFunction);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterUpdateAnimInfoCsFunction_Internal(nint World, nint UpdateAnimInfoCsFunction);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterEntity_Internal(nint World, int EntityId);

	static UKuroAnimJsSubsystemProxy()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroAnimJsSubsystemProxy");
	}

	protected UKuroAnimJsSubsystemProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
