using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGamePartition.GamePartition")]
[UnrealStructLayout(712, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 712)]
public class UGamePartition : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGamePartition.GamePartition";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UGamePartition()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGamePartition(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Remove(AActor? Actor)
	{
		__Remove_Internal(NativePtr, Actor?.NativePtr ?? IntPtr.Zero);
	}

	public TArray<FGamePartitionObject> RangeQuery(in FVectorDouble QueryOrigin, double QuerySphereRadius, int QueryType, int QuerySubType = 0, bool bConsiderObjectPosition = true)
	{
		return new TArray<FGamePartitionObject>(__RangeQuery_Internal(NativePtr, in QueryOrigin, QuerySphereRadius, QueryType, QuerySubType, bConsiderObjectPosition), null);
	}

	public void K2_Remove(int ID)
	{
		__K2_Remove_Internal(NativePtr, ID);
	}

	public TArray<FGamePartitionObject> K2_RangeQueryWithBounds(in FBox QueryBounds, int QueryType, int QuerySubType = 0, bool bConsiderObjectPosition = true)
	{
		return new TArray<FGamePartitionObject>(__K2_RangeQueryWithBounds_Internal(NativePtr, in QueryBounds, QueryType, QuerySubType, bConsiderObjectPosition), null);
	}

	public void K2_Insert(int ID, AActor? Actor, int Type, int SubType = 0, bool bUseActorBounds = false)
	{
		__K2_Insert_Internal(NativePtr, ID, Actor?.NativePtr ?? IntPtr.Zero, Type, SubType, bUseActorBounds);
	}

	public int Insert(AActor? Actor, int Type)
	{
		return __Insert_Internal(NativePtr, Actor?.NativePtr ?? IntPtr.Zero, Type);
	}

	public int AllocateNewID()
	{
		return __AllocateNewID_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Remove_Internal(nint @this, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RangeQuery_Internal(nint @this, in FVectorDouble QueryOrigin, double QuerySphereRadius, int QueryType, int QuerySubType, bool bConsiderObjectPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_Remove_Internal(nint @this, int ID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __K2_RangeQueryWithBounds_Internal(nint @this, in FBox QueryBounds, int QueryType, int QuerySubType, bool bConsiderObjectPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_Insert_Internal(nint @this, int ID, nint Actor, int Type, int SubType, bool bUseActorBounds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __Insert_Internal(nint @this, nint Actor, int Type);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AllocateNewID_Internal(nint @this);

	static UGamePartition()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGamePartition.GamePartition");
	}

	protected UGamePartition(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
