using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroFastCollision.KuroFastCollisionAlgorithm")]
[UnrealStructLayout(120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 120)]
public class UKuroFastCollisionAlgorithm : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroFastCollision.KuroFastCollisionAlgorithm";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroFastCollisionAlgorithm()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroFastCollisionAlgorithm(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetAgentChannelAndMask(UObject? Agent, ECollisionChannel NewChannel, int NewQueryMask)
	{
		__SetAgentChannelAndMask_Internal(NativePtr, Agent?.NativePtr ?? IntPtr.Zero, NewChannel, NewQueryMask);
	}

	public void Remove(UObject? Agent)
	{
		__Remove_Internal(NativePtr, Agent?.NativePtr ?? IntPtr.Zero);
	}

	public void GetOverlappingAgents(UObject? Agent, ref TArray<UObject>? OverlappingAgents)
	{
		__GetOverlappingAgents_Internal(NativePtr, Agent?.NativePtr ?? IntPtr.Zero, (OverlappingAgents ?? new TArray<UObject>()).NativePtr);
	}

	public void Clear()
	{
		__Clear_Internal(NativePtr);
	}

	public void Add(UObject? Agent)
	{
		__Add_Internal(NativePtr, Agent?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAgentChannelAndMask_Internal(nint @this, nint Agent, TEnumAsByte<ECollisionChannel> NewChannel, int NewQueryMask);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Remove_Internal(nint @this, nint Agent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetOverlappingAgents_Internal(nint @this, nint Agent, nint OverlappingAgents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Clear_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Add_Internal(nint @this, nint Agent);

	static UKuroFastCollisionAlgorithm()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroFastCollision.KuroFastCollisionAlgorithm");
	}

	protected UKuroFastCollisionAlgorithm(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
