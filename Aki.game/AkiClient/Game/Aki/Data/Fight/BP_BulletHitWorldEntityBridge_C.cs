using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Fight;

[UnrealObjectPath("/Game/Aki/Data/Fight/BP_BulletHitWorldEntityBridge.BP_BulletHitWorldEntityBridge_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_BulletHitWorldEntityBridge_C : UBulletHitWorldEntityBridge, IUnrealUObject, IUnrealObject
{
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

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetCampRelationship_FunctionParams
	{
		[FieldOffset(0)]
		public int Camp1;

		[FieldOffset(4)]
		public int Camp2;

		[FieldOffset(8)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetCamp_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(4)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __NotifyExistedImmediatelyOperation_FunctionParams
	{
		[FieldOffset(0)]
		public byte Operation;
	}

	public const string __ObjectPath = "/Game/Aki/Data/Fight/BP_BulletHitWorldEntityBridge.BP_BulletHitWorldEntityBridge_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __HasTag_NativeFunctionPtr;

	private static nint __GetCampRelationship_NativeFunctionPtr;

	private static nint __GetCamp_NativeFunctionPtr;

	private static nint __NotifyExistedOperationList_NativeFunctionPtr;

	private static nint __NotifyExistedImmediatelyOperation_NativeFunctionPtr;

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Fight/BP_BulletHitWorldEntityBridge.BP_BulletHitWorldEntityBridge_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_BulletHitWorldEntityBridge_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_BulletHitWorldEntityBridge_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe override bool HasTag(int EntityId, in FGameplayTag Tag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__HasTag_FunctionParams* ptr = (__HasTag_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HasTag_NativeFunctionPtr), (void*)ptr, 1);
		ptr->EntityId = EntityId;
		Unsafe.Write(&ptr->Tag, Tag);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HasTag_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	protected unsafe virtual bool HasTag_Implementation(int EntityId, in FGameplayTag Tag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__HasTag_FunctionParams* ptr = (__HasTag_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HasTag_NativeFunctionPtr), (void*)ptr, 1);
		ptr->EntityId = EntityId;
		Unsafe.Write(&ptr->Tag, Tag);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __HasTag_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe override int GetCampRelationship(int Camp1, int Camp2)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetCampRelationship_FunctionParams* ptr = (__GetCampRelationship_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetCampRelationship_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Camp1 = Camp1;
		ptr->Camp2 = Camp2;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetCampRelationship_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	protected unsafe virtual int GetCampRelationship_Implementation(int Camp1, int Camp2)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetCampRelationship_FunctionParams* ptr = (__GetCampRelationship_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetCampRelationship_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Camp1 = Camp1;
		ptr->Camp2 = Camp2;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __GetCampRelationship_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe override int GetCamp(int EntityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetCamp_FunctionParams* ptr = (__GetCamp_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetCamp_NativeFunctionPtr), (void*)ptr, 1);
		ptr->EntityId = EntityId;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetCamp_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	protected unsafe virtual int GetCamp_Implementation(int EntityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetCamp_FunctionParams* ptr = (__GetCamp_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetCamp_NativeFunctionPtr), (void*)ptr, 1);
		ptr->EntityId = EntityId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __GetCamp_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe override void NotifyExistedOperationList()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __NotifyExistedOperationList_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void NotifyExistedOperationList_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __NotifyExistedOperationList_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void NotifyExistedImmediatelyOperation(in FBulletHitWorldEntityOperation? Operation)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		__NotifyExistedImmediatelyOperation_FunctionParams* ptr = (__NotifyExistedImmediatelyOperation_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__NotifyExistedImmediatelyOperation_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Operation != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FBulletHitWorldEntityOperation.StaticStruct(), (nint)(&ptr->Operation), ((UnrealObject)Operation).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __NotifyExistedImmediatelyOperation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void NotifyExistedImmediatelyOperation_Implementation(in FBulletHitWorldEntityOperation? Operation)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		__NotifyExistedImmediatelyOperation_FunctionParams* ptr = (__NotifyExistedImmediatelyOperation_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__NotifyExistedImmediatelyOperation_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)Operation != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FBulletHitWorldEntityOperation.StaticStruct(), (nint)(&ptr->Operation), ((UnrealObject)Operation).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __NotifyExistedImmediatelyOperation_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_BulletHitWorldEntityBridge_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
