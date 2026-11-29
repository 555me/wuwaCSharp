using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using AkiClient.Game.Aki.Core.Fight.Bullet;
using AkiClient.Game.Aki.Data.Fight;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Typing;
using Google.Protobuf;
using UnrealEngine;

[Model(0)]
public class BulletModel : ModelBase
{
	private readonly OrderedDictionary<int, BulletEntity> BulletEntityMap = new OrderedDictionary<int, BulletEntity>();

	[StaticVariableRuleIgnore]
	private static readonly int MaxBulletEntitySetCacheCount;

	private readonly List<OrderedSet<BulletEntity>> BulletEntitySets = new List<OrderedSet<BulletEntity>>();

	private readonly Dictionary<int, OrderedSet<BulletEntity>> AttackerBullet = new Dictionary<int, OrderedSet<BulletEntity>>();

	private readonly HashSet<int> NeedDestroyBullets = new HashSet<int>();

	private BulletCommonDataAsset_C? CommonConfig;

	public DefaultBulletSceneInteraction_C? DefaultBulletSceneInteraction;

	public int PatternHandleIdGen;

	private int OnHitMaterialDelayMsInternal;

	private bool OpenHitMaterialInternal = true;

	[StaticVariableRuleIgnore]
	private static readonly Stat BulletPreloadStat;

	private readonly Dictionary<int, bool> MapBulletHit = new Dictionary<int, bool>();

	[StaticVariableRuleIgnore]
	private static readonly Stat BulletCreateEntityStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat BulletClearDestroyedStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat BulletRecycleBulletEntityStat;

	private readonly Dictionary<int, Dictionary<int, int>> HandleToEntityIdDict = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<int, ActiveBulletHandle> EntityIdToHandleDict = new Dictionary<int, ActiveBulletHandle>();

	private readonly Dictionary<string, int> MapCustomKey = new Dictionary<string, int>();

	private readonly Dictionary<string, int> CustomBulletAttacker = new Dictionary<string, int>();

	private readonly HashSet<int> PatternOwnerEntityIds = new HashSet<int>();

	private readonly Dictionary<int, bool> MapAttackerDrawCollision = new Dictionary<int, bool>();

	private readonly Dictionary<int, bool> MapAttackerDrawTrace = new Dictionary<int, bool>();

	public HashSet<EHitAnim>? SelfAdaptBeHitAnim;

	public HashSet<EHitAnim>? HeavyHitAnim;

	public EHitAnim[]? Index2LightHitAnimMap;

	public EHitAnim[]? Index2HeavyHitAnimMap;

	private readonly HashSet<int> BulletEntityDestroyWhenPlot = new HashSet<int>();

	private bool PlotPlaying;

	public Dictionary<int, BulletPersistentTimeScale> PersistentTimeScaleMap = new Dictionary<int, BulletPersistentTimeScale>();

	public int PersistentTimeScaleId;

	private long SceneBulletOwnerIdInternal;

	public bool IsSceneBulletOwnerCreated;

	private WaitEntityTask? WaitSceneBulletOwnerTask;

	private CustomPromise<bool>? PreloadPromise;

	private Dictionary<int, HashSet<long>>? SummonerSummonedCreatureDataIds;

	private Dictionary<long, int>? SummonedCreatureDataIdToSummoner;

	private UBulletWorld? KuroBulletWorldInternal;

	private UKscBulletManager? KscBulletManager;

	private UBulletHitWorldEntityManager? BulletHitWorldEntityManager;

	private UBulletHitWorldEntityBridge? BulletHitWorldEntityBridge;

	private readonly TimeLimit TimeLimit = new TimeLimit((long?)1000L);

	private TArray<FBulletHitWorldEntityOperation> OperationList = new TArray<FBulletHitWorldEntityOperation>();

	private readonly Queue<FBulletHitWorldEntityOperation> PendingOperationQueue = new Queue<FBulletHitWorldEntityOperation>(4);

	private static BulletModel? _Instance;

	public int OnHitMaterialMsDelay => OnHitMaterialDelayMsInternal;

	public bool OpenHitMaterial
	{
		get
		{
			return OpenHitMaterialInternal;
		}
		set
		{
			Log.Instance.Info((ELogModule)74, (ELogAuthor)21, "Set Bullet Func OpenHitMaterial", new ReadOnlySpan<(string, object)>(("val", (object)value)));
			OpenHitMaterialInternal = value;
		}
	}

	public TArray<TEnumAsByte<EObjectTypeQuery>> ObjectTypeTakeAim => CommonConfig.TakeAim;

	public TArray<TEnumAsByte<EObjectTypeQuery>> ObjectTypeObstacles => CommonConfig.Obstacles;

	public TArray<TEnumAsByte<EObjectTypeQuery>> ObjectTypeHitPoint => CommonConfig.HitPoint;

	public long SceneBulletOwnerId
	{
		get
		{
			return SceneBulletOwnerIdInternal;
		}
		set
		{
			SceneBulletOwnerIdInternal = value;
		}
	}

	public static BulletModel Instance => _Instance;

	public OrderedDictionary<int, BulletEntity> GetBulletEntityMap()
	{
		return BulletEntityMap;
	}

	public BulletEntity? GetBulletEntityById(int id)
	{
		BulletEntityMap.TryGetValue(id, out BulletEntity value);
		return value;
	}

	public IReadOnlyCollection<BulletEntity>? GetBulletSetByAttacker(int attackerEntityId)
	{
		AttackerBullet.TryGetValue(attackerEntityId, out OrderedSet<BulletEntity> value);
		return (IReadOnlyCollection<BulletEntity>?)value;
	}

	public IEnumerable<OrderedSet<BulletEntity>> GetAttackerBulletIterator()
	{
		return AttackerBullet.Values;
	}

	public IEnumerable<int> GetAttackers()
	{
		return AttackerBullet.Keys;
	}

