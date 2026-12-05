using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class BulletInfo : IStaticVariableResetter
{
	private int Id;

	public BulletEntity? Entity;

	private bool HasCheckedPositionInternal;

	private BulletInitParams? InitParams;

	private BulletDataMain? Config;

	public List<BulletActionInfoBase> ActionInfoList = new List<BulletActionInfoBase>();

	public List<BulletActionInfoBase> NextActionInfoList = new List<BulletActionInfoBase>();

	public List<BulletActionBase> PersistentActionList = new List<BulletActionBase>();

	public BulletActionCenter? ActionCenter;

	public AActor? Actor;

	public BulletActorComponent? ActorComponent;

	public BulletActionLogicComponent? ActionLogicComponent;

	public bool IsInit;

	public bool NeedDestroy;

	public bool IsDestroyByCharSkillEnd;

	public float GenerateTime;

	public int BulletCamp;

	public int ShakeNumbers;

	public bool IsFrozen;

	public float? FrozenTime;

	public bool IsShield;

	private EntityHandle? BaseTransformEntityInternal;

	private bool BaseTransformEntityHasInit;

	public readonly Vector RandomPosOffset = Vector.Create();

	public readonly Vector RandomInitSpeedOffset = Vector.Create();

	private bool IsCacheLocation;

	private bool IsCacheRotation;

	private readonly Vector LocationCache = Vector.Create();

	private readonly Rotator RotationCache = Rotator.Create();

	public readonly Vector InitPosition = Vector.Create();

	private readonly List<int> TagInternal = new List<int>();

	public int CreateFrame;

	public float LiveTimeRatio = 1f;

	public float LiveTimeAddDelta;

	public float LiveTime;

	public float LiveTimeCurHit;

	public bool IsTimeNotEnough;

	public readonly Vector BaseSize = Vector.Create();

	public readonly Vector Size = Vector.Create();

	private readonly Vector CenterLocationInternal = Vector.Create();

	private BulletRayInfo? RayInfoInternal;

	public bool CloseCollision;

	public BulletCollisionInfo CollisionInfo = new BulletCollisionInfo();

	public BulletKuroFastCollisionInfo? KuroFastCollisionInfo;

	private readonly Vector CollisionLocationInternal = Vector.Create();

	public int GetCollisionLocationFrame;

	public bool IsCollisionRelativeLocationZero;

	public bool IsCollisionRelativeRotationModify;

	public bool DeferredConcurrentUpdateTransform;

	public static bool InAfterTick;

	public BulletMoveInfo MoveInfo = new BulletMoveInfo();

	public BulletEffectInfo EffectInfo = new BulletEffectInfo();

	private int AttackerIdInternal;

	private EntityHandle? AttackerInternal;

	private CreatureDataComponent? AttackerCreatureDataCompInternal;

	private BaseActorComponent? AttackerActorCompInternal;

	private BaseSkillComponent? AttackerSkillCompInternal;

	private BaseBuffComponent? AttackerBuffCompInternal;

	private CharacterMoveComponent? AttackerMoveCompInternal;

	private CharacterAudioComponent? AttackerAudioCompInternal;

	private BaseTagComponent? AttackerTagCompInternal;

	public bool IsAutonomousProxy;

	public ECamp AttackerCamp;

	public int AttackerPlayerId;

	public Nullable SkillBoneName;

	public int SkillLevel;

	public int TargetId;

	public int TargetIdLast;

	private EntityHandle? TargetInternal;

	private bool TargetIsEntityInternal;

	private BaseActorComponent? TargetActorCompInternal;

	public BulletInfo? ParentBulletInfo;

	public readonly Vector ParentBulletLastLocation = Vector.Create();

	public bool HasParentBulletLastLocation;

	public List<int>? ChildEntityIds;

	public BulletChildInfo? ChildInfo;

	public int ParentEffect;

	public bool NeedNotifyChildrenWhenDestroy;

	public int HitNumberAll;

	public readonly HashSet<int> EntityHitSet = new HashSet<int>();

	public readonly Dictionary<int, int> EntityHitCount = new Dictionary<int, int>();

	public bool CountByParent;

	public PriorityQueue<TimeScale>? TimeScaleList;

	public Dictionary<int, TimeScale>? TimeScaleMap;

	public int TimeScaleId;

	public int SummonSkillId;

	public int SummonAttackerId;

	public long SummonServerEntityId;

	public long? BornFrameCount;

	public long? PreContextId;

	private long? ContextIdInternal;

	public bool ContextIdSubmitted;

	public readonly Vector BornLocationOffset = Vector.Create();

	public BulletAdditionInfo? AdditionInfo;

	private float DurationInternal;

	public HashSet<string>? ParentIds;

	public int BulletEntityId => Id;

	public bool HasCheckedPosition => HasCheckedPositionInternal;

	public BulletInitParams BulletInitParams => InitParams;

	public Nullable TransformCreate => InitParams.InitialTransform;

	public int BaseVelocityEntityId => InitParams.BaseVelocityId;

	public string BulletRowName => InitParams.BulletRowName;

	public BulletDataMain? BulletDataMain => Config;

	public bool IsTensile
	{
		get
		{
			BulletDataMain? bulletDataMain = BulletDataMain;
			if (bulletDataMain == null)
			{
				return false;
			}
			return bulletDataMain.Move.FollowType == EBulletFollowType.攻击者锁定拉伸;
		}
	}

	public EntityHandle? BaseTransformEntity
	{
		get
		{
			if (!BaseTransformEntityHasInit && BaseTransformEntityInternal == null)
			{
				EntityHandle handle = CharacterModel.Instance.GetHandle(InitParams.BaseTransformId);
				if (handle != null && handle.Valid)
				{
					BaseTransformEntityInternal = handle;
				}
				BaseTransformEntityHasInit = true;
			}
			return BaseTransformEntityInternal;
		}
	}

	public IReadOnlyList<int> Tags => TagInternal;

	public Vector CenterLocation
	{
		get
		{
			ActorComponent.ActorQuatProxy.RotateVector(CollisionInfo.CenterLocalLocation, CenterLocationInternal);
			CenterLocationInternal.AdditionEqual(ActorComponent.ActorLocationProxy);
			return CenterLocationInternal;
		}
	}

	public BulletRayInfo RayInfo
	{
		get
		{
			if (RayInfoInternal == null)
			{
				RayInfoInternal = new BulletRayInfo();
			}
			return RayInfoInternal;
		}
	}

	public FRotator CollisionRotator
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			UPrimitiveComponent? collisionComponent = CollisionInfo.CollisionComponent;
			if (collisionComponent == null)
			{
				return ActorComponent.ActorRotation;
			}
			return ((USceneComponent)collisionComponent).K2_GetComponentRotation();
		}
	}

	public int AttackerId => AttackerIdInternal;

	public EntityHandle? AttackerHandle => AttackerInternal;

	public Entity? Attacker => (Entity?)(object)AttackerInternal?.Entity;

	public CreatureDataComponent? AttackerCreatureDataComp
	{
		get
		{
			if (AttackerCreatureDataCompInternal == null)
			{
				Entity? attacker = Attacker;
				AttackerCreatureDataCompInternal = ((attacker != null) ? attacker.GetComponent<CreatureDataComponent>() : null);
			}
			return AttackerCreatureDataCompInternal;
		}
	}

	public BaseActorComponent? AttackerActorComp
	{
		get
		{
			if (AttackerActorCompInternal == null)
			{
				Entity? attacker = Attacker;
				AttackerActorCompInternal = ((attacker != null) ? attacker.GetComponent<BaseActorComponent>() : null);
			}
			return AttackerActorCompInternal;
		}
	}

	public BaseSkillComponent? AttackerSkillComp
	{
		get
		{
			if (AttackerSkillCompInternal == null)
			{
				Entity? attacker = Attacker;
				AttackerSkillCompInternal = ((attacker != null) ? attacker.GetComponent<BaseSkillComponent>() : null);
			}
			return AttackerSkillCompInternal;
		}
	}

	public BaseBuffComponent? AttackerBuffComp
	{
		get
		{
			if (AttackerBuffCompInternal == null)
			{
				Entity? attacker = Attacker;
				AttackerBuffCompInternal = ((attacker != null) ? attacker.GetComponent<BaseBuffComponent>() : null);
			}
			return AttackerBuffCompInternal;
		}
	}

	public CharacterMoveComponent? AttackerMoveComp
	{
		get
		{
			if (AttackerMoveCompInternal == null)
			{
				Entity? attacker = Attacker;
				AttackerMoveCompInternal = ((attacker != null) ? attacker.GetComponent<CharacterMoveComponent>() : null);
			}
			return AttackerMoveCompInternal;
		}
	}

	public CharacterAudioComponent? AttackerAudioComponent
	{
		get
		{
			if (AttackerAudioCompInternal == null)
			{
				Entity? attacker = Attacker;
				AttackerAudioCompInternal = ((attacker != null) ? attacker.GetComponent<CharacterAudioComponent>() : null);
			}
			return AttackerAudioCompInternal;
		}
	}

	public BaseTagComponent? AttackerTagComponent
	{
		get
		{
			if (AttackerTagCompInternal == null)
			{
				Entity? attacker = Attacker;
				AttackerTagCompInternal = ((attacker != null) ? attacker.GetComponent<BaseTagComponent>() : null);
			}
			return AttackerTagCompInternal;
		}
	}

	public Entity? Target
	{
		get
		{
			if (TargetIsEntityInternal)
			{
				return EntitySystem.Instance.Get(TargetId);
			}
			if (TargetInternal == null)
			{
				return null;
			}
			return (Entity?)(object)TargetInternal?.Entity;
		}
	}

	public BaseActorComponent? TargetActorComp
	{
		get
		{
			if (TargetIsEntityInternal)
			{
				return EntitySystem.Instance.GetComponent<BaseActorComponent>(TargetId);
			}
			if (TargetActorCompInternal == null)
			{
				Entity? target = Target;
				TargetActorCompInternal = ((target != null) ? target.GetComponent<BaseActorComponent>() : null);
			}
			return TargetActorCompInternal;
		}
	}

	public int ParentEntityId => InitParams.ParentId;

	public long? ContextId
	{
		get
		{
			if (!ContextIdSubmitted)
			{
				ReportContextIdNotSubmitted();
			}
			return ContextIdInternal;
		}
		set
		{
			ContextIdInternal = value;
		}
	}

	public long? ContextIdRaw => ContextIdInternal;

	public float Duration
	{
		get
		{
			return DurationInternal;
		}
		set
		{
			DurationInternal = value;
		}
	}

	static BulletInfo()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void CheckedPosition()
	{
		HasCheckedPositionInternal = true;
	}

	public BaseActorComponent? GetBaseVelocityTarget()
	{
		Entity val = EntitySystem.Instance.Get(InitParams.BaseVelocityId);
		if (val == null)
		{
			return null;
		}
		return val.GetComponent<BaseActorComponent>();
	}

	public void SetActorLocation(Vector value)
	{
		if (double.IsNaN(value.X) || double.IsNaN(value.Y) || double.IsNaN(value.Z))
		{
			BulletController.Instance.DestroyBullet(BulletEntityId, summonChild: false);
			return;
		}
		LocationCache.FromUeVector(value);
		IsCacheLocation = true;
	}

	public void SetActorRotation(Rotator value)
	{
		if (float.IsNaN(value.Pitch) || float.IsNaN(value.Yaw) || float.IsNaN(value.Roll))
		{
			BulletController.Instance.DestroyBullet(BulletEntityId, summonChild: false);
			return;
		}
		RotationCache.FromUeRotator(value);
		IsCacheRotation = true;
	}

	public Vector GetActorLocation()
	{
		if (IsCacheLocation)
		{
			return LocationCache;
		}
		return ActorComponent.ActorLocationProxy;
	}

	public Rotator GetActorRotation()
	{
		if (IsCacheRotation)
		{
			return RotationCache;
		}
		return ActorComponent.ActorRotationProxy;
	}

	public void GetActorForward(Vector outVector)
	{
		if (IsCacheRotation)
		{
			RotationCache.Vector(outVector);
		}
		else
		{
			outVector.FromUeVector(ActorComponent.ActorForwardProxy);
		}
	}

	public void ActorRotateVector(Vector inVector, Vector outVector)
	{
		if (IsCacheRotation)
		{
			RotationCache.Quaternion((Quat)null).RotateVector(inVector, outVector);
		}
		else
		{
			ActorComponent.ActorRotationProxy.Quaternion((Quat)null).RotateVector(inVector, outVector);
		}
	}

	public void AddBulletLocalRotator(FRotator newRotator)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ApplyCacheLocationAndRotation();
		ActorComponent.AddBulletLocalRotator(newRotator);
	}

	public void ApplyCacheLocationAndRotation()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (IsCacheLocation)
		{
			if (IsCacheRotation)
			{
				ActorComponent.SetActorLocationAndRotation(LocationCache.ToUeVector(false), RotationCache.ToUeRotator(), GetType().Name);
				IsCacheLocation = false;
				IsCacheRotation = false;
				GetCollisionLocationFrame = 0;
			}
			else
			{
				ActorComponent.SetActorLocation(LocationCache.ToUeVector(false), GetType().Name, sweep: false);
				IsCacheLocation = false;
				GetCollisionLocationFrame = 0;
			}
		}
		else if (IsCacheRotation)
		{
			ActorComponent.SetActorRotation(RotationCache.ToUeRotator(), GetType().Name, sweep: false);
			IsCacheRotation = false;
			GetCollisionLocationFrame = 0;
		}
	}

	public void ClearCacheLocationAndRotation()
	{
		IsCacheLocation = false;
		IsCacheRotation = false;
	}

	public void AddTag(FGameplayTag tag)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		TagInternal.Add(GameplayTagExtensions.TagId(tag));
	}

	public void AddTagId(int tagId)
	{
		TagInternal.Add(tagId);
	}

	public bool HasTag(FGameplayTag newTag)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (TagInternal.Count > 0)
		{
			foreach (int item in TagInternal)
			{
				if (item == GameplayTagExtensions.TagId(newTag))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool HasTagId(int newTagId)
	{
		return TagInternal?.Contains(newTagId) ?? false;
	}

	public Vector GetCollisionLocation(bool checkInAfterTick = true)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (checkInAfterTick && !InAfterTick)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BulletEntityId", BulletEntityId);
			buffer[1] = ("BulletRowName", BulletRowName);
			instance.Error((ELogModule)72, (ELogAuthor)21, "GetCollisionLocation只能在AfterTick中使用", (ReadOnlySpan<(string, object)>)buffer);
			return CollisionLocationInternal;
		}
		if (GetCollisionLocationFrame < Time.Instance.Frame)
		{
			GetCollisionLocationFrame = Time.Instance.Frame;
			if (!IsCollisionRelativeLocationZero && CollisionInfo.CollisionComponent != null)
			{
				Vector collisionLocationInternal = CollisionLocationInternal;
				FVectorDouble val = ((USceneComponent)CollisionInfo.CollisionComponent).D_K2_GetComponentLocation();
				collisionLocationInternal.FromUeVector(ref val);
			}
			else
			{
				CollisionLocationInternal.FromUeVector(ActorComponent.ActorLocationProxy);
			}
		}
		return CollisionLocationInternal;
	}

	private void ClearAttacker()
	{
		AttackerInternal = null;
		AttackerCreatureDataCompInternal = null;
		AttackerActorCompInternal = null;
		AttackerSkillCompInternal = null;
		AttackerBuffCompInternal = null;
		AttackerMoveCompInternal = null;
		AttackerAudioCompInternal = null;
		AttackerTagCompInternal = null;
	}

	public void SetTargetById(int entityId)
	{
		EntityHandle handle = CharacterModel.Instance.GetHandle(entityId);
		if (handle != null && handle.Valid)
		{
			RemoveTargetRemoveEvent();
			TargetId = entityId;
			TargetInternal = handle;
			TargetIsEntityInternal = false;
			TargetActorCompInternal = null;
			AddTargetRemoveEvent();
		}
		else
		{
			ClearTarget();
			Entity val = EntitySystem.Instance.Get(entityId);
			if (val != null && ((ObjectBase)val).Valid)
			{
				TargetId = entityId;
				TargetIsEntityInternal = true;
			}
		}
	}

	public void ClearTarget()
	{
		RemoveTargetRemoveEvent();
		TargetInternal = null;
		TargetId = 0;
		TargetActorCompInternal = null;
		TargetIsEntityInternal = false;
	}

	public BaseActorComponent? GetLockOnTargetDynamic()
	{
		EntityHandle? attackerInternal = AttackerInternal;
		object obj;
		if (attackerInternal == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = attackerInternal.Entity;
			obj = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterLockOnComponent>()?.GetCurrentTarget());
		}
		if (obj == null)
		{
			return null;
		}
		WorldEntity? entity2 = ((EntityHandle)obj).Entity;
		if (entity2 == null)
		{
			return null;
		}
		return ((Entity)entity2).GetComponent<BaseActorComponent>();
	}

	private void ReportContextIdNotSubmitted()
	{
	}

	public void Init(BulletInitParams initParams, BulletDataMain config)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		InitParams = initParams;
		Config = config;
		ActionInfoList.Clear();
		NextActionInfoList.Clear();
		PersistentActionList.Clear();
		AttackerIdInternal = ((ObjectBase)(InitParams.Owner?)).Id ?? 0;
		AttackerInternal = CharacterModel.Instance.GetHandle(AttackerIdInternal);
		IsInit = false;
		NeedDestroy = false;
		ShakeNumbers = 0;
		HitNumberAll = 0;
		GetCollisionLocationFrame = 0;
		SkillBoneName = BulletConstant.Instance.HitCase;
		PreContextId = null;
		ContextId = null;
		ContextIdSubmitted = false;
		if (initParams.LocationOffset.HasValue)
		{
			Vector bornLocationOffset = BornLocationOffset;
			FVector value = initParams.LocationOffset.Value;
			bornLocationOffset.FromUeVector(ref value);
			BornLocationOffset.AdditionEqual(config.Base.BornPosition);
		}
		else
		{
			BornLocationOffset.FromUeVector(config.Base.BornPosition);
		}
		if (PerformanceController.Instance.IsEntityTickPerformanceTest)
		{
			BornFrameCount = UKismetSystemLibrary.GetFrameCount();
		}
	}

	public void InitEntity(BulletEntity entity)
	{
		Entity = entity;
		Id = ((ObjectBase)entity).Id;
	}

	public void Clear()
	{
		Id = 0;
		Entity = null;
		InitParams = null;
		Config = null;
		BulletActionCenter bulletActionCenter = ActionCenter ?? BulletController.Instance.GetActionCenter();
		foreach (BulletActionInfoBase actionInfo in ActionInfoList)
		{
			bulletActionCenter.RecycleBulletActionInfo(actionInfo);
		}
		foreach (BulletActionInfoBase nextActionInfo in NextActionInfoList)
		{
			bulletActionCenter.RecycleBulletActionInfo(nextActionInfo);
		}
		foreach (BulletActionBase persistentAction in PersistentActionList)
		{
			bulletActionCenter.RecycleBulletAction(persistentAction);
		}
		ActionInfoList.Clear();
		NextActionInfoList.Clear();
		PersistentActionList.Clear();
		ActionCenter = null;
		Actor = null;
		ActorComponent = null;
		ActionLogicComponent = null;
		IsInit = false;
		HasCheckedPositionInternal = false;
		NeedDestroy = false;
		IsDestroyByCharSkillEnd = false;
		GenerateTime = 0f;
		BulletCamp = 0;
		BaseTransformEntityInternal = null;
		IsCacheLocation = false;
		IsCacheRotation = false;
		LocationCache.Reset();
		RotationCache.Reset();
		RandomInitSpeedOffset.Reset();
		RandomPosOffset.Reset();
		ShakeNumbers = 0;
		IsFrozen = false;
		FrozenTime = null;
		IsShield = false;
		InitPosition.Reset();
		TagInternal.Clear();
		CreateFrame = 0;
		LiveTimeAddDelta = 0f;
		LiveTime = 0f;
		IsTimeNotEnough = false;
		BaseSize.Reset();
		Size.Reset();
		CenterLocationInternal.Reset();
		CloseCollision = false;
		CollisionLocationInternal.Reset();
		GetCollisionLocationFrame = 0;
		IsCollisionRelativeLocationZero = false;
		IsCollisionRelativeRotationModify = false;
		AttackerIdInternal = 0;
		ClearAttacker();
		IsAutonomousProxy = false;
		AttackerCamp = ECamp.Player;
		AttackerPlayerId = 0;
		SkillBoneName = null;
		SkillLevel = 0;
		ClearTarget();
		TargetIdLast = 0;
		TargetIsEntityInternal = false;
		ParentBulletInfo = null;
		ChildEntityIds = null;
		ParentEffect = 0;
		NeedNotifyChildrenWhenDestroy = false;
		HitNumberAll = 0;
		EntityHitSet.Clear();
		EntityHitCount.Clear();
		CountByParent = false;
		TimeScaleList = null;
		TimeScaleMap = null;
		TimeScaleId = 0;
		SummonSkillId = 0;
		SummonAttackerId = 0;
		SummonServerEntityId = 0L;
		CollisionInfo.Clear();
		KuroFastCollisionInfo?.Clear();
		KuroFastCollisionInfo = null;
		MoveInfo.Clear();
		BulletStaticFunction.DestroyEffect(this);
		EffectInfo.Clear();
		AdditionInfo?.Clear();
		ChildInfo = null;
		RayInfoInternal = null;
		BornLocationOffset.Reset();
		ParentBulletLastLocation.Reset();
		HasParentBulletLastLocation = false;
		DeferredConcurrentUpdateTransform = false;
		ContextId = null;
		PreContextId = null;
		BaseTransformEntityHasInit = false;
		ParentIds = null;
		ContextIdSubmitted = false;
	}

	public void SwapActionInfoList()
	{
		ActionInfoList.Clear();
		if (NextActionInfoList.Count > 0)
		{
			List<BulletActionInfoBase> actionInfoList = ActionInfoList;
			ActionInfoList = NextActionInfoList;
			NextActionInfoList = actionInfoList;
		}
	}

	private void AddTargetRemoveEvent()
	{
		if (TargetInternal != null)
		{
			EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(TargetInternal, EEventName.RemoveEntity, OnTargetRemove);
		}
	}

	private void RemoveTargetRemoveEvent()
	{
		if (TargetInternal != null)
		{
			EventSystem.Instance.RemoveWithTarget((object)TargetInternal, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnTargetRemove));
		}
	}

	private void OnTargetRemove(ERemoveEntityType eRemoveEntityType, EntityHandle entityHandle)
	{
		ClearTarget();
	}

	private static void CheckClear(object obj)
	{
		PropertyInfo[] properties = obj.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.Name == "ContextId" || propertyInfo.Name == "ContextIdRaw")
			{
				continue;
			}
			object value = propertyInfo.GetValue(obj);
			if (value == null)
			{
				continue;
			}
			Type type = value.GetType();
			if ((type == typeof(int) && (int)value == 0) || (type == typeof(bool) && !(bool)value))
			{
				continue;
			}
			if (value is BulletCollisionInfo || value is BulletMoveInfo || value is BulletEffectInfo)
			{
				CheckClear(value);
				continue;
			}
			Vector val = (Vector)((value is Vector) ? value : null);
			if (val != null)
			{
				if (!val.IsZero())
				{
					Log.Instance.Error((ELogModule)72, (ELogAuthor)17, "BulletInfo回收时，Vector没重置", new ReadOnlySpan<(string, object)>(("key", (object)propertyInfo.Name)));
				}
				continue;
			}
			Rotator val2 = (Rotator)((value is Rotator) ? value : null);
			if (val2 != null)
			{
				if (!val2.IsNearlyZero())
				{
					Log.Instance.Error((ELogModule)72, (ELogAuthor)17, "BulletInfo回收时，Rotator没重置", new ReadOnlySpan<(string, object)>(("key", (object)propertyInfo.Name)));
				}
				continue;
			}
			Transform val3 = (Transform)((value is Transform) ? value : null);
			if (val3 != null)
			{
				if (!val3.GetLocation().IsZero() || !val3.GetScale3D().IsZero() || val3.GetRotation().X != 0.0 || val3.GetRotation().Y != 0.0 || val3.GetRotation().Z != 0.0 || val3.GetRotation().W != 1.0)
				{
					Log.Instance.Error((ELogModule)72, (ELogAuthor)17, "BulletInfo回收时，Transform没重置", new ReadOnlySpan<(string, object)>(("key", (object)propertyInfo.Name)));
				}
			}
			else if (value is IList list)
			{
				if (list.Count != 0)
				{
					Log.Instance.Error((ELogModule)72, (ELogAuthor)17, "BulletInfo回收时，Array没清空", new ReadOnlySpan<(string, object)>(("key", (object)propertyInfo.Name)));
				}
			}
			else if (value is IDictionary dictionary)
			{
				if (dictionary.Count != 0)
				{
					Log.Instance.Error((ELogModule)72, (ELogAuthor)17, "BulletInfo回收时，Map没清空", new ReadOnlySpan<(string, object)>(("key", (object)propertyInfo.Name)));
				}
			}
			else if (value is ICollection collection)
			{
				if (collection.Count != 0)
				{
					Log.Instance.Error((ELogModule)72, (ELogAuthor)17, "BulletInfo回收时，Set没清空", new ReadOnlySpan<(string, object)>(("key", (object)propertyInfo.Name)));
				}
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("type", type.Name);
				buffer[1] = ("key", propertyInfo.Name);
				instance.Error((ELogModule)72, (ELogAuthor)17, "BulletInfo回收时，该变量不为undefined", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public void OnTargetInValid()
	{
		switch (BulletDataMain.Move.TrackTarget)
		{
		case EBulletTarget.技能目标:
		case EBulletTarget.攻击者锁定目标静态:
		case EBulletTarget.自定义目标:
		case EBulletTarget.子弹发射者:
		case EBulletTarget.父子弹受击者:
		case EBulletTarget.父子弹目标:
		case EBulletTarget.前台角色锁定目标:
		case EBulletTarget.技能目标前台:
		case EBulletTarget.父子弹位置:
			SetTargetById(0);
			break;
		case EBulletTarget.队伍角色:
		case EBulletTarget.攻击者锁定目标动态:
		case EBulletTarget.外部传入坐标:
			break;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		InAfterTick = false;
	}

	public static void ResetStaticDefaultValue()
	{
		InAfterTick = false;
	}
}
