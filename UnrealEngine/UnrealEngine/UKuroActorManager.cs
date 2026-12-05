using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroActorManager")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroActorManager : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __UnregisterComponent_FunctionParams
	{
		[FieldOffset(0)]
		public nint Componet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected ref struct __SpawnActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint WorldContextObject;

		[FieldOffset(8)]
		public TSubclassOf<AActor> ActorClass;

		[FieldOffset(16)]
		public FTransform SpawnTransform;

		[FieldOffset(64)]
		public ESpawnActorCollisionHandlingMethod CollisionHandlingOverride;

		[FieldOffset(72)]
		public nint Owner;

		[FieldOffset(80)]
		public nint Instigator;

		[FieldOffset(88)]
		public bool bAsPoolActor;

		[FieldOffset(96)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ResetUObjectByCDO_FunctionParams
	{
		[FieldOffset(0)]
		public nint Obj;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ResetUberGraph_FunctionParams
	{
		[FieldOffset(0)]
		public nint Obj;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ResetDelegates_FunctionParams
	{
		[FieldOffset(0)]
		public nint Actor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ResetClassPropertyCache_FunctionParams
	{
		[FieldOffset(0)]
		public UClassStackOnlyPtr Class;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ResetActorToDefault_FunctionParams
	{
		[FieldOffset(0)]
		public nint Actor;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IsPooledActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint Actor;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsActorPoolEnable_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetResourceSizeBytes_FunctionParams
	{
		[FieldOffset(0)]
		public nint Actor;

		[FieldOffset(8)]
		public bool isExclusive;

		[FieldOffset(12)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetDummySequence_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAllAcquiredComponents_FunctionParams
	{
		[FieldOffset(0)]
		public nint Actor;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __DestroyActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint Actor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __D_SpawnActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint WorldContextObject;

		[FieldOffset(8)]
		public TSubclassOf<AActor> ActorClass;

		[FieldOffset(16)]
		public FTransformDouble SpawnTransform;

		[FieldOffset(80)]
		public ESpawnActorCollisionHandlingMethod CollisionHandlingOverride;

		[FieldOffset(88)]
		public nint Owner;

		[FieldOffset(96)]
		public nint Instigator;

		[FieldOffset(104)]
		public bool bAsPoolActor;

		[FieldOffset(112)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ClearAcquiredComponents_FunctionParams
	{
		[FieldOffset(0)]
		public nint Actor;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __CalcUObjectMemory_FunctionParams
	{
		[FieldOffset(0)]
		public nint Object;

		[FieldOffset(8)]
		public bool bIsGetDepends;

		[FieldOffset(12)]
		public int __Result;
	}

	public new const string __ObjectPath = "/Script/KuroUtility.KuroActorManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __UnregisterComponent_NativeFunctionPtr;

	private static nint __SpawnActor_NativeFunctionPtr;

	private static nint __ResetUObjectByCDO_NativeFunctionPtr;

	private static nint __ResetUberGraph_NativeFunctionPtr;

	private static nint __ResetDelegates_NativeFunctionPtr;

	private static nint __ResetClassPropertyCache_NativeFunctionPtr;

	private static nint __ResetActorToDefault_NativeFunctionPtr;

	private static nint __IsPooledActor_NativeFunctionPtr;

	private static nint __IsActorPoolEnable_NativeFunctionPtr;

	private static nint __InitActorManager_NativeFunctionPtr;

	private static nint __GetResourceSizeBytes_NativeFunctionPtr;

	private static nint __GetDummySequence_NativeFunctionPtr;

	private static nint __GetAllAcquiredComponents_NativeFunctionPtr;

	private static nint __DestroyActor_NativeFunctionPtr;

	private static nint __D_SpawnActor_NativeFunctionPtr;

	private static nint __ClearAcquiredComponents_NativeFunctionPtr;

	private static nint __Clear_NativeFunctionPtr;

	private static nint __CalcUObjectMemory_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroActorManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroActorManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void UnregisterComponent(UActorComponent? Componet)
	{
		__UnregisterComponent_FunctionParams* ptr = (__UnregisterComponent_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UnregisterComponent_NativeFunctionPtr, ptr);
		ptr->Componet = Componet?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UnregisterComponent_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static AActor? SpawnActor(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, in FTransform SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride = ESpawnActorCollisionHandlingMethod.Undefined, AActor? Owner = null, APawn? Instigator = null, bool bAsPoolActor = false)
	{
		__SpawnActor_FunctionParams* ptr = (__SpawnActor_FunctionParams*)(((long)stackalloc byte[127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SpawnActor_NativeFunctionPtr, ptr);
		ptr->WorldContextObject = WorldContextObject?.NativePtr ?? IntPtr.Zero;
		ptr->ActorClass = ActorClass;
		ptr->SpawnTransform = SpawnTransform;
		ptr->CollisionHandlingOverride = CollisionHandlingOverride;
		ptr->Owner = Owner?.NativePtr ?? IntPtr.Zero;
		ptr->Instigator = Instigator?.NativePtr ?? IntPtr.Zero;
		ptr->bAsPoolActor = bAsPoolActor;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SpawnActor_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe static void ResetUObjectByCDO(UObject? Obj)
	{
		__ResetUObjectByCDO_FunctionParams* ptr = (__ResetUObjectByCDO_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ResetUObjectByCDO_NativeFunctionPtr, ptr);
		ptr->Obj = Obj?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ResetUObjectByCDO_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ResetUberGraph(UObject? Obj)
	{
		__ResetUberGraph_FunctionParams* ptr = (__ResetUberGraph_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ResetUberGraph_NativeFunctionPtr, ptr);
		ptr->Obj = Obj?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ResetUberGraph_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ResetDelegates(AActor? Actor)
	{
		__ResetDelegates_FunctionParams* ptr = (__ResetDelegates_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ResetDelegates_NativeFunctionPtr, ptr);
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ResetDelegates_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ResetClassPropertyCache(UClassStackOnlyPtr Class)
	{
		__ResetClassPropertyCache_FunctionParams* ptr = (__ResetClassPropertyCache_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ResetClassPropertyCache_NativeFunctionPtr, ptr);
		ptr->Class = Class;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ResetClassPropertyCache_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool ResetActorToDefault(AActor? Actor)
	{
		__ResetActorToDefault_FunctionParams* ptr = (__ResetActorToDefault_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ResetActorToDefault_NativeFunctionPtr, ptr);
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ResetActorToDefault_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsPooledActor(AActor? Actor)
	{
		__IsPooledActor_FunctionParams* ptr = (__IsPooledActor_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsPooledActor_NativeFunctionPtr, ptr);
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsPooledActor_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsActorPoolEnable()
	{
		__IsActorPoolEnable_FunctionParams* ptr = (__IsActorPoolEnable_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsActorPoolEnable_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsActorPoolEnable_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void InitActorManager()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __InitActorManager_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static int GetResourceSizeBytes(AActor? Actor, bool isExclusive = true)
	{
		__GetResourceSizeBytes_FunctionParams* ptr = (__GetResourceSizeBytes_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetResourceSizeBytes_NativeFunctionPtr, ptr);
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		ptr->isExclusive = isExclusive;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetResourceSizeBytes_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static ULevelSequence? GetDummySequence()
	{
		__GetDummySequence_FunctionParams* ptr = (__GetDummySequence_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetDummySequence_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetDummySequence_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe static TArray<string> GetAllAcquiredComponents(AActor? Actor)
	{
		__GetAllAcquiredComponents_FunctionParams* ptr = (__GetAllAcquiredComponents_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAllAcquiredComponents_NativeFunctionPtr, ptr);
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAllAcquiredComponents_NativeFunctionPtr, ptr);
		TArray<string> result = new TArray<string>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetAllAcquiredComponents_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void DestroyActor(AActor? Actor)
	{
		__DestroyActor_FunctionParams* ptr = (__DestroyActor_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DestroyActor_NativeFunctionPtr, ptr);
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DestroyActor_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static AActor? D_SpawnActor(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, in FTransformDouble SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride = ESpawnActorCollisionHandlingMethod.Undefined, AActor? Owner = null, APawn? Instigator = null, bool bAsPoolActor = false)
	{
		__D_SpawnActor_FunctionParams* ptr = (__D_SpawnActor_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__D_SpawnActor_NativeFunctionPtr, ptr);
		ptr->WorldContextObject = WorldContextObject?.NativePtr ?? IntPtr.Zero;
		ptr->ActorClass = ActorClass;
		ptr->SpawnTransform = SpawnTransform;
		ptr->CollisionHandlingOverride = CollisionHandlingOverride;
		ptr->Owner = Owner?.NativePtr ?? IntPtr.Zero;
		ptr->Instigator = Instigator?.NativePtr ?? IntPtr.Zero;
		ptr->bAsPoolActor = bAsPoolActor;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __D_SpawnActor_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe static bool ClearAcquiredComponents(AActor? Actor)
	{
		__ClearAcquiredComponents_FunctionParams* ptr = (__ClearAcquiredComponents_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ClearAcquiredComponents_NativeFunctionPtr, ptr);
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearAcquiredComponents_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void Clear()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Clear_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static int CalcUObjectMemory(UObject? Object, bool bIsGetDepends = false)
	{
		__CalcUObjectMemory_FunctionParams* ptr = (__CalcUObjectMemory_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CalcUObjectMemory_NativeFunctionPtr, ptr);
		ptr->Object = Object?.NativePtr ?? IntPtr.Zero;
		ptr->bIsGetDepends = bIsGetDepends;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CalcUObjectMemory_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UKuroActorManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroActorManager");
	}

	protected UKuroActorManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
