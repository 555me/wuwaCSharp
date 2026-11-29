#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroFastCollision.KuroFastCollisionSubsystem")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public class UKuroFastCollisionSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroFastCollision.KuroFastCollisionSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LiveAlgorithms;

	private TSet<UKuroFastCollisionAlgorithm>? _LiveAlgorithms;

	public TSet<UKuroFastCollisionAlgorithm> LiveAlgorithms
	{
		get
		{
			FastCheckIsValid();
			return _LiveAlgorithms ?? (_LiveAlgorithms = new TSet<UKuroFastCollisionAlgorithm>(NativePtr + __PropertyOffset_LiveAlgorithms, this));
		}
		set
		{
			LiveAlgorithms.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroFastCollisionSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroFastCollisionSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static UKuroFastCollisionSubsystem? Get(UObject? WorldContextObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroFastCollisionSubsystem>(__Get_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	public void DestroyAlgorithm(UKuroFastCollisionAlgorithm? Algorithm)
	{
		__DestroyAlgorithm_Internal(NativePtr, Algorithm?.NativePtr ?? IntPtr.Zero);
	}

	public UKuroFastCollisionAlgorithm? CreateAlgorithm(TSubclassOf<UKuroFastCollisionAlgorithm> AlgorithmClass, bool bTickEnabled = true)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroFastCollisionAlgorithm>(__CreateAlgorithm_Internal(NativePtr, AlgorithmClass._NativePtr, bTickEnabled));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Get_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyAlgorithm_Internal(nint @this, nint Algorithm);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateAlgorithm_Internal(nint @this, nint AlgorithmClass, bool bTickEnabled);

	static UKuroFastCollisionSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroFastCollision.KuroFastCollisionSubsystem");
	}

	protected UKuroFastCollisionSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
