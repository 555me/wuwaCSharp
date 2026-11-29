using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBullet.BulletHitWorldEntityBridge")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UBulletHitWorldEntityBridge : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __NotifyExistedImmediatelyOperation_FunctionParams
	{
		[FieldOffset(0)]
		public byte Operation;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __HasTag_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(4)]
		public FGameplayTag Tag;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetCampRelationship_FunctionParams
	{
		[FieldOffset(0)]
		public int Camp1;

		[FieldOffset(4)]
		public int Camp2;

		[FieldOffset(8)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetCamp_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(4)]
		public int __Result;
	}

	public new const string __ObjectPath = "/Script/KuroBullet.BulletHitWorldEntityBridge";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBulletHitWorldEntityBridge()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBulletHitWorldEntityBridge(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void NotifyExistedOperationList()
	{
		__NotifyExistedOperationList_Internal(NativePtr);
	}

	public virtual void NotifyExistedImmediatelyOperation(in FBulletHitWorldEntityOperation? Operation)
	{
		__NotifyExistedImmediatelyOperation_Internal(NativePtr, (Operation ?? new FBulletHitWorldEntityOperation()).NativePtr);
	}

	public virtual bool HasTag(int EntityId, in FGameplayTag Tag)
	{
		return __HasTag_Internal(NativePtr, EntityId, in Tag);
	}

	public virtual int GetCampRelationship(int Camp1, int Camp2)
	{
		return __GetCampRelationship_Internal(NativePtr, Camp1, Camp2);
	}

	public virtual int GetCamp(int EntityId)
	{
		return __GetCamp_Internal(NativePtr, EntityId);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NotifyExistedOperationList_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NotifyExistedImmediatelyOperation_Internal(nint @this, nint Operation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasTag_Internal(nint @this, int EntityId, in FGameplayTag Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetCampRelationship_Internal(nint @this, int Camp1, int Camp2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetCamp_Internal(nint @this, int EntityId);

	static UBulletHitWorldEntityBridge()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBullet.BulletHitWorldEntityBridge");
	}

	protected UBulletHitWorldEntityBridge(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
