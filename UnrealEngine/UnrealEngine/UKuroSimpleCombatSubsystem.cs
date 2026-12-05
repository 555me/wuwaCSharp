using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KuroSimpleCombatSubsystem")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 72)]
public class UKuroSimpleCombatSubsystem : UGameInstanceSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KuroSimpleCombatSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KscWorld;

	internal static int __PropertyOffset_OldKscWorld;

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

	public unsafe UKSC_World? OldKscWorld
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_World>((void**)(NativePtr + __PropertyOffset_OldKscWorld));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OldKscWorld), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSimpleCombatSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSimpleCombatSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public UKSC_World? GetKSCWorld()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKSC_World>(__GetKSCWorld_Internal(NativePtr));
	}

	public void DestroyWorld()
	{
		__DestroyWorld_Internal(NativePtr);
	}

	public void DestoryWorld()
	{
		__DestoryWorld_Internal(NativePtr);
	}

	public UKSC_World? CreateWorld(TSubclassOf<UKSC_World> WorldClass = default(TSubclassOf<UKSC_World>))
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKSC_World>(__CreateWorld_Internal(NativePtr, WorldClass._NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetKSCWorld_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyWorld_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestoryWorld_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateWorld_Internal(nint @this, nint WorldClass);

	static UKuroSimpleCombatSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KuroSimpleCombatSubsystem");
	}

	protected UKuroSimpleCombatSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