	protected override bool OnInit()
	{
		ResourceSystem.Instance.LoadAsync<BulletCommonDataAsset_C>("/Game/Aki/Data/Fight/BulletDataAsset/DA_CommonBullet.DA_CommonBullet", (Action<BulletCommonDataAsset_C, string>)((BulletCommonDataAsset_C? result, string path) =>
		{
			CommonConfig = result;
			OnHitMaterialDelayMsInternal = (int)(result.OnHitMaterialDelay * 1000f);
		}), 100, "js_undefined");
		for (int num = 0; num < MaxBulletEntitySetCacheCount; num++)
		{
			BulletEntitySets.Add(new OrderedSet<BulletEntity>());
		}
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, OnPlotStart);
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotEnd);
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		InitBulletVictimPerformData();
		SummonerSummonedCreatureDataIds = new Dictionary<int, HashSet<long>>();
		SummonedCreatureDataIdToSummoner = new Dictionary<long, int>();
		return true;
	}

	private void OnWorldDone()
	{
		BulletActorPool.Preload();
		BulletConfig.Instance.PreloadCommonWhitelist();
		OrderedSet<BulletEntity>.WarmUp();
	}

	public bool IsBulletHit(int entityId)
	{
		bool value;
		return MapBulletHit.TryGetValue(entityId, out value) & value;
	}

	private void OnBulletHit(HitInformation hitData, IAttributeSet? attackerAttribute)
	{
		MapBulletHit[hitData.BulletEntityId] = true;
	}

	private void ClearBulletEntities()
	{
		foreach (BulletEntity value in BulletEntityMap.Values)
		{
			BulletPool.RecycleBulletEntity(value);
		}
		BulletEntityMap.Clear();
		foreach (OrderedSet<BulletEntity> value2 in AttackerBullet.Values)
		{
			value2.Clear();
			BulletEntitySets.Add(value2);
		}
		AttackerBullet.Clear();
		HandleToEntityIdDict.Clear();
		EntityIdToHandleDict.Clear();
	}

	protected override bool OnLeaveLevel()
	{
		ClearBulletEntities();
		BulletActorPool.Clear();
		BulletTraceElementPool.Clear();
		BulletMoveInfo.StickGroundLineTrace = null;
		BulletMoveInfo.StickWaterLineTrace = null;
		BulletMoveInfo.StickWaterSphereTrace = null;
		ClearPersistentTimeScale();
		SceneBulletOwnerId = 0L;
		ClearWaitSceneBulletOwnerTask();
		ForceDestroyKuroBulletWorld();
		StopKscBullet();
		return true;
	}

	protected override bool OnChangeMode()
	{
		ClearBulletEntities();
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(OnPlotStart));
		EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotEnd));
		EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		DefaultBulletSceneInteraction = null;
		CommonConfig = null;
		BulletActorPool.Clear();
		BulletTraceElementPool.Clear();
		MapCustomKey.Clear();
		CustomBulletAttacker.Clear();
		PatternOwnerEntityIds.Clear();
		BulletEntitySets.Clear();
		ClearBulletVictimPerformData();
		SceneBulletOwnerId = 0L;
		ClearWaitSceneBulletOwnerTask();
		SummonerSummonedCreatureDataIds?.Clear();
		SummonerSummonedCreatureDataIds = null;
		SummonedCreatureDataIdToSummoner?.Clear();
		SummonedCreatureDataIdToSummoner = null;
		PatternHandleIdGen = 0;
		ForceDestroyKuroBulletWorld();
		StopKscBullet();
		return true;
	}

	public BulletEntity? CreateBullet(Entity owner, string bulletRowName, Nullable initialTransform, Nullable initTargetLocation, int skillId = 0, int? parentId = null, bool fromRemote = false, int targetId = 0, int? baseTransformId = null, int? baseVelocityId = null, Vector? size = null, BulletDataMain? bulletData = null, EBulletSyncType syncType = EBulletSyncType.Local, long? contextId = null, long? skillContextId = null, EBulletCreateSource source = (EBulletCreateSource)0, Nullable locationOffset = null, Nullable beginRotatorOffset = null, IVector? randomPosOffset = null, IVector? randomInitSpeedOffset = null, ISkillBattleContext? battleContext = null, HashSet<string>? parentIds = null, EBulletCreateSource createSource = EBulletCreateSource.Others, string trackTargetSocket = "")
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsBulletDestroyWhenPlot(bulletRowName);
		if (PlotPlaying & flag)
		{
			return null;
		}
		if (owner == null || !((ObjectBase)owner).Valid)
		{
			if (BulletConstant.Instance.OpenCreateLog)
			{
				Log.Instance.Info((ELogModule)74, (ELogAuthor)5, "BulletModel.InitBullet 中止，攻击者已不存在", new ReadOnlySpan<(string, object)>(("子弹名称:", (object)bulletRowName)));
			}
			return null;
		}
		BulletDataMain bulletDataMain = bulletData ?? BulletConfig.Instance.GetBulletData(owner, bulletRowName);
		if (bulletDataMain == null)
		{
			return null;
		}
		if (!fromRemote)
		{
			BaseTagComponent component = owner.GetComponent<BaseTagComponent>();
			int[] bornForbidTagIds = bulletDataMain.Base.BornForbidTagIds;
			if (bornForbidTagIds != null)
			{
				int[] array = bornForbidTagIds;
				foreach (int tagId in array)
				{
					if (component.HasTag(tagId))
					{
						if (BulletConstant.Instance.OpenCreateLog)
						{
							BulletLog.Debug(true, (ELogAuthor)21, owner, "BulletModel.InitBullet中止 攻击者存在该子弹禁止生成Tag ", null, ("子弹名称:", (object)bulletRowName));
						}
						return null;
					}
				}
			}
			int[] bornRequireTagIds = bulletDataMain.Base.BornRequireTagIds;
			if (bornRequireTagIds != null)
			{
				int[] array = bornRequireTagIds;
				foreach (int tagId2 in array)
				{
					if (!component.HasTag(tagId2))
					{
						if (BulletConstant.Instance.OpenCreateLog)
						{
							BulletLog.Debug(true, (ELogAuthor)21, owner, "BulletModel.InitBullet中止 攻击者不存在该子弹生成所需Tag", null, ("子弹名称:", (object)bulletRowName));
						}
						return null;
					}
				}
			}
		}
		Nullable trackTargetSocketName = FNameUtil.GetDynamicFName(trackTargetSocket);
		if (trackTargetSocketName.HasValue && FNameUtil.IsNothing(trackTargetSocketName.Value))
		{
			trackTargetSocketName = null;
		}
		BulletInitParams initParams = new BulletInitParams(owner, bulletRowName, initialTransform, initTargetLocation, skillId, parentId.GetValueOrDefault(), targetId, (bulletDataMain.Base.BornPositionStandard != EPositionStandard.父子弹或外部位置 && bulletDataMain.Base.BornPositionStandard != EPositionStandard.世界位置) ? baseTransformId.GetValueOrDefault() : 0, baseVelocityId.GetValueOrDefault(), size, fromRemote, syncType, contextId, skillContextId, source, locationOffset, beginRotatorOffset, battleContext, createSource, trackTargetSocketName);
		BulletEntity bulletEntity = BulletPool.CreateBulletEntity();
		if (bulletEntity == null || !((ObjectBase)bulletEntity).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("子弹创建者:", owner.GetComponent<BaseActorComponent>()?.Owner);
			buffer[1] = ("子弹名称:", bulletRowName);
			instance.Error((ELogModule)74, (ELogAuthor)5, "BulletModel.InitBullet error, 子弹创建 失败!", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		BulletInfo bulletInfo = bulletEntity.GetBulletInfo();
		if (parentIds != null)
		{
			_ = BulletConstant.Instance.OpenCreateLog;
			if (parentIds.Contains(bulletRowName))
			{
				CombatLog instance2 = CombatLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("父子弹链", string.Join(",", parentIds));
				buffer2[1] = ("当前子弹", bulletRowName);
				instance2.Error(CombatLog.EDebugModule.Bullet, owner, "父子弹链中存在当前子弹ID", buffer2);
				return null;
			}
			if (bulletInfo.ParentIds != null)
			{
				foreach (string parentId2 in parentIds)
				{
					bulletInfo.ParentIds.Add(parentId2);
				}
			}
			else
			{
				bulletInfo.ParentIds = parentIds;
			}
		}
		if (fromRemote)
		{
			if (randomPosOffset != null)
			{
				bulletInfo.RandomPosOffset.FromUeVector(randomPosOffset);
			}
			if (randomInitSpeedOffset != null)
			{
				bulletInfo.RandomInitSpeedOffset.FromUeVector(randomInitSpeedOffset);
			}
		}
		bulletInfo.Init(initParams, bulletDataMain);
		bulletInfo.InitEntity(bulletEntity);
		bulletInfo.ActionCenter = ((bulletDataMain.SpecialActionOverrides != null) ? BulletController.Instance.GetActionCenter().GetVariant(bulletDataMain.SpecialActionOverrides) : BulletController.Instance.GetActionCenter());
		BulletEntityMap[((ObjectBase)bulletEntity).Id] = bulletEntity;
		if (BulletConstant.Instance.OpenCreateLog)
		{
			BulletLog.Debug(false, (ELogAuthor)17, (Entity?)null, "创建子弹", bulletInfo, default(ReadOnlySpan<(string, object)>));
		}
		int attackerId = bulletInfo.AttackerId;
		if (AttackerBullet.TryGetValue(attackerId, out OrderedSet<BulletEntity> value))
		{
			value.Add(bulletEntity);
		}
		else
		{
			OrderedSet<BulletEntity> val = ((BulletEntitySets.Count > 0) ? BulletEntitySets[BulletEntitySets.Count - 1] : new OrderedSet<BulletEntity>());
			if (BulletEntitySets.Count > 0)
			{
				BulletEntitySets.RemoveAt(BulletEntitySets.Count - 1);
			}
			AttackerBullet[attackerId] = val;
			val.Add(bulletEntity);
		}
		InitAddition(owner, bulletRowName, bulletInfo);
		EntitySystem.Instance.Start((Entity)(object)bulletEntity);
		EntitySystem.Instance.Activate((Entity)(object)bulletEntity);
		EntitySystem.Instance.PostActive((Entity)(object)bulletEntity);
		BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.InitBullet);
		if (flag)
		{
			BulletEntityDestroyWhenPlot.Add(((ObjectBase)bulletEntity).Id);
		}
		return bulletEntity;
	}

	private void InitAddition(Entity owner, string bulletRowName, BulletInfo bulletInfo)
	{
		ExtraEffectManager extraEffectManager = owner.GetComponent<CharacterBuffComponent>()?.BuffEffectManager;
		if (extraEffectManager == null)
		{
			return;
		}
		IEnumerable<AdditionBulletSize> enumerable = extraEffectManager.FilterById<AdditionBulletSize>(EExtraEffectId.AdditionBulletSize);
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		foreach (AdditionBulletSize item in enumerable)
		{
			(float, float, float)? bulletSizeScale = item.GetBulletSizeScale(bulletRowName);
			if (bulletSizeScale.HasValue)
			{
				num += bulletSizeScale.Value.Item1;
				num2 += bulletSizeScale.Value.Item2;
				num3 += bulletSizeScale.Value.Item3;
			}
		}
		IEnumerable<AdditionBulletDuration> enumerable2 = extraEffectManager.FilterById<AdditionBulletDuration>(EExtraEffectId.AdditionBulletDuration);
		float num4 = 0f;
		foreach (AdditionBulletDuration item2 in enumerable2)
		{
			num4 += item2.GetBulletDuration(bulletRowName);
		}
		IEnumerable<AdditionBulletInterval> enumerable3 = extraEffectManager.FilterById<AdditionBulletInterval>(EExtraEffectId.AdditionBulletInterval);
		float num5 = 0f;
		foreach (AdditionBulletInterval item3 in enumerable3)
		{
			num5 += item3.GetBulletInterval(bulletRowName);
		}
		bool flag = num == 0f && num2 == 0f && num3 == 0f;
		if (!flag || num4 != 0f || num5 != 0f)
		{
			BulletAdditionInfo bulletAdditionInfo = new BulletAdditionInfo();
			bulletAdditionInfo.Init();
			if (!flag)
			{
				bulletAdditionInfo.SizeScale.Set((double)num, (double)num2, (double)num3);
				bulletAdditionInfo.SizeScale.AdditionEqual(Vector.OneVectorProxy);
			}
			bulletAdditionInfo.DurationAddition = num4;
			bulletAdditionInfo.IntervalScale = 1f + num5;
			bulletInfo.AdditionInfo = bulletAdditionInfo;
		}
	}

	public void DestroyBullet(int id, bool summonChild, EBulletDestroyReason destroyReason = EBulletDestroyReason.Normal, bool destroyEffectImmediately = false)
	{
		if (!BulletEntityMap.TryGetValue(id, out BulletEntity value))
		{
			return;
		}
		BulletInfo bulletInfo = value.GetBulletInfo();
		CombatMessageModel.Instance.OnBulletRemoved(bulletInfo.BulletInitParams.SkillContextId, bulletInfo.ContextIdRaw);
		if (!bulletInfo.NeedDestroy)
		{
			bulletInfo.NeedDestroy = true;
			if (BulletConstant.Instance.OpenDestroyLog)
			{
				BulletLog.Error(true, (ELogAuthor)21, bulletInfo.Attacker, "销毁子弹开始", bulletInfo, default(ReadOnlySpan<(string, object)>));
			}
			else if (BulletConstant.Instance.OpenCreateLog)
			{
				BulletLog.Debug(true, (ELogAuthor)21, bulletInfo.Attacker, "销毁子弹开始", bulletInfo, default(ReadOnlySpan<(string, object)>));
			}
			_ = bulletInfo.BulletRowName;
			BulletActionInfoDestroyBullet bulletActionInfoDestroyBullet = BulletController.Instance.GetActionCenter().CreateBulletActionInfo(EBulletAction.DestroyBullet) as BulletActionInfoDestroyBullet;
			bulletActionInfoDestroyBullet.SummonChild = summonChild;
			bulletActionInfoDestroyBullet.DestroyReason = destroyReason;
			bulletActionInfoDestroyBullet.DestroyEffectImmediately = destroyEffectImmediately;
			NeedDestroyBullets.Add(id);
			BulletController.Instance.GetActionRunner().AddAction(bulletInfo, bulletActionInfoDestroyBullet);
		}
	}

	public void DestroyAllBullet(bool summonChild = false)
	{
		foreach (int key in BulletEntityMap.Keys)
		{
			DestroyBullet(key, summonChild);
		}
	}

	public void ClearDestroyedBullets()
	{
		foreach (int needDestroyBullet in NeedDestroyBullets)
		{
			if (!BulletEntityMap.TryGetValue(needDestroyBullet, out BulletEntity value))
			{
				continue;
			}
			BulletInfo bulletInfo = value.GetBulletInfo();
			int attackerId = bulletInfo.AttackerId;
			if (!AttackerBullet.TryGetValue(attackerId, out OrderedSet<BulletEntity> value2))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("子弹创建者Id:", attackerId);
				buffer[1] = ("子弹:", value);
				instance.Warn((ELogModule)74, (ELogAuthor)5, "BulletModel.DestroyBullet Warn, 获取被销毁子弹所在集合 失败！ ", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				value2.Remove(value);
				if (value2.Count == 0)
				{
					AttackerBullet.Remove(attackerId);
					BulletEntitySets.Add(value2);
				}
			}
			ActiveBulletHandle bulletHandleById = GetBulletHandleById(needDestroyBullet);
			if (bulletHandleById != null)
			{
				DestroyBulletPush val = DestroyBulletPush.Create();
				val.Handle = bulletHandleById;
				CombatNet.Instance.Send((EPushMessageId)17832, bulletInfo.Attacker, (IMessage)(object)val);
				if (BulletConstant.Instance.OpenCreateLog)
				{
					BulletLog.Debug(false, (ELogAuthor)21, (Entity?)null, "销毁子弹 发送协议", bulletInfo, default(ReadOnlySpan<(string, object)>));
				}
				DeregisterBullet(bulletHandleById);
			}
			if (BulletConstant.Instance.OpenCreateLog)
			{
				Entity? attacker = bulletInfo.Attacker;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("BulletId", bulletInfo.BulletRowName);
				buffer2[1] = ("EntityId", bulletInfo.BulletEntityId);
				BulletLog.Debug(gasDebug: true, (ELogAuthor)21, attacker, "销毁子弹完成", null, buffer2);
			}
			BulletEntityMap.Remove(needDestroyBullet);
			BulletPool.RecycleBulletEntity(value);
		}
		NeedDestroyBullets.Clear();
	}

	public TArray<TEnumAsByte<EObjectTypeQuery>>? GetFastMoveTrace(string profileName, string bulletRowName)
	{
		switch (profileName)
		{
		case "Bullet_Type1":
			return CommonConfig.FastMoveTraceBullet_Type1;
		case "Bullet_Type2":
			return CommonConfig?.FastMoveTraceBullet_Type2;
		case "Bullet_Type3":
			return CommonConfig?.FastMoveTraceBullet_Type3;
		case "Bullet_Type1_Special":
			return CommonConfig?.FastMoveTraceBullet_Type1_Special;
		case "Bullet_Type2_Special":
			return CommonConfig?.FastMoveTraceBullet_Type2_Special;
		case "Bullet_OnlyBullet":
			return CommonConfig?.FastMoveTraceBullet_Only_Bullet;
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("bulletRowName", bulletRowName);
			buffer[1] = ("profileName", profileName);
			instance.Error((ELogModule)74, (ELogAuthor)21, "找不到快速移动对应的检测类型配置", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		}
	}

	public void RegisterBullet(ActiveBulletHandle? handle, int bulletEntityId)
	{
		if (handle != null)
		{
			int playerId = handle.PlayerId;
			int handleId = handle.HandleId;
			EntityIdToHandleDict[bulletEntityId] = handle;
			if (!HandleToEntityIdDict.ContainsKey(playerId))
			{
				HandleToEntityIdDict[playerId] = new Dictionary<int, int>();
			}
			HandleToEntityIdDict[playerId][handleId] = bulletEntityId;
		}
	}

	public void DeregisterBullet(ActiveBulletHandle? handle)
	{
		if (handle == null)
		{
			return;
		}
		int idByBulletHandle = GetIdByBulletHandle(handle);
		if (EntityIdToHandleDict.ContainsKey(idByBulletHandle))
		{
			EntityIdToHandleDict.Remove(idByBulletHandle);
		}
		if (HandleToEntityIdDict.ContainsKey(handle.PlayerId))
		{
			int playerId = handle.PlayerId;
			int handleId = handle.HandleId;
			Dictionary<int, int> dictionary = HandleToEntityIdDict[playerId];
			dictionary.Remove(handleId);
			if (dictionary.Count <= 0)
			{
				HandleToEntityIdDict.Remove(playerId);
			}
		}
	}

	public int GetIdByBulletHandle(ActiveBulletHandle? handle)
	{
		if (handle == null)
		{
			return 0;
		}
		int playerId = handle.PlayerId;
		int handleId = handle.HandleId;
		if (HandleToEntityIdDict.TryGetValue(playerId, out Dictionary<int, int> value) && value.TryGetValue(handleId, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public ActiveBulletHandle? GetBulletHandleById(int bulletEntityId)
	{
		EntityIdToHandleDict.TryGetValue(bulletEntityId, out ActiveBulletHandle value);
		return value;
	}

	public void SendDodgeInfoPush(Entity dodgeEntity, long bulletOwnerCreatureDataId, long bulletId, long? preMessageId = null)
	{
		if (((ObjectBase)dodgeEntity).Valid && bulletOwnerCreatureDataId > 0)
		{
			DodgeInfoPush val = DodgeInfoPush.Create();
			val.BulletOwnerId = MathUtils.Instance.NumberToLong(bulletOwnerCreatureDataId);
			val.BulletId = bulletId;
			CombatNet.Instance.Send((EPushMessageId)27376, dodgeEntity, (IMessage)(object)val, preMessageId);
		}
	}

	public void DestroyBulletRemote(ActiveBulletHandle? handle, bool summonChild)
	{
		if (handle != null && HandleToEntityIdDict.ContainsKey(handle.PlayerId))
		{
			int idByBulletHandle = GetIdByBulletHandle(handle);
			if (idByBulletHandle != 0)
			{
				_ = BulletConstant.Instance.OpenDestroyLog;
				DeregisterBullet(handle);
				DestroyBullet(idByBulletHandle, summonChild, EBulletDestroyReason.FromRemote);
			}
		}
	}

	public T NewTraceElement<T>(TArray<TEnumAsByte<EObjectTypeQuery>> traceObjectType, HashSet<EObjectTypeQuery>? ignoreObjectType = null, bool bIsSingle = false) where T : UTraceBaseElement, new()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		T val = new T();
		((UTraceBaseElement)val).WorldContextObject = (UObject)(object)GlobalData.World;
		if (traceObjectType != null)
		{
			for (int i = 0; i < traceObjectType.Num(); i++)
			{
				TEnumAsByte<EObjectTypeQuery> val2 = traceObjectType.Get(i);
				if (ignoreObjectType == null || !ignoreObjectType.Contains(TEnumAsByte<EObjectTypeQuery>.op_Implicit(val2)))
				{
					((UTraceBaseElement)val).AddObjectTypeQuery(TEnumAsByte<EObjectTypeQuery>.op_Implicit(val2));
				}
			}
		}
		((UTraceBaseElement)val).bTraceComplex = false;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		return val;
	}

	public int GetEntityIdByCustomKey(int attackerId, string key, string bulletRowName)
	{
		string text = key + attackerId;
		if (!MapCustomKey.TryGetValue(text, out var value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Bullet", bulletRowName);
			buffer[1] = ("Key", text);
			buffer[2] = ("Entity", value);
			instance.Error((ELogModule)74, (ELogAuthor)21, "获取自定义目标失败", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		return value;
	}

	public void SetEntityIdByCustomKey(int attackerId, string customKey, int targetId)
	{
		string text = customKey + attackerId;
		MapCustomKey[text] = targetId;
		if (targetId == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", text);
			buffer[1] = ("Entity", targetId);
			instance.Error((ELogModule)74, (ELogAuthor)21, "设置自定义目标失败", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public int? GetCustomBulletAttacker(string customKey)
	{
		if (CustomBulletAttacker.TryGetValue(customKey, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetCustomBulletAttacker(string customKey, int attackerId)
	{
		CustomBulletAttacker[customKey] = attackerId;
	}

	public bool RemoveCustomBulletAttacker(string customKey)
	{
		return CustomBulletAttacker.Remove(customKey);
	}

	public bool ShowBulletCollision(int entityId = 0)
	{
		bool value;
		if (MapAttackerDrawCollision.ContainsKey(entityId))
		{
			return MapAttackerDrawCollision.TryGetValue(entityId, out value) & value;
		}
		return false;
	}

	public bool ShowBulletTrace(int entityId = 0)
	{
		bool value;
		if (MapAttackerDrawTrace.ContainsKey(entityId))
		{
			return MapAttackerDrawTrace.TryGetValue(entityId, out value) & value;
		}
		return false;
	}

	public void SetBulletCollisionDraw(int entityId, bool enable)
	{
		MapAttackerDrawCollision[entityId] = enable;
	}

	public void SetBulletTraceDraw(int entityId, bool enable)
	{
		MapAttackerDrawTrace[entityId] = enable;
	}

	private void InitBulletVictimPerformData()
	{
		SelfAdaptBeHitAnim = new HashSet<EHitAnim>
		{
			EHitAnim.轻左,
			EHitAnim.轻右,
			EHitAnim.重左,
			EHitAnim.重右,
			EHitAnim.轻前,
			EHitAnim.轻后,
			EHitAnim.重前,
			EHitAnim.重后
		};
		HeavyHitAnim = new HashSet<EHitAnim>
		{
			EHitAnim.重左,
			EHitAnim.重右,
			EHitAnim.重前,
			EHitAnim.重后
		};
		Index2LightHitAnimMap = new EHitAnim[4]
		{
			EHitAnim.轻前,
			EHitAnim.轻右,
			EHitAnim.轻后,
			EHitAnim.轻左
		};
		Index2HeavyHitAnimMap = new EHitAnim[4]
		{
			EHitAnim.重前,
			EHitAnim.重右,
			EHitAnim.重后,
			EHitAnim.重左
		};
	}

	private void ClearBulletVictimPerformData()
	{
		SelfAdaptBeHitAnim = null;
		HeavyHitAnim = null;
		Index2LightHitAnimMap = null;
		Index2HeavyHitAnimMap = null;
	}

	private bool IsBulletDestroyWhenPlot(string bulletRowName)
	{
		return bulletRowName == "310000001";
	}

	private void OnPlotStart(PlotInfo plotInfo)
	{
		if (plotInfo.PlotLevel != EPlotLevel.LevelA && plotInfo.PlotLevel != EPlotLevel.LevelB && plotInfo.PlotLevel != EPlotLevel.LevelC)
		{
			return;
		}
		PlotPlaying = true;
		foreach (int item in BulletEntityDestroyWhenPlot)
		{
			DestroyBullet(item, summonChild: false);
		}
		BulletEntityDestroyWhenPlot.Clear();
		SetAllBulletEffectHidden(hidden: true);
	}

	private void OnPlotEnd(PlotResultInfo plotResultInfo)
	{
		if (PlotPlaying)
		{
			SetAllBulletEffectHidden(hidden: false);
			PlotPlaying = false;
		}
	}

	public int SetAllBulletTimeScale(Vector? centerLocation, float radius, int priority, float timeDilation, UCurveFloat? curve, float duration, bool isPersistent)
	{
		PersistentTimeScaleId--;
		int persistentTimeScaleId = PersistentTimeScaleId;
		foreach (BulletEntity value in GetBulletEntityMap().Values)
		{
			BulletInfo bulletInfo = value.GetBulletInfo();
			if (!bulletInfo.IsInit || bulletInfo.NeedDestroy || bulletInfo.BulletDataMain.TimeScale.TimeScaleWithAttacker)
			{
				continue;
			}
			if (centerLocation != null)
			{
				Vector lastFramePosition = bulletInfo.CollisionInfo.LastFramePosition;
				if (lastFramePosition == null || MathF.Abs((float)(lastFramePosition.X - centerLocation.X)) > radius || MathF.Abs((float)(lastFramePosition.Y - centerLocation.Y)) > radius || MathF.Abs((float)(lastFramePosition.Z - centerLocation.Z)) > radius)
				{
					continue;
				}
			}
			BulletUtil.SetTimeScale(bulletInfo, priority, timeDilation, curve, duration, ETimeScaleSourceType.BattleSettlement, 0.0, persistentTimeScaleId);
		}
		if (isPersistent)
		{
			PersistentTimeScaleMap[persistentTimeScaleId] = new BulletPersistentTimeScale(centerLocation, radius, (float)Time.Instance.WorldTimeSeconds, priority, timeDilation, curve, duration, ETimeScaleSourceType.BattleSettlement, persistentTimeScaleId);
		}
		return persistentTimeScaleId;
	}

	public void RemoveAllBulletTimeScale(int timeScaleId, bool isPersistent)
	{
		foreach (BulletEntity value in GetBulletEntityMap().Values)
		{
			BulletInfo bulletInfo = value.GetBulletInfo();
			if (bulletInfo.IsInit)
			{
				BulletUtil.RemoveTimeScale(bulletInfo, timeScaleId);
			}
		}
		if (isPersistent)
		{
			PersistentTimeScaleMap.Remove(timeScaleId);
		}
	}

	private void ClearPersistentTimeScale()
	{
		PersistentTimeScaleId = 0;
		PersistentTimeScaleMap.Clear();
	}

	public CustomPromise<bool>? WaitSceneBulletOwnerInit()
	{
		long creatureDataId = SceneBulletOwnerId;
		if (creatureDataId == 0L)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "等待场景子弹owner创建失败, creatureDataId为0", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (PreloadPromise != null)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "重复调用WaitSceneBulletOwnerInit", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		PreloadPromise = new CustomPromise<bool>();
		ClearWaitSceneBulletOwnerTask();
		WaitSceneBulletOwnerTask = WaitEntityTask.Create("BulletModel.WaitSceneBulletOwnerInit", creatureDataId, (bool? result) =>
		{
			if (result != true)
			{
				Log.Instance.Warn((ELogModule)74, (ELogAuthor)17, "等待场景子弹owner创建失败", default(ReadOnlySpan<(string, object)>));
				PreloadPromise?.SetResult(false);
			}
			else if (SceneBulletOwnerId != creatureDataId)
			{
				Log.Instance.Warn((ELogModule)74, (ELogAuthor)17, "等待场景子弹owner创建返回时，creatureDataId已改变", default(ReadOnlySpan<(string, object)>));
				PreloadPromise?.SetResult(false);
			}
			else
			{
				WaitSceneBulletOwnerTask = null;
				IsSceneBulletOwnerCreated = true;
				PreloadPromise?.SetResult(true);
				PreloadPromise = null;
				EventSystem.Instance.Emit(EEventName.SceneBulletOwnerCreated);
			}
		}, -1);
		if (IsSceneBulletOwnerCreated)
		{
			WaitSceneBulletOwnerTask = null;
			return null;
		}
		return PreloadPromise;
	}

	private void ClearWaitSceneBulletOwnerTask()
	{
		IsSceneBulletOwnerCreated = false;
		if (WaitSceneBulletOwnerTask != null)
		{
			WaitSceneBulletOwnerTask.Cancel();
			WaitSceneBulletOwnerTask = null;
		}
	}

	private void SetAllBulletEffectHidden(bool hidden)
	{
		foreach (BulletEntity value in BulletEntityMap.Values)
		{
			SetBulletEffectHidden(value, hidden);
		}
	}

	private void SetBulletEffectHidden(BulletEntity? bulletEntity, bool hidden)
	{
		if (bulletEntity != null && ((ObjectBase)bulletEntity).Valid)
		{
			BulletInfo bulletInfo = bulletEntity.GetBulletInfo();
			EffectSystem.Instance.SetEffectHidden(bulletInfo.EffectInfo.Effect, hidden, "演出子弹特效清场");
		}
	}

	public void SummonerSummon(int summonerId, long creatureDataId)
	{
		if (!SummonerSummonedCreatureDataIds.ContainsKey(summonerId))
		{
			SummonerSummonedCreatureDataIds[summonerId] = new HashSet<long>();
		}
		SummonerSummonedCreatureDataIds[summonerId].Add(creatureDataId);
		SummonedCreatureDataIdToSummoner[creatureDataId] = summonerId;
	}

	public List<int> GetSummonEntityIds(int summonerId)
	{
		List<int> list = new List<int>();
		if (SummonerSummonedCreatureDataIds.ContainsKey(summonerId))
		{
			foreach (long item in SummonerSummonedCreatureDataIds[summonerId])
			{
				int entityId = CreatureModel.Instance.GetEntityId(item);
				if (entityId != 0)
				{
					list.Add(entityId);
				}
				else
				{
					Log.Instance.Error((ELogModule)74, (ELogAuthor)73, "[BulletModel] 不存在实体Id", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)item)));
				}
			}
		}
		return list;
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		int id = handle.Id;
		if (id != 0)
		{
			DestroyBulletsByAttacker(id);
			WorldEntity? entity = handle.Entity;
			List<int> list = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterFollowComponent>()?.AttributeSharerIds);
			if (list != null)
			{
				foreach (int item in list)
				{
					DestroyBulletsByAttacker(item);
				}
			}
			if (PatternOwnerEntityIds.Contains(id))
			{
				DestroyPatternsByOwner(handle);
			}
		}
		long creatureDataId = CreatureModel.Instance.GetCreatureDataId(handle.Id);
		if (SummonedCreatureDataIdToSummoner.ContainsKey(creatureDataId))
		{
			int key = SummonedCreatureDataIdToSummoner[creatureDataId];
			SummonedCreatureDataIdToSummoner.Remove(creatureDataId);
			if (SummonerSummonedCreatureDataIds.ContainsKey(key))
			{
				SummonerSummonedCreatureDataIds[key].Remove(creatureDataId);
			}
		}
	}

	private void DestroyBulletsByAttacker(int attackerId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!AttackerBullet.TryGetValue(attackerId, out OrderedSet<BulletEntity> value) || value.Count <= 0)
		{
			return;
		}
		Enumerator<BulletEntity> enumerator = value.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				BulletEntity current = enumerator.Current;
				BulletController.Instance.DestroyBullet(((ObjectBase)current).Id, summonChild: false);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public int SpawnPattern(Entity ownerEntity, UKuroBulletPatternDataAsset patternData, FWorldEntityBulletParam extraParam)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		if (ownerEntity == null || !((ObjectBase)ownerEntity).Valid)
		{
			return 0;
		}
		if (patternData == null || !((UnrealObject)patternData).IsValid())
		{
			return 0;
		}
		AActor val = ownerEntity.GetComponent<BaseActorComponent>()?.Owner;
		CreatureDataComponent component = ownerEntity.GetComponent<CreatureDataComponent>();
		BaseSkillComponent component2 = ownerEntity.GetComponent<BaseSkillComponent>();
		if (val == null || component == null || component2 == null)
		{
			return 0;
		}
		BulletPatternComponent component3 = ownerEntity.GetComponent<BulletPatternComponent>();
		if (component3 == null || !component3.HasBulletPatternSkill)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Bullet, ownerEntity, "SpawnPattern失败，该实体没有弹幕子弹能力", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		UWorldEntityBulletContext val2 = UE.NewObject<UWorldEntityBulletContext>((UnrealUObject)(object)GlobalData.World, (string)null, (EObjectFlags)0);
		val2.ExtraParam = extraParam;
		((UCustomBulletContext)val2).OwnerActor = val;
		((UCustomBulletContext)val2).OwnerEntityId = ((ObjectBase)ownerEntity).Id;
		((UCustomBulletContext)val2).BulletDataTable = component2.DtKuroBulletInfo;
		((UCustomBulletContext)val2).Camp = (int)component.GetEntityCamp();
		EntityHandle skillTarget = component2.SkillTarget;
		if (skillTarget != null && skillTarget.Valid)
		{
			WorldEntity? entity = skillTarget.Entity;
			((UCustomBulletContext)val2).TargetActor = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null)?.Owner;
			string skillTargetSocket = component2.SkillTargetSocket;
			if (!string.IsNullOrEmpty(skillTargetSocket))
			{
				Nullable dynamicFName = FNameUtil.GetDynamicFName(skillTargetSocket);
				if (dynamicFName.HasValue)
				{
					((UCustomBulletContext)val2).TargetSocket = dynamicFName.Value;
				}
			}
		}
		int num = UKuroBulletFunctionLibrary.SpawnPattern((IBulletContext)(object)val2, patternData);
		if (num > 0)
		{
			PatternOwnerEntityIds.Add(((ObjectBase)ownerEntity).Id);
		}
		if (BulletConstant.Instance.OpenCreateLog && num <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("弹幕DA", patternData);
			buffer[1] = ("拥有者实体ID", ((ObjectBase)ownerEntity).Id);
			buffer[2] = ("拥有者名称", ((UnrealUObject)val).GetName());
			instance.Error((ELogModule)74, (ELogAuthor)29, "创建弹幕失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		return num;
	}

	public void DestroyPatternById(int patternId)
	{
		if (patternId > 0)
		{
			if (BulletConstant.Instance.OpenDestroyLog)
			{
				Log.Instance.Error((ELogModule)74, (ELogAuthor)29, "销毁弹幕开始", new ReadOnlySpan<(string, object)>(("弹幕Id", (object)patternId)));
			}
			else
			{
				_ = BulletConstant.Instance.OpenCreateLog;
			}
			UKuroBulletFunctionLibrary.DestroyPattern(patternId);
			_ = BulletConstant.Instance.OpenCreateLog;
		}
	}

	public void DestroyPatternsByOwner(object owner)
	{
		if (owner == null)
		{
			return;
		}
		AActor val = null;
		int num = 0;
		if (owner is EntityHandle entityHandle)
		{
			num = entityHandle.Id;
			WorldEntity? entity = entityHandle.Entity;
			val = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
		}
		else
		{
			AActor val2 = (AActor)((owner is AActor) ? owner : null);
			if (val2 != null)
			{
				val = val2;
			}
		}
		if (val != null)
		{
			UKuroBulletFunctionLibrary.DestroyPatternsByOwner(val);
			if (num != 0)
			{
				PatternOwnerEntityIds.Remove(num);
			}
			_ = BulletConstant.Instance.OpenCreateLog;
		}
	}

	public UBulletWorld? GetKuroBulletWorld()
	{
		return KuroBulletWorldInternal;
	}

	public UBulletHitWorldEntityManager? GetBulletHitWorldEntityManager()
	{
		return BulletHitWorldEntityManager;
	}

	public void StartKuroBulletWorld(UKuroFastCollisionAlgorithm algorithm, bool needHitWorldEntity = false)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		UGameInstanceSubsystem gameInstanceSubsystem = USubsystemBlueprintLibrary.GetGameInstanceSubsystem((UObject)(object)GlobalData.GameInstance, TSubclassOf<UGameInstanceSubsystem>.op_Implicit(UKuroBulletCoreSubsystem.StaticClass()));
		UKuroBulletCoreSubsystem val = (UKuroBulletCoreSubsystem)(object)((gameInstanceSubsystem is UKuroBulletCoreSubsystem) ? gameInstanceSubsystem : null);
		KuroBulletWorldInternal = val.GetBulletWorld();
		if (KuroBulletWorldInternal == null)
		{
			KuroBulletWorldInternal = val.CreateWorld();
		}
		if (KuroBulletWorldInternal != null)
		{
			KuroBulletWorldInternal.ForceUpdateOverlap = true;
			KuroBulletWorldInternal.OnBulletModifyBuff.Add((Action<int, long, bool>)OnBulletModifyBuff);
			KuroBulletWorldInternal.OnBulletCameraShake.Add((Action<string>)OnBulletCameraShake);
			KuroBulletWorldInternal.SetKFCAlgorithm(algorithm);
			KuroBulletWorldInternal.RegisterBulletActionClassByTag(GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["子弹.KuroBullet.碰撞平地"]).Value, TSubclassOf<UBulletActionBase>.op_Implicit(UActionFlatGroundCollision.StaticClass()));
			Log.Instance.Info((ELogModule)74, (ELogAuthor)29, "KuroBulletWorld创建成功", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)29, "KuroBulletWorld创建失败", default(ReadOnlySpan<(string, object)>));
		}
		if (needHitWorldEntity && BulletHitWorldEntityManager == null)
		{
			BulletHitWorldEntityManager = UBulletHitWorldEntityManager.CreateInstance((UObject)(object)GlobalData.World);
			BulletHitWorldEntityBridge = (UBulletHitWorldEntityBridge?)(object)UE.NewObject<BP_BulletHitWorldEntityBridge_C>((UnrealUObject)(object)GlobalData.GameInstance, (string)null, (EObjectFlags)0);
			BulletHitWorldEntityManager.SetBulletHitWorldEntityBridge(BulletHitWorldEntityBridge);
			UHitEffectManager hitEffectManager = BulletHitWorldEntityManager.HitEffectManager;
			if (hitEffectManager != null)
			{
				hitEffectManager.MaxEffectCountPerFrame = 20;
				hitEffectManager.MaxEffectCountPerPath = 20;
			}
		}
	}

	public void StopKuroBulletWorld()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		BulletHitWorldEntityBridge = null;
		if (BulletHitWorldEntityManager != null)
		{
			UBulletHitWorldEntityManager.DestroyInstance();
			BulletHitWorldEntityManager = null;
			OperationList.Empty(true);
		}
		if (KuroBulletWorldInternal != null)
		{
			((FMulticastScriptDelegate)KuroBulletWorldInternal.OnBulletModifyBuff).Clear();
			((FMulticastScriptDelegate)KuroBulletWorldInternal.OnBulletCameraShake).Clear();
			UGameInstanceSubsystem gameInstanceSubsystem = USubsystemBlueprintLibrary.GetGameInstanceSubsystem((UObject)(object)GlobalData.GameInstance, TSubclassOf<UGameInstanceSubsystem>.op_Implicit(UKuroBulletCoreSubsystem.StaticClass()));
			((UKuroBulletCoreSubsystem)((gameInstanceSubsystem is UKuroBulletCoreSubsystem) ? gameInstanceSubsystem : null)).DestroyWorld();
			KuroBulletWorldInternal = null;
			Log.Instance.Info((ELogModule)74, (ELogAuthor)29, "KuroBulletWorld销毁成功", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void OnBulletModifyBuff(int entityId, long buffId, bool isAdd)
	{
		KuroSimpleCombatController.Instance.ModifyBuffAsync(entityId, isAdd, (int)buffId);
	}

	private void OnBulletCameraShake(string shakePath)
	{
		if (string.IsNullOrEmpty(shakePath))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<UClass>(shakePath, (Action<UClass, string>)((UClass? shakeType, string _) =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
			if (characterCameraManager != null && ((UnrealObject)characterCameraManager).IsValid())
			{
				FVectorDouble value = characterCameraManager.D_GetCameraLocation();
				CameraController.Instance.PlayWorldCameraShake(TSubclassOf<UCameraShakeBase>.op_Implicit(shakeType), value, 0f, 100f, 1f, shakeTowardsEpicenter: false);
			}
		}), 100, "js_undefined");
	}

	private void ForceDestroyKuroBulletWorld()
	{
		StopKuroBulletWorld();
		Log.Instance.Info((ELogModule)74, (ELogAuthor)29, "KuroBulletWorld强制销毁完成", default(ReadOnlySpan<(string, object)>));
	}

	public void StartKscBullet()
	{
		if (KscBulletManager == null)
		{
			KscBulletManager = UKscBulletManager.CreateInstance((UObject)(object)GlobalData.World);
		}
	}

	public void StopKscBullet()
	{
		if (KscBulletManager != null)
		{
			UKscBulletManager.DestroyInstance();
			KscBulletManager = null;
		}
	}

	public void ProcessKuroBulletOperationList()
	{
		if (BulletHitWorldEntityManager != null)
		{
			BulletHitWorldEntityManager.GetOperationList(ref OperationList);
			TArray<FBulletHitWorldEntityOperation> operationList = OperationList;
			int num = operationList.Num();
			for (int i = 0; i < num; i++)
			{
				PendingOperationQueue.Push(operationList.Get(i));
			}
		}
	}

	public void ProcessKuroBulletPendingOperation()
	{
		TimeLimit.ResetCost();
		while (!PendingOperationQueue.Empty)
		{
			double microseconds = KuroTime.GetMicroseconds64();
			FBulletHitWorldEntityOperation val = PendingOperationQueue.Pop();
			if (!((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null))
			{
				ProcessKuroBulletOperation(val);
				double microseconds2 = KuroTime.GetMicroseconds64();
				TimeLimit.AddCost(microseconds2 - microseconds);
				if (TimeLimit.IsTimeLimitExceeded())
				{
					break;
				}
				continue;
			}
			break;
		}
	}

	public void ProcessKuroBulletOperation(FBulletHitWorldEntityOperation operation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected I4, but got Unknown
		switch ((int)operation.OperationType)
		{
		case 0:
			KuroBulletAddBuff(operation);
			break;
		case 1:
			KuroBulletHit(operation);
			break;
		case 2:
			KuroBulletDodge(operation);
			break;
		case 3:
			KuroBulletAddBuffWithRef(operation);
			break;
		case 4:
			KuroBulletRemoveBuffWithRef(operation);
			break;
		}
	}

	private void KuroBulletAddBuff(FBulletHitWorldEntityOperation operation)
	{
		EntityHandle handle = CharacterModel.Instance.GetHandle(operation.CasterEntityId);
		if (handle == null || !handle.Valid)
		{
			return;
		}
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		if (component != null)
		{
			EntityHandle handle2 = CharacterModel.Instance.GetHandle(operation.EntityId);
			if (handle2 != null && handle2.Valid)
			{
				((Entity)handle2.Entity).GetComponent<BaseBuffComponent>()?.AddBuff(operation.LongParam1, new AddBuffParam
				{
					InstigatorId = component.GetCreatureDataId(),
					PreMessageId = operation.ExtraParam.MessageId,
					Reason = "KuroBullet命中",
					BulletMessageId = operation.ExtraParam.MessageId
				});
			}
		}
	}

	private void KuroBulletHit(FBulletHitWorldEntityOperation operation)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle handle = CharacterModel.Instance.GetHandle(operation.EntityId);
		if (handle != null && handle.Valid)
		{
			((Entity)handle.Entity).GetComponent<CharacterHitComponent>()?.OnHitByKuroBullet(operation.CasterEntityId, operation.LongParam1, operation.Location, operation.ExtraParam);
		}
	}

	private void KuroBulletDodge(FBulletHitWorldEntityOperation operation)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		EntityHandle handle = CharacterModel.Instance.GetHandle(operation.EntityId);
		if (handle == null || !handle.Valid)
		{
			return;
		}
		RoleKuroFastCollisionComponent component = ((Entity)handle.Entity).GetComponent<RoleKuroFastCollisionComponent>();
		if (component == null || !component.CanDodge())
		{
			return;
		}
		CharacterActorComponent component2 = ((Entity)handle.Entity).GetComponent<CharacterActorComponent>();
		if (component2 == null)
		{
			return;
		}
		UAbilitySystemBlueprintLibrary.SendGameplayEventToActor((AActor)(object)component2.Actor, GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.触发极限闪避"]).Value, new FGameplayEventData());
		EntityHandle handle2 = CharacterModel.Instance.GetHandle(operation.CasterEntityId);
		if (handle2 != null && handle2.Valid)
		{
			long? num = ((Entity)handle2.Entity).GetComponent<CreatureDataComponent>()?.GetCreatureDataId();
			if (num.HasValue)
			{
				SendDodgeInfoPush((Entity)(object)handle.Entity, num.Value, operation.LongParam1, operation.ExtraParam.MessageId);
			}
			SceneTeamController.Instance.EmitEvent<Entity, Entity, int, long>((Entity?)(object)handle.Entity, EEventName.CharLimitDodge, (Entity)(object)handle2.Entity, (Entity)(object)handle.Entity, operation.ExtraParam.SkillId, operation.LongParam1);
		}
	}

	private void KuroBulletAddBuffWithRef(FBulletHitWorldEntityOperation operation)
	{
		EntityHandle handle = CharacterModel.Instance.GetHandle(operation.CasterEntityId);
		if (handle == null || !handle.Valid)
		{
			return;
		}
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return;
		}
		EntityHandle handle2 = CharacterModel.Instance.GetHandle(operation.EntityId);
		if (handle2 == null || !handle2.Valid)
		{
			return;
		}
		BaseBuffComponent component2 = ((Entity)handle2.Entity).GetComponent<BaseBuffComponent>();
		if (component2 == null)
		{
			return;
		}
		long longParam = operation.LongParam1;
		long creatureDataId = component.GetCreatureDataId();
		BaseBuffComponent buffApplyTarget = component2.GetBuffApplyTarget(longParam, creatureDataId);
		if (buffApplyTarget != null)
		{
			buffApplyTarget.AddBuffRefEntityId(longParam, operation.EntityId);
			if (buffApplyTarget.HasBuff(longParam))
			{
				return;
			}
		}
		component2.AddBuff(longParam, new AddBuffParam
		{
			InstigatorId = creatureDataId,
			PreMessageId = operation.ExtraParam.MessageId,
			Reason = "KuroBullet进入范围",
			BulletMessageId = operation.ExtraParam.MessageId
		});
	}

	private void KuroBulletRemoveBuffWithRef(FBulletHitWorldEntityOperation operation)
	{
		EntityHandle handle = CharacterModel.Instance.GetHandle(operation.CasterEntityId);
		if (handle == null || !handle.Valid)
		{
			return;
		}
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return;
		}
		EntityHandle handle2 = CharacterModel.Instance.GetHandle(operation.EntityId);
		if (handle2 == null || !handle2.Valid)
		{
			return;
		}
		BaseBuffComponent component2 = ((Entity)handle2.Entity).GetComponent<BaseBuffComponent>();
		if (component2 == null)
		{
			return;
		}
		long longParam = operation.LongParam1;
		BaseBuffComponent buffApplyTarget = component2.GetBuffApplyTarget(longParam, component.GetCreatureDataId());
		if (buffApplyTarget != null)
		{
			buffApplyTarget.RemoveBuffRefEntityId(longParam, operation.EntityId);
			if (buffApplyTarget.HasBuffRefEntityId(longParam))
			{
				return;
			}
		}
		component2.RemoveBuff(longParam, -1, "KuroBullet离开范围");
	}

	public static BulletModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new BulletModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BulletModel()
	{
		MaxBulletEntitySetCacheCount = 20;
		BulletPreloadStat = Stat.Create("BulletPreload", "", "");
		BulletCreateEntityStat = Stat.Create("BulletCreateEntity", "", "");
		BulletClearDestroyedStat = Stat.Create("BulletClearDestroyed", "", "");
		BulletRecycleBulletEntityStat = Stat.Create("BulletRecycleBulletEntity", "", "");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public BulletModel()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
	}
}
