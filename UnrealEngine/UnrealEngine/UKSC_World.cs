#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_World")]
[UnrealStructLayout(2240, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2240)]
public class UKSC_World : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_World";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Entities_;

	private TArray<AKSC_Entity>? _Entities_;

	internal static int __PropertyOffset_EntityIdMap;

	private TMap<int, AKSC_Entity>? _EntityIdMap;

	internal static int __PropertyOffset_DeadEntities_;

	private TArray<AKSC_Entity>? _DeadEntities_;

	internal static int __PropertyOffset_ShowHeadUIEntities_;

	private TArray<AKSC_Entity>? _ShowHeadUIEntities_;

	internal static int __PropertyOffset_ToRemoveEntities_;

	private TArray<AKSC_Entity>? _ToRemoveEntities_;

	internal static int __PropertyOffset_ToAddEntities_;

	private TArray<AKSC_Entity>? _ToAddEntities_;

	internal static int __PropertyOffset_ToAddLandFire_;

	private TArray<FKSC_LandFireContext>? _ToAddLandFire_;

	internal static int __PropertyOffset_RenderActorMap_;

	private TMap<AKSC_Entity, AActor>? _RenderActorMap_;

	internal static int __PropertyOffset_AttributeIdsWithMax;

	private TMap<EKSC_AttrType, EKSC_AttrType>? _AttributeIdsWithMax;

	internal static int __PropertyOffset_AttributeEffectiveDamageType;

	private TMap<EKSC_AttrType, int>? _AttributeEffectiveDamageType;

	internal static int __PropertyOffset_OnKSCBatchRemoveAfter;

	private FOnKSCBatchRemoveAfter? _OnKSCBatchRemoveAfter;

	internal static int __PropertyOffset_OnKSCLandFireSpawn;

	private FOnKSCLandFireSpawn? _OnKSCLandFireSpawn;

	internal static int __PropertyOffset_OnKSCEntitySpawn;

	private FOnKSCEntitySpawn? _OnKSCEntitySpawn;

	internal static int __PropertyOffset_OnKSCEntitySummon;

	private FOnKSCEntitySummon? _OnKSCEntitySummon;

	internal static int __PropertyOffset_HeadUiHandleClassMap;

	private TMap<EKSC_HeadUiType, UClass>? _HeadUiHandleClassMap;

	internal static int __PropertyOffset_DamageHandler;

	internal static int __PropertyOffset_PoolHelper_;

	private TSet<UObject>? _PoolHelper_;

	internal static int __PropertyOffset_LoadedBuffDa;

	private TMap<UKSC_DA_Buff, int>? _LoadedBuffDa;

	internal static int __PropertyOffset_LoadedEntityDa;

	private TMap<UKSC_DA_Entity, int>? _LoadedEntityDa;

	internal static int __PropertyOffset_LoadedSkillDa;

	private TMap<UKSC_DA_Skill, int>? _LoadedSkillDa;

	internal static int __PropertyOffset_DamageData;

	internal static int __PropertyOffset_BuffData;

	internal static int __PropertyOffset_BroadcastBuffIdSet;

	private TSet<int>? _BroadcastBuffIdSet;

	internal static int __PropertyOffset_SceneMovement;

	internal static int __PropertyOffset_KFCAlgorithm;

	public TArray<AKSC_Entity> Entities_
	{
		get
		{
			FastCheckIsValid();
			return _Entities_ ?? (_Entities_ = new TArray<AKSC_Entity>(NativePtr + __PropertyOffset_Entities_, this));
		}
		set
		{
			Entities_.CopyAssign(value);
		}
	}

	public TMap<int, AKSC_Entity> EntityIdMap
	{
		get
		{
			FastCheckIsValid();
			return _EntityIdMap ?? (_EntityIdMap = new TMap<int, AKSC_Entity>(NativePtr + __PropertyOffset_EntityIdMap, this));
		}
		set
		{
			EntityIdMap.CopyAssign(value);
		}
	}

	public TArray<AKSC_Entity> DeadEntities_
	{
		get
		{
			FastCheckIsValid();
			return _DeadEntities_ ?? (_DeadEntities_ = new TArray<AKSC_Entity>(NativePtr + __PropertyOffset_DeadEntities_, this));
		}
		set
		{
			DeadEntities_.CopyAssign(value);
		}
	}

	public TArray<AKSC_Entity> ShowHeadUIEntities_
	{
		get
		{
			FastCheckIsValid();
			return _ShowHeadUIEntities_ ?? (_ShowHeadUIEntities_ = new TArray<AKSC_Entity>(NativePtr + __PropertyOffset_ShowHeadUIEntities_, this));
		}
		set
		{
			ShowHeadUIEntities_.CopyAssign(value);
		}
	}

	public TArray<AKSC_Entity> ToRemoveEntities_
	{
		get
		{
			FastCheckIsValid();
			return _ToRemoveEntities_ ?? (_ToRemoveEntities_ = new TArray<AKSC_Entity>(NativePtr + __PropertyOffset_ToRemoveEntities_, this));
		}
		set
		{
			ToRemoveEntities_.CopyAssign(value);
		}
	}

	public TArray<AKSC_Entity> ToAddEntities_
	{
		get
		{
			FastCheckIsValid();
			return _ToAddEntities_ ?? (_ToAddEntities_ = new TArray<AKSC_Entity>(NativePtr + __PropertyOffset_ToAddEntities_, this));
		}
		set
		{
			ToAddEntities_.CopyAssign(value);
		}
	}

	public TArray<FKSC_LandFireContext> ToAddLandFire_
	{
		get
		{
			FastCheckIsValid();
			return _ToAddLandFire_ ?? (_ToAddLandFire_ = new TArray<FKSC_LandFireContext>(NativePtr + __PropertyOffset_ToAddLandFire_, this));
		}
		set
		{
			ToAddLandFire_.CopyAssign(value);
		}
	}

	public TMap<AKSC_Entity, AActor> RenderActorMap_
	{
		get
		{
			FastCheckIsValid();
			return _RenderActorMap_ ?? (_RenderActorMap_ = new TMap<AKSC_Entity, AActor>(NativePtr + __PropertyOffset_RenderActorMap_, this));
		}
		set
		{
			RenderActorMap_.CopyAssign(value);
		}
	}

	public TMap<EKSC_AttrType, EKSC_AttrType> AttributeIdsWithMax
	{
		get
		{
			FastCheckIsValid();
			return _AttributeIdsWithMax ?? (_AttributeIdsWithMax = new TMap<EKSC_AttrType, EKSC_AttrType>(NativePtr + __PropertyOffset_AttributeIdsWithMax, this));
		}
		set
		{
			AttributeIdsWithMax.CopyAssign(value);
		}
	}

	public TMap<EKSC_AttrType, int> AttributeEffectiveDamageType
	{
		get
		{
			FastCheckIsValid();
			return _AttributeEffectiveDamageType ?? (_AttributeEffectiveDamageType = new TMap<EKSC_AttrType, int>(NativePtr + __PropertyOffset_AttributeEffectiveDamageType, this));
		}
		set
		{
			AttributeEffectiveDamageType.CopyAssign(value);
		}
	}

	public FOnKSCBatchRemoveAfter OnKSCBatchRemoveAfter
	{
		get
		{
			FastCheckIsValid();
			return _OnKSCBatchRemoveAfter ?? (_OnKSCBatchRemoveAfter = new FOnKSCBatchRemoveAfter(NativePtr + __PropertyOffset_OnKSCBatchRemoveAfter, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnKSCBatchRemoveAfter, value?.NativePtr ?? 0);
		}
	}

	public FOnKSCLandFireSpawn OnKSCLandFireSpawn
	{
		get
		{
			FastCheckIsValid();
			return _OnKSCLandFireSpawn ?? (_OnKSCLandFireSpawn = new FOnKSCLandFireSpawn(NativePtr + __PropertyOffset_OnKSCLandFireSpawn, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnKSCLandFireSpawn, value?.NativePtr ?? 0);
		}
	}

	public FOnKSCEntitySpawn OnKSCEntitySpawn
	{
		get
		{
			FastCheckIsValid();
			return _OnKSCEntitySpawn ?? (_OnKSCEntitySpawn = new FOnKSCEntitySpawn(NativePtr + __PropertyOffset_OnKSCEntitySpawn, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnKSCEntitySpawn, value?.NativePtr ?? 0);
		}
	}

	public FOnKSCEntitySummon OnKSCEntitySummon
	{
		get
		{
			FastCheckIsValid();
			return _OnKSCEntitySummon ?? (_OnKSCEntitySummon = new FOnKSCEntitySummon(NativePtr + __PropertyOffset_OnKSCEntitySummon, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnKSCEntitySummon, value?.NativePtr ?? 0);
		}
	}

	public TMap<EKSC_HeadUiType, UClass> HeadUiHandleClassMap
	{
		get
		{
			FastCheckIsValid();
			return _HeadUiHandleClassMap ?? (_HeadUiHandleClassMap = new TMap<EKSC_HeadUiType, UClass>(NativePtr + __PropertyOffset_HeadUiHandleClassMap, this));
		}
		set
		{
			HeadUiHandleClassMap.CopyAssign(value);
		}
	}

	public unsafe UKSC_DamageHandler? DamageHandler
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_DamageHandler>((void**)(NativePtr + __PropertyOffset_DamageHandler));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DamageHandler), value);
		}
	}

	public TSet<UObject> PoolHelper_
	{
		get
		{
			FastCheckIsValid();
			return _PoolHelper_ ?? (_PoolHelper_ = new TSet<UObject>(NativePtr + __PropertyOffset_PoolHelper_, this));
		}
		set
		{
			PoolHelper_.CopyAssign(value);
		}
	}

	public TMap<UKSC_DA_Buff, int> LoadedBuffDa
	{
		get
		{
			FastCheckIsValid();
			return _LoadedBuffDa ?? (_LoadedBuffDa = new TMap<UKSC_DA_Buff, int>(NativePtr + __PropertyOffset_LoadedBuffDa, this));
		}
		set
		{
			LoadedBuffDa.CopyAssign(value);
		}
	}

	public TMap<UKSC_DA_Entity, int> LoadedEntityDa
	{
		get
		{
			FastCheckIsValid();
			return _LoadedEntityDa ?? (_LoadedEntityDa = new TMap<UKSC_DA_Entity, int>(NativePtr + __PropertyOffset_LoadedEntityDa, this));
		}
		set
		{
			LoadedEntityDa.CopyAssign(value);
		}
	}

	public TMap<UKSC_DA_Skill, int> LoadedSkillDa
	{
		get
		{
			FastCheckIsValid();
			return _LoadedSkillDa ?? (_LoadedSkillDa = new TMap<UKSC_DA_Skill, int>(NativePtr + __PropertyOffset_LoadedSkillDa, this));
		}
		set
		{
			LoadedSkillDa.CopyAssign(value);
		}
	}

	public unsafe UKSC_DamageId? DamageData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_DamageId>((void**)(NativePtr + __PropertyOffset_DamageData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DamageData), value);
		}
	}

	public unsafe UKSC_BuffId? BuffData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_BuffId>((void**)(NativePtr + __PropertyOffset_BuffData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BuffData), value);
		}
	}

	public TSet<int> BroadcastBuffIdSet
	{
		get
		{
			FastCheckIsValid();
			return _BroadcastBuffIdSet ?? (_BroadcastBuffIdSet = new TSet<int>(NativePtr + __PropertyOffset_BroadcastBuffIdSet, this));
		}
		set
		{
			BroadcastBuffIdSet.CopyAssign(value);
		}
	}

	public unsafe UKSC_SceneMovement? SceneMovement
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_SceneMovement>((void**)(NativePtr + __PropertyOffset_SceneMovement));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SceneMovement), value);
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

	public UKSC_World()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_World(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetWorldTimeDilation(float NewTimeDilation)
	{
		__SetWorldTimeDilation_Internal(NativePtr, NewTimeDilation);
	}

	public void SetWorldBounds(UKSC_DA_WorldBounds? DAWorldBounds)
	{
		__SetWorldBounds_Internal(NativePtr, DAWorldBounds?.NativePtr ?? IntPtr.Zero);
	}

	public void SetWorldAttr(EKSC_WorldAttrType Type, int Value)
	{
		__SetWorldAttr_Internal(NativePtr, Type, Value);
	}

	public void SetObstacleSegments(TArray<FKSC_Segment>? InObstacleSegments)
	{
		__SetObstacleSegments_Internal(NativePtr, (InObstacleSegments ?? new TArray<FKSC_Segment>()).NativePtr);
	}

	public void SetKFCAlgorithm(UKuroFastCollisionAlgorithm? Algorithm)
	{
		__SetKFCAlgorithm_Internal(NativePtr, Algorithm?.NativePtr ?? IntPtr.Zero);
	}

	public void SetHitContextTextData(UKSC_DA_HitContextText? InDataAsset)
	{
		__SetHitContextTextData_Internal(NativePtr, InDataAsset?.NativePtr ?? IntPtr.Zero);
	}

	public void SetDamageHandler(TSubclassOf<UKSC_DamageHandler> HandlerClass)
	{
		__SetDamageHandler_Internal(NativePtr, HandlerClass._NativePtr);
	}

	public void SetBroadcastBuffIdList(in TArray<int>? InBuffIdList)
	{
		__SetBroadcastBuffIdList_Internal(NativePtr, (InBuffIdList ?? new TArray<int>()).NativePtr);
	}

	public void RemoveWorldAttrListen(EKSC_WorldAttrType Id, in FDOnKSCWorldAttrChange? InDelegate)
	{
		__RemoveWorldAttrListen_Internal(NativePtr, Id, InDelegate?.NativePtr ?? 0);
	}

	public void RemoveEntityReason(AKSC_Entity? Entity, FName Reason)
	{
		__RemoveEntityReason_Internal(NativePtr, Entity?.NativePtr ?? IntPtr.Zero, Reason);
	}

	public void RemoveEntity(AKSC_Entity? Entity)
	{
		__RemoveEntity_Internal(NativePtr, Entity?.NativePtr ?? IntPtr.Zero);
	}

	public void ModifyWorldAttr(EKSC_WorldAttrType Type, int Value)
	{
		__ModifyWorldAttr_Internal(NativePtr, Type, Value);
	}

	public void InitHeadUiClassMap()
	{
		__InitHeadUiClassMap_Internal(NativePtr);
	}

	public int GetWorldAttr(EKSC_WorldAttrType Type)
	{
		return __GetWorldAttr_Internal(NativePtr, Type);
	}

	public void GetHeadHpInfos(ref TArray<FKSC_HeadHpContext>? HpInfos)
	{
		__GetHeadHpInfos_Internal(NativePtr, (HpInfos ?? new TArray<FKSC_HeadHpContext>()).NativePtr);
	}

	public void GetEntityPositionsEx(ref TArray<FKSC_MiniMapContext>? EntityPositions)
	{
		__GetEntityPositionsEx_Internal(NativePtr, (EntityPositions ?? new TArray<FKSC_MiniMapContext>()).NativePtr);
	}

	public AKSC_Entity? GetEntityById(int EntityId)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AKSC_Entity>(__GetEntityById_Internal(NativePtr, EntityId));
	}

	public UKSC_BuffId? GetBuffData()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKSC_BuffId>(__GetBuffData_Internal(NativePtr));
	}

	public bool Debug_SetEntityTag(int EntityId, in FGameplayTag Attr, int TagCount)
	{
		return __Debug_SetEntityTag_Internal(NativePtr, EntityId, in Attr, TagCount);
	}

	public unsafe bool Debug_SetEntityAttr(int EntityId, in EKSC_AttrType Attr, int Value)
	{
		fixed (EKSC_AttrType* ptr = &Attr)
		{
			void* ptr2 = ptr;
			return __Debug_SetEntityAttr_Internal(NativePtr, EntityId, in Attr, Value);
		}
	}

	public bool Debug_IsEntityAlive(int EntityId)
	{
		return __Debug_IsEntityAlive_Internal(NativePtr, EntityId);
	}

	public bool Debug_GetWorldAttr(ref TMap<EKSC_WorldAttrType, int>? Attr)
	{
		return __Debug_GetWorldAttr_Internal(NativePtr, (Attr ?? new TMap<EKSC_WorldAttrType, int>()).NativeMapPtr);
	}

	public unsafe string Debug_GetOriginalTagName(in FName TagName)
	{
		fixed (FName* ptr = &TagName)
		{
			void* ptr2 = ptr;
			return FString.ToStringAndDeleteNativePtr(__Debug_GetOriginalTagName_Internal(NativePtr, in TagName));
		}
	}

	public bool Debug_GetEntityTags(int EntityId, ref TMap<FGameplayTag, int>? Tags)
	{
		return __Debug_GetEntityTags_Internal(NativePtr, EntityId, (Tags ?? new TMap<FGameplayTag, int>()).NativeMapPtr);
	}

	public bool Debug_GetEntityLockedAttr(int EntityId, ref TMap<EKSC_AttrType, int>? Attr)
	{
		return __Debug_GetEntityLockedAttr_Internal(NativePtr, EntityId, (Attr ?? new TMap<EKSC_AttrType, int>()).NativeMapPtr);
	}

	public bool Debug_GetEntityBuffs(int EntityId, ref TMap<UKSC_DA_Buff, int>? Buffs)
	{
		return __Debug_GetEntityBuffs_Internal(NativePtr, EntityId, (Buffs ?? new TMap<UKSC_DA_Buff, int>()).NativeMapPtr);
	}

	public bool Debug_GetEntityAttr(int EntityId, ref TMap<EKSC_AttrType, int>? Attr)
	{
		return __Debug_GetEntityAttr_Internal(NativePtr, EntityId, (Attr ?? new TMap<EKSC_AttrType, int>()).NativeMapPtr);
	}

	public unsafe AKSC_Entity? D_AddDaEntity(UKSC_DA_Entity? DaEntity, in FTransformDouble Transform, bool InIsPreview = false, int CreatureId = 0)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Transform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AKSC_Entity>(__D_AddDaEntity_Internal(NativePtr, DaEntity?.NativePtr ?? IntPtr.Zero, in reference, InIsPreview, CreatureId));
	}

	public void ClearDecorator()
	{
		__ClearDecorator_Internal(NativePtr);
	}

	public void AssignWorldAttrListen(EKSC_WorldAttrType Id, in FDOnKSCWorldAttrChange? InDelegate)
	{
		__AssignWorldAttrListen_Internal(NativePtr, Id, InDelegate?.NativePtr ?? 0);
	}

	public void AssignLandFireSpawnDelegate(in FOnKSCLandFireSpawn? InDelegate)
	{
		__AssignLandFireSpawnDelegate_Internal(NativePtr, InDelegate?.NativePtr ?? 0);
	}

	public void AssignKSCEntitySummon(in FOnKSCEntitySummon? InDelegate)
	{
		__AssignKSCEntitySummon_Internal(NativePtr, InDelegate?.NativePtr ?? 0);
	}

	public void AssignKSCEntitySpawn(in FOnKSCEntitySpawn? InDelegate)
	{
		__AssignKSCEntitySpawn_Internal(NativePtr, InDelegate?.NativePtr ?? 0);
	}

	public void AssignBatchRemoveDelegate(in FOnKSCBatchRemoveAfter? InDelegate)
	{
		__AssignBatchRemoveDelegate_Internal(NativePtr, InDelegate?.NativePtr ?? 0);
	}

	public unsafe AKSC_Entity? AddDaEntity(UKSC_DA_Entity? DaEntity, in FTransform Transform, bool IsPreview = false, int CreatureId = 0)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = Transform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AKSC_Entity>(__AddDaEntity_Internal(NativePtr, DaEntity?.NativePtr ?? IntPtr.Zero, in reference, IsPreview, CreatureId));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldTimeDilation_Internal(nint @this, float NewTimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldBounds_Internal(nint @this, nint DAWorldBounds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldAttr_Internal(nint @this, EKSC_WorldAttrType Type, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetObstacleSegments_Internal(nint @this, nint InObstacleSegments);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKFCAlgorithm_Internal(nint @this, nint Algorithm);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHitContextTextData_Internal(nint @this, nint InDataAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDamageHandler_Internal(nint @this, nint HandlerClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBroadcastBuffIdList_Internal(nint @this, nint InBuffIdList);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveWorldAttrListen_Internal(nint @this, EKSC_WorldAttrType Id, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveEntityReason_Internal(nint @this, nint Entity, FName Reason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveEntity_Internal(nint @this, nint Entity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ModifyWorldAttr_Internal(nint @this, EKSC_WorldAttrType Type, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitHeadUiClassMap_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetWorldAttr_Internal(nint @this, EKSC_WorldAttrType Type);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetHeadHpInfos_Internal(nint @this, nint HpInfos);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetEntityPositionsEx_Internal(nint @this, nint EntityPositions);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetEntityById_Internal(nint @this, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBuffData_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Debug_SetEntityTag_Internal(nint @this, int EntityId, in FGameplayTag Attr, int TagCount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Debug_SetEntityAttr_Internal(nint @this, int EntityId, in EKSC_AttrType Attr, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Debug_IsEntityAlive_Internal(nint @this, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Debug_GetWorldAttr_Internal(nint @this, nint Attr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Debug_GetOriginalTagName_Internal(nint @this, in FName TagName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Debug_GetEntityTags_Internal(nint @this, int EntityId, nint Tags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Debug_GetEntityLockedAttr_Internal(nint @this, int EntityId, nint Attr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Debug_GetEntityBuffs_Internal(nint @this, int EntityId, nint Buffs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Debug_GetEntityAttr_Internal(nint @this, int EntityId, nint Attr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_AddDaEntity_Internal(nint @this, nint DaEntity, in FTransformDouble Transform, bool InIsPreview, int CreatureId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearDecorator_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AssignWorldAttrListen_Internal(nint @this, EKSC_WorldAttrType Id, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AssignLandFireSpawnDelegate_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AssignKSCEntitySummon_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AssignKSCEntitySpawn_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AssignBatchRemoveDelegate_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddDaEntity_Internal(nint @this, nint DaEntity, in FTransform Transform, bool IsPreview, int CreatureId);

	static UKSC_World()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_World");
	}

	protected UKSC_World(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
