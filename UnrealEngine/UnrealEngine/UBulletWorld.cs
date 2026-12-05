#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.BulletWorld")]
[UnrealStructLayout(1264, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1264)]
public class UBulletWorld : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBulletCore.BulletWorld";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnBulletModifyBuff__DelegateSignature_NativeFunctionPtr;

	public static nint __OnBulletCameraShake__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_StickGroundLineTrace;

	internal static int __PropertyOffset_bFlatGround;

	internal static int __PropertyOffset_GroundZ;

	internal static int __PropertyOffset_ForceUpdateOverlap;

	internal static int __PropertyOffset_OnBulletModifyBuff;

	private FOnBulletModifyBuff? _OnBulletModifyBuff;

	internal static int __PropertyOffset_OnBulletCameraShake;

	private FOnBulletCameraShake? _OnBulletCameraShake;

	internal static int __PropertyOffset_EnableRecycledId;

	internal static int __PropertyOffset_MaxBulletCount;

	internal static int __PropertyOffset_CreateBulletBudgetPerSecondMicroseconds;

	internal static int __PropertyOffset_CreateBulletBudgetBurstSeconds;

	internal static int __PropertyOffset_EnableBulletNoActor;

	internal static int __PropertyOffset_CommonBulletDataTableList;

	private TArray<UDataTable>? _CommonBulletDataTableList;

	internal static int __PropertyOffset_BulletEntityMap;

	private TMap<int, UBulletEntity>? _BulletEntityMap;

	internal static int __PropertyOffset_ObjectHold;

	private TArray<UObject>? _ObjectHold;

	internal static int __PropertyOffset_KFCAlgorithm;

	public unsafe UTraceLineElement? StickGroundLineTrace
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTraceLineElement>((void**)(NativePtr + __PropertyOffset_StickGroundLineTrace));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StickGroundLineTrace), value);
		}
	}

	public unsafe bool bFlatGround
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFlatGround);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFlatGround) = value;
		}
	}

	public unsafe double GroundZ
	{
		get
		{
			return *(double*)(NativePtr + __PropertyOffset_GroundZ);
		}
		set
		{
			*(double*)(NativePtr + __PropertyOffset_GroundZ) = value;
		}
	}

	public unsafe bool ForceUpdateOverlap
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ForceUpdateOverlap);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ForceUpdateOverlap) = value;
		}
	}

	public FOnBulletModifyBuff OnBulletModifyBuff
	{
		get
		{
			FastCheckIsValid();
			return _OnBulletModifyBuff ?? (_OnBulletModifyBuff = new FOnBulletModifyBuff(NativePtr + __PropertyOffset_OnBulletModifyBuff, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnBulletModifyBuff, value?.NativePtr ?? 0);
		}
	}

	public FOnBulletCameraShake OnBulletCameraShake
	{
		get
		{
			FastCheckIsValid();
			return _OnBulletCameraShake ?? (_OnBulletCameraShake = new FOnBulletCameraShake(NativePtr + __PropertyOffset_OnBulletCameraShake, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnBulletCameraShake, value?.NativePtr ?? 0);
		}
	}

	public unsafe bool EnableRecycledId
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableRecycledId);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableRecycledId) = value;
		}
	}

	public unsafe int MaxBulletCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxBulletCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxBulletCount) = value;
		}
	}

	public unsafe int CreateBulletBudgetPerSecondMicroseconds
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CreateBulletBudgetPerSecondMicroseconds);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CreateBulletBudgetPerSecondMicroseconds) = value;
		}
	}

	public unsafe double CreateBulletBudgetBurstSeconds
	{
		get
		{
			return *(double*)(NativePtr + __PropertyOffset_CreateBulletBudgetBurstSeconds);
		}
		set
		{
			*(double*)(NativePtr + __PropertyOffset_CreateBulletBudgetBurstSeconds) = value;
		}
	}

	public unsafe bool EnableBulletNoActor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableBulletNoActor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableBulletNoActor) = value;
		}
	}

	public TArray<UDataTable> CommonBulletDataTableList
	{
		get
		{
			FastCheckIsValid();
			return _CommonBulletDataTableList ?? (_CommonBulletDataTableList = new TArray<UDataTable>(NativePtr + __PropertyOffset_CommonBulletDataTableList, this));
		}
		set
		{
			CommonBulletDataTableList.CopyAssign(value);
		}
	}

	public TMap<int, UBulletEntity> BulletEntityMap
	{
		get
		{
			FastCheckIsValid();
			return _BulletEntityMap ?? (_BulletEntityMap = new TMap<int, UBulletEntity>(NativePtr + __PropertyOffset_BulletEntityMap, this));
		}
		set
		{
			BulletEntityMap.CopyAssign(value);
		}
	}

	public TArray<UObject> ObjectHold
	{
		get
		{
			FastCheckIsValid();
			return _ObjectHold ?? (_ObjectHold = new TArray<UObject>(NativePtr + __PropertyOffset_ObjectHold, this));
		}
		set
		{
			ObjectHold.CopyAssign(value);
		}
	}

	public unsafe UKuroFastCollisionAlgorithm? KFCAlgorithm
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroFastCollisionAlgorithm>((void**)(NativePtr + __PropertyOffset_KFCAlgorithm));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KFCAlgorithm), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBulletWorld()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBulletWorld(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public int SpawnPattern(IBulletContext? PatternContext, UKuroBulletPatternDataAsset? PatternDA)
	{
		FScriptInterface PatternContext2 = new FScriptInterface(PatternContext, PatternContext?.InterfaceOffset() ?? 0);
		return __SpawnPattern_Internal(NativePtr, in PatternContext2, PatternDA?.NativePtr ?? IntPtr.Zero);
	}

	public void SetShowEmitterDebugDraw(bool Value)
	{
		__SetShowEmitterDebugDraw_Internal(NativePtr, Value);
	}

	public void SetShowBulletCollision(bool Value)
	{
		__SetShowBulletCollision_Internal(NativePtr, Value);
	}

	public void SetKFCAlgorithm(UKuroFastCollisionAlgorithm? Algorithm)
	{
		__SetKFCAlgorithm_Internal(NativePtr, Algorithm?.NativePtr ?? IntPtr.Zero);
	}

	public void SetCameraShakeCooldown(double Cooldown)
	{
		__SetCameraShakeCooldown_Internal(NativePtr, Cooldown);
	}

	public void SetBulletGroupMaxCountSingle(int GroupId, int MaxCount)
	{
		__SetBulletGroupMaxCountSingle_Internal(NativePtr, GroupId, MaxCount);
	}

	public unsafe void RegisterCameraShakeConfig(int ShakeKey, string ShakePath)
	{
		FString ShakePath2 = FString.AllocTemp(ShakePath);
		__RegisterCameraShakeConfig_Internal(NativePtr, ShakeKey, in ShakePath2);
		FString.NativeDestruct(&ShakePath2);
	}

	public void RegisterBulletActionClassByTag(FGameplayTag ActionTag, TSubclassOf<UBulletActionBase> ActionClass)
	{
		__RegisterBulletActionClassByTag_Internal(NativePtr, ActionTag, ActionClass._NativePtr);
	}

	public UObject? PoolGet(UClassStackOnlyPtr Cls)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__PoolGet_Internal(NativePtr, Cls._NativePtr));
	}

	public bool InitBulletConfig(UBulletEntity? BulletEntity, long BulletConfigId, UDataTable? OwnerBulletDataTable)
	{
		return __InitBulletConfig_Internal(NativePtr, BulletEntity?.NativePtr ?? IntPtr.Zero, BulletConfigId, OwnerBulletDataTable?.NativePtr ?? IntPtr.Zero);
	}

	public int GetBulletGroupActiveCount(int GroupId)
	{
		return __GetBulletGroupActiveCount_Internal(NativePtr, GroupId);
	}

	public UBulletEntity? GetBulletEntity(int EntityId)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UBulletEntity>(__GetBulletEntity_Internal(NativePtr, EntityId));
	}

	public void EnableFlatGroundByAbovePoint(FVectorDouble AbovePoint)
	{
		__EnableFlatGroundByAbovePoint_Internal(NativePtr, AbovePoint);
	}

	public void EnableFlatGround(double Height)
	{
		__EnableFlatGround_Internal(NativePtr, Height);
	}

	public void DisableFlatGround()
	{
		__DisableFlatGround_Internal(NativePtr);
	}

	public void DestroyPatternsByOwner(AActor? Owner)
	{
		__DestroyPatternsByOwner_Internal(NativePtr, Owner?.NativePtr ?? IntPtr.Zero);
	}

	public void DestroyPattern(int PatternId)
	{
		__DestroyPattern_Internal(NativePtr, PatternId);
	}

	public void DestroyBulletById(int BulletEntityId, bool ClearContext)
	{
		__DestroyBulletById_Internal(NativePtr, BulletEntityId, ClearContext);
	}

	public void DestroyBullet(UBulletEntity? BulletEntity, bool ClearContext)
	{
		__DestroyBullet_Internal(NativePtr, BulletEntity?.NativePtr ?? IntPtr.Zero, ClearContext);
	}

	public void DestroyAllPatterns()
	{
		__DestroyAllPatterns_Internal(NativePtr);
	}

	public void DestroyAllBulletsByOwner(AActor? Owner)
	{
		__DestroyAllBulletsByOwner_Internal(NativePtr, Owner?.NativePtr ?? IntPtr.Zero);
	}

	public int CreateBullet(IBulletContext? BulletContext, long BulletConfigId, in FBulletSpawnParams? SpawnParams)
	{
		FScriptInterface BulletContext2 = new FScriptInterface(BulletContext, BulletContext?.InterfaceOffset() ?? 0);
		return __CreateBullet_Internal(NativePtr, in BulletContext2, BulletConfigId, (SpawnParams ?? new FBulletSpawnParams()).NativePtr);
	}

	public void ClearCommonBulletDataTable()
	{
		__ClearCommonBulletDataTable_Internal(NativePtr);
	}

	public void ClearCameraShakeConfig()
	{
		__ClearCameraShakeConfig_Internal(NativePtr);
	}

	public void AddCommonBulletDataTable(UDataTable? DataTable)
	{
		__AddCommonBulletDataTable_Internal(NativePtr, DataTable?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SpawnPattern_Internal(nint @this, in FScriptInterface PatternContext, nint PatternDA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShowEmitterDebugDraw_Internal(nint @this, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShowBulletCollision_Internal(nint @this, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKFCAlgorithm_Internal(nint @this, nint Algorithm);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCameraShakeCooldown_Internal(nint @this, double Cooldown);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBulletGroupMaxCountSingle_Internal(nint @this, int GroupId, int MaxCount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterCameraShakeConfig_Internal(nint @this, int ShakeKey, in FString ShakePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterBulletActionClassByTag_Internal(nint @this, FGameplayTag ActionTag, nint ActionClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __PoolGet_Internal(nint @this, nint Cls);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __InitBulletConfig_Internal(nint @this, nint BulletEntity, long BulletConfigId, nint OwnerBulletDataTable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetBulletGroupActiveCount_Internal(nint @this, int GroupId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBulletEntity_Internal(nint @this, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableFlatGroundByAbovePoint_Internal(nint @this, FVectorDouble AbovePoint);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableFlatGround_Internal(nint @this, double Height);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DisableFlatGround_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyPatternsByOwner_Internal(nint @this, nint Owner);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyPattern_Internal(nint @this, int PatternId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyBulletById_Internal(nint @this, int BulletEntityId, bool ClearContext);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyBullet_Internal(nint @this, nint BulletEntity, bool ClearContext);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyAllPatterns_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyAllBulletsByOwner_Internal(nint @this, nint Owner);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __CreateBullet_Internal(nint @this, in FScriptInterface BulletContext, long BulletConfigId, nint SpawnParams);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearCommonBulletDataTable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearCameraShakeConfig_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddCommonBulletDataTable_Internal(nint @this, nint DataTable);

	static UBulletWorld()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBulletCore.BulletWorld");
	}

	protected UBulletWorld(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
