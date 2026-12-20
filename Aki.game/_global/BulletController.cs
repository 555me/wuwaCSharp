using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Core.Framework;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;
using UnrealEngine;

[TickController(0)]
public class BulletController : ControllerBase
{
	public class BulletCreateParams
	{
		public int SkillId;

		public long? SkillContextId;

		public EBulletSyncType SyncType;

		public int? ParentVictimId = 0;

		public int? ParentTargetId = 0;

		public int ParentId;

		public Vector? Size;

		public Nullable InitTargetLocation;

		public EBulletCreateSource Source;

		public Nullable LocationOffset;

		public Nullable BeginRotatorOffset;

		public bool CreateOnAuthority = true;

		public ISkillBattleContext? BattleContext;

		public HashSet<string>? ParentIds;

		public BulletDataMain? BulletData;

		public int? TargetId;

		public int? BaseTransformId;

		public int? BaseVelocityId;

		public IVector? RandomPosOffset;

		public IVector? RandomInitSpeedOffset;

		public string TrackTargetSocket = "";
	}

	private readonly List<BulletSystemBase> SystemList = new List<BulletSystemBase>();

	private BulletActionRunner? ActionRunner;

	private readonly Dictionary<string, Stat> BulletCreateStatMap = new Dictionary<string, Stat>();

	private readonly Dictionary<string, Stat> BulletDestroyStatMap = new Dictionary<string, Stat>();

	private readonly Dictionary<string, Stat> BulletMoveTickStatMap = new Dictionary<string, Stat>();

	private readonly Dictionary<string, Stat> BulletCollisionTickStatMap = new Dictionary<string, Stat>();

	private readonly Dictionary<string, Stat> BulletCollisionAfterTickStatMap = new Dictionary<string, Stat>();

	private readonly Stat BulletConfigGetData = Stat.Create("BulletConfigGetData", "", "");

	private readonly Transform TempTransform = Transform.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	private readonly Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private static BulletController? _Instance;

	public static BulletController Instance => _Instance;

	protected override bool OnInit()
	{
		BulletActionRunner.InitStat();
		BulletSpecialActionDeclare.RegisterAll();
		if (ActionRunner == null)
		{
			ActionRunner = new BulletActionRunner();
		}
		ActionRunner.Init();
		BulletPool.Init();
		SystemList.Clear();
		SystemList.Add(new BulletMoveSystem());
		SystemList.Add(new BulletCollisionSystem());
		OnAddEvents();
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (ActionRunner == null)
		{
			return;
		}
		ActionRunner.Pause();
		foreach (BulletSystemBase system in SystemList)
		{
			system.OnTick(delta);
		}
		ActionRunner.Resume();
		ActionRunner.Run(delta);
		BulletConfig.Instance.TickPreload();
	}

	protected override void OnAfterTick(float delta)
	{
		BulletModel.Instance.ProcessKuroBulletPendingOperation();
		if (SystemList == null || ActionRunner == null)
		{
			return;
		}
		ActionRunner.Pause();
		foreach (BulletSystemBase system in SystemList)
		{
			system.OnAfterTick(delta);
		}
		ActionRunner.Resume();
		ActionRunner.Run(delta, isAfterTick: true);
		BulletPool.CheckAtFrameEnd();
	}

	protected override bool OnClear()
	{
		ActionRunner.Clear();
		OnRemoveEvents();
		BulletPool.Clear();
		SystemList.Clear();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		BulletConfig.Instance.ClearBulletDataCache();
		BulletConfig.Instance.ClearPreload();
		return true;
	}

	public BulletActionCenter GetActionCenter()
	{
		return ActionRunner.GetActionCenter();
	}

	public BulletActionRunner GetActionRunner()
	{
		return ActionRunner;
	}

	private void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnSkillEnd, OnSkillEnd);
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.Add(EEventName.SetNiagaraQuality, (Action)OnSetNiagaraQuality);
	}

	private void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.OnSkillEnd, OnSkillEnd);
		EventSystem.Instance.Remove<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.Remove(EEventName.SetNiagaraQuality, (Action)OnSetNiagaraQuality);
	}

	private void OnSkillEnd(int entityId, int skillId)
	{
		if (skillId == 0)
		{
			return;
		}
		IReadOnlyCollection<BulletEntity> bulletSetByAttacker = BulletModel.Instance.GetBulletSetByAttacker(entityId);
		if (bulletSetByAttacker == null)
		{
			return;
		}
		List<BulletEntity> list = new List<BulletEntity>();
		foreach (BulletEntity item in bulletSetByAttacker)
		{
			BulletInfo bulletInfo = item.GetBulletInfo();
			if (skillId == bulletInfo.BulletInitParams.SkillId)
			{
				BulletDataMain? bulletDataMain = bulletInfo.BulletDataMain;
				if (bulletDataMain.Move.IsDetachOnSkillEnd)
				{
					bulletInfo.Actor.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
				}
				if (bulletDataMain.Base.DestroyOnSkillEnd)
				{
					list.Add(item);
				}
			}
		}
		foreach (BulletEntity item2 in list)
		{
			item2.GetBulletInfo().IsDestroyByCharSkillEnd = true;
			DestroyBullet(((ObjectBase)item2).Id, summonChild: false);
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		BulletConfig.Instance.RemoveCacheBulletDataByEntityId(handle.Id);
	}

	private void OnSetNiagaraQuality()
	{
		foreach (BulletEntity value in BulletModel.Instance.GetBulletEntityMap().Values)
		{
			BulletInfo bulletInfo = value.GetBulletInfo();
			if (!bulletInfo.NeedDestroy)
			{
				BulletStaticFunction.UpdateEffectQualityLevel(bulletInfo);
			}
		}
	}

	public bool HasAuthority(Entity? owner)
	{
		AActor? obj = ((owner == null) ? null : owner.GetComponent<BaseActorComponent>()?.Owner);
		if (obj == null)
		{
			return false;
		}
		return obj.IsAutonomousProxy();
	}

	public bool HasAuthority(TsBaseCharacter? owner)
	{
		if (owner == null)
		{
			return false;
		}
		return ((AActor)owner).IsAutonomousProxy();
	}

	private void CreateBulletStatStart(string bulletRowName)
	{
	}

	private void CreateBulletStatSop(string bulletRowName)
	{
	}

	public BulletEntity? CreateBulletCustomTarget(Entity? owner, string bulletRowName, Nullable initialTransform, BulletCreateParams bulletCreateParams = null, long? contextId = null, EBulletCreateSource createSource = EBulletCreateSource.Others)
	{
		return CreateBulletCustomTargetInternal(owner, bulletRowName, initialTransform, bulletCreateParams, contextId, createSource);
	}

	public BulletEntity? CreateBulletCustomTarget(TsBaseCharacter? owner, string bulletRowName, Nullable initialTransform, BulletCreateParams bulletCreateParams = null, long? contextId = null, EBulletCreateSource createSource = EBulletCreateSource.Others)
	{
		Entity owner2 = owner?.GetEntityNoBlueprint();
		return CreateBulletCustomTargetInternal(owner2, bulletRowName, initialTransform, bulletCreateParams, contextId, createSource);
	}

	private BulletEntity? CreateBulletCustomTargetInternal(Entity? owner, string bulletRowName, Nullable initialTransform, BulletCreateParams bulletCreateParams, long? contextId, EBulletCreateSource createSource)
	{
		if (bulletCreateParams == null)
		{
			bulletCreateParams = new BulletCreateParams();
		}
		if (!GameModeModel.Instance.WorldDone)
		{
			return null;
		}
		CreateBulletStatStart(bulletRowName);
		if (owner == null)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "创建子弹时Owner为空", new ReadOnlySpan<(string, object)>(("rowName", (object)bulletRowName)));
		}
		if (!contextId.HasValue && !SpecialIgnoreBullet.CheckBulletInSpecialList(bulletRowName))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Bullet, null, "创建子弹时contextId为空", ("rowName", (object)bulletRowName));
			CreateBulletStatSop(bulletRowName);
			return null;
		}
		BulletDataMain bulletData = BulletConfig.Instance.GetBulletData(owner, bulletRowName);
		if (bulletData == null)
		{
			CreateBulletStatSop(bulletRowName);
			return null;
		}
		if (createSource == EBulletCreateSource.Skill && bulletData.Base.DestroyOnSkillEnd)
		{
			BaseSkillComponent component = owner.GetComponent<BaseSkillComponent>();
			if (component == null || !((EntityComponent)component).Valid)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("bulletRowName", bulletRowName);
				buffer[1] = ("SkillId", bulletCreateParams.SkillId);
				instance.Error((ELogModule)74, (ELogAuthor)21, "勾选了技能结束是否销毁子弹, 技能组件不存在", (ReadOnlySpan<(string, object)>)buffer);
				CreateBulletStatSop(bulletRowName);
				return null;
			}
			Skill? skill = component.GetSkill(bulletCreateParams.SkillId);
			if (skill == null || !skill.Active)
			{
				_ = BulletConstant.Instance.OpenCreateLog;
				CreateBulletStatSop(bulletRowName);
				return null;
			}
		}
		EBulletSyncType eBulletSyncType = ModSyncType(bulletCreateParams.SyncType, bulletData);
		if (bulletCreateParams.CreateOnAuthority && eBulletSyncType == EBulletSyncType.SyncCreate && !HasAuthority(owner))
		{
			_ = BulletConstant.Instance.OpenCreateLog;
			CreateBulletStatSop(bulletRowName);
			return null;
		}
		int valueOrDefault = bulletCreateParams.ParentVictimId.GetValueOrDefault();
		int valueOrDefault2 = bulletCreateParams.ParentTargetId.GetValueOrDefault();
		int targetId = GetTargetId(owner, bulletData, bulletRowName, valueOrDefault, valueOrDefault2, bulletCreateParams.ParentId);
		int baseVelocityId = GetBaseVelocityId(owner, bulletData, bulletRowName, valueOrDefault, valueOrDefault2, bulletCreateParams.ParentId);
		int baseTransformId = GetBaseTransformId(owner, bulletData, bulletRowName, valueOrDefault, valueOrDefault2);
		bulletCreateParams.SyncType = eBulletSyncType;
		bulletCreateParams.BulletData = bulletData;
		bulletCreateParams.TargetId = targetId;
		bulletCreateParams.BaseTransformId = baseTransformId;
		bulletCreateParams.BaseVelocityId = baseVelocityId;
		BulletEntity? result = CreateBullet(owner, bulletRowName, initialTransform, bulletCreateParams, contextId, createSource);
		CreateBulletStatSop(bulletRowName);
		return result;
	}

	private int GetBaseTransformId(Entity ownerEntity, BulletDataMain data, string bulletRowName, int parentVictimId, int parentTargetId)
	{
		EPositionStandard bornPositionStandard = data.Base.BornPositionStandard;
		if (EPositionStandard.技能目标位置 == bornPositionStandard)
		{
			return FindSkillTarget(ownerEntity, bulletRowName);
		}
		if (EPositionStandard.自定义目标 == bornPositionStandard)
		{
			return BulletModel.Instance.GetEntityIdByCustomKey(((ObjectBase)ownerEntity).Id, data.Base.BlackboardKey, bulletRowName);
		}
		if (EPositionStandard.父子弹受击者 == bornPositionStandard)
		{
			return parentVictimId;
		}
		if (EPositionStandard.父子弹目标 == bornPositionStandard)
		{
			return parentTargetId;
		}
		if (EPositionStandard.伴生物 == bornPositionStandard || EPositionStandard.伴生物位置和朝向 == bornPositionStandard)
		{
			int pos = int.Parse(data.Base.BlackboardKey);
			return GetCustomEntityId(ownerEntity, pos, bulletRowName);
		}
		if (EPositionStandard.攻击者锁定目标位置 == bornPositionStandard)
		{
			EntityHandle entityHandle = ownerEntity.GetComponent<CharacterLockOnComponent>()?.GetCurrentTarget();
			if (entityHandle != null && entityHandle.Valid)
			{
				return entityHandle.Id;
			}
		}
		else if (EPositionStandard.前台角色锁定目标 == bornPositionStandard)
		{
			return GetCurrentRoleLockOn();
		}
		return 0;
	}

	private EBulletSyncType ModSyncType(EBulletSyncType syncType, BulletDataMain? data)
	{
		if (GameModeModel.Instance.IsMulti && syncType == EBulletSyncType.Local)
		{
			if (data.Base.SyncType == EBulletSyncTypeTs.Remote)
			{
				return EBulletSyncType.SyncCreate;
			}
			EPositionStandard bornPositionStandard = data.Base.BornPositionStandard;
			if (bornPositionStandard == EPositionStandard.攻击者锁定目标位置 || bornPositionStandard == EPositionStandard.前台角色锁定目标 || bornPositionStandard == EPositionStandard.伴生物)
			{
				return EBulletSyncType.SyncCreate;
			}
			EInitialVelocityDirection initVelocityDirStandard = data.Move.InitVelocityDirStandard;
			if (initVelocityDirStandard == EInitialVelocityDirection.前台角色锁定目标 || initVelocityDirStandard == EInitialVelocityDirection.面向发射者锁定目标)
			{
				return EBulletSyncType.SyncCreate;
			}
			EBulletTarget trackTarget = data.Move.TrackTarget;
			if (trackTarget == EBulletTarget.攻击者锁定目标静态 || trackTarget == EBulletTarget.攻击者锁定目标动态)
			{
				return EBulletSyncType.SyncCreate;
			}
			BulletDataExecution execution = data.Execution;
			execution.InitGbGroup();
			if (execution.HasRebound)
			{
				return EBulletSyncType.SyncCreate;
			}
			if (execution.HasCollision)
			{
				return EBulletSyncType.SyncCreate;
			}
		}
		return syncType;
	}

	public int CreateBulletForDebug(TsBaseCharacter owner, string bulletRowName)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		int entityId = ((ObjectBase)(owner.GetEntityNoBlueprint()?)).Id ?? 0;
		long creatureDataId = CreatureModel.Instance.GetCreatureDataId(entityId);
		ChatRequest val = new ChatRequest();
		val.ChannelId = 0;
		val.Content = $"@gmcreatebullet {creatureDataId} {bulletRowName}";
		Net.Instance.Call((ERequestMessageId)25459, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? status) =>
		{
		}), 0);
		return 0;
	}

	private int GetTargetId(Entity owner, BulletDataMain data, string bulletRowName, int parentVictimId, int parentTargetId, int parentId)
	{
		switch (data.Move.TrackTarget)
		{
		case EBulletTarget.攻击者锁定目标动态:
		case EBulletTarget.攻击者锁定目标静态:
		{
			EntityHandle entityHandle2 = owner.GetComponent<CharacterLockOnComponent>()?.GetCurrentTarget();
			if (entityHandle2 != null && entityHandle2.Valid)
			{
				return entityHandle2.Id;
			}
			break;
		}
		case EBulletTarget.自定义目标:
			return BulletModel.Instance.GetEntityIdByCustomKey(((ObjectBase)owner).Id, data.Move.TrackTargetBlackboardKey, bulletRowName);
		case EBulletTarget.父子弹受击者:
			if (parentVictimId != 0)
			{
				return parentVictimId;
			}
			Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "父子弹受击者 VictimId为空", new ReadOnlySpan<(string, object)>(("rowName", (object)bulletRowName)));
			break;
		case EBulletTarget.父子弹目标:
			if (parentTargetId != 0)
			{
				return parentTargetId;
			}
			Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "父子弹目标为空", new ReadOnlySpan<(string, object)>(("rowName", (object)bulletRowName)));
			break;
		case EBulletTarget.父子弹位置:
			if (parentId != 0)
			{
				return parentId;
			}
			Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "父子弹位置 ParentId为空", new ReadOnlySpan<(string, object)>(("rowName", (object)bulletRowName)));
			break;
		case EBulletTarget.子弹发射者:
			return ((ObjectBase)owner).Id;
		case EBulletTarget.技能目标:
		case EBulletTarget.技能目标前台:
			return FindSkillTarget(owner, bulletRowName);
		case EBulletTarget.队伍角色:
		{
			if (!GameModeModel.Instance.IsMulti)
			{
				return Global.BaseCharacter.GetEntityIdNoBlueprint();
			}
			CreatureDataComponent component = owner.GetComponent<CreatureDataComponent>();
			EntityHandle entityHandle = SceneTeamModel.Instance.GetTeamItem(component.GetPlayerId(), new GetTeamItemOptions
			{
				ParamType = ETeamParamType.PlayerId,
				IsControl = true
			}).EntityHandle;
			if (entityHandle != null && entityHandle.Valid)
			{
				return entityHandle.Id;
			}
			break;
		}
		case EBulletTarget.前台角色锁定目标:
			return GetCurrentRoleLockOn();
		}
		return 0;
	}

	private int FindSkillTarget(Entity owner, string rowName)
	{
		EntityHandle entityHandle = owner.GetComponent<BaseSkillComponent>()?.SkillTarget;
		_ = BulletConstant.Instance.OpenCreateLog;
		if (entityHandle != null && entityHandle.Valid)
		{
			return entityHandle.Id;
		}
		return 0;
	}

	private int GetCurrentRoleLockOn()
	{
		EntityHandle entityHandle = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<CharacterLockOnComponent>()?.GetCurrentTarget();
		if (entityHandle != null && entityHandle.Valid)
		{
			return entityHandle.Id;
		}
		return 0;
	}

	private int GetBaseVelocityId(Entity owner, BulletDataMain data, string bulletRowName, int parentVictim, int parentTarget, int parentId)
	{
		switch (data.Move.InitVelocityDirStandard)
		{
		case EInitialVelocityDirection.面向发射者锁定目标:
		{
			EntityHandle entityHandle = owner.GetComponent<CharacterLockOnComponent>()?.GetCurrentTarget();
			if (entityHandle != null && entityHandle.Valid)
			{
				return entityHandle.Id;
			}
			break;
		}
		case EInitialVelocityDirection.面向自定义目标:
			return BulletModel.Instance.GetEntityIdByCustomKey(((ObjectBase)owner).Id, data.Move.InitVelocityDirParam, bulletRowName);
		case EInitialVelocityDirection.伴生物:
		case EInitialVelocityDirection.伴生物朝向:
		{
			int pos = int.Parse(data.Move.InitVelocityDirParam);
			return GetCustomEntityId(owner, pos, bulletRowName);
		}
		case EInitialVelocityDirection.前台角色锁定目标:
			return GetCurrentRoleLockOn();
		case EInitialVelocityDirection.父子弹受击者:
			return parentVictim;
		case EInitialVelocityDirection.父子弹目标:
			return parentTarget;
		case EInitialVelocityDirection.面向父子弹位置:
			if (parentId != 0)
			{
				return parentId;
			}
			Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "面向父子弹位置 ParentId为空", new ReadOnlySpan<(string, object)>(("rowName", (object)bulletRowName)));
			break;
		}
		return 0;
	}

	private BulletEntity? CreateBullet(Entity owner, string bulletRowName, Nullable initialTransform, BulletCreateParams bulletCreateParams, long? contextId = null, EBulletCreateSource createSource = EBulletCreateSource.Others)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		bool fromRemote = bulletCreateParams.SyncType == EBulletSyncType.SyncFromRemote;
		BulletEntity bulletEntity = BulletModel.Instance.CreateBullet(owner, bulletRowName, initialTransform, bulletCreateParams.InitTargetLocation, bulletCreateParams.SkillId, bulletCreateParams.ParentId, fromRemote, bulletCreateParams.TargetId.GetValueOrDefault(), bulletCreateParams.BaseTransformId, bulletCreateParams.BaseVelocityId, bulletCreateParams.Size, bulletCreateParams.BulletData, bulletCreateParams.SyncType, contextId, bulletCreateParams.SkillContextId, bulletCreateParams.Source, bulletCreateParams.LocationOffset, bulletCreateParams.BeginRotatorOffset, bulletCreateParams.RandomPosOffset, bulletCreateParams.RandomInitSpeedOffset, bulletCreateParams.BattleContext, bulletCreateParams.ParentIds, createSource, bulletCreateParams.TrackTargetSocket);
		if (bulletEntity == null || !((ObjectBase)bulletEntity).Valid)
		{
			return null;
		}
		return bulletEntity;
	}

	public void DestroyBullet(int id, bool summonChild, EBulletDestroyReason destroyReason = EBulletDestroyReason.Normal, bool destroyEffectImmediately = false)
	{
		BulletModel.Instance.DestroyBullet(id, summonChild, destroyReason, destroyEffectImmediately);
	}

	public void DestroyAllBullet(bool summonChild = false)
	{
		BulletModel.Instance.DestroyAllBullet(summonChild);
	}

	public void DestroySpecifiedBullet(int ownerId, FName bulletName, bool summonChild = false, int includeTeammate = 0, float interval = 0f)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (includeTeammate == 1)
		{
			bool flag = false;
			List<EntityHandle> teamEntities = SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true);
			foreach (EntityHandle item in teamEntities)
			{
				if (item.Id == ownerId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
			{
				foreach (EntityHandle item2 in teamEntities)
				{
					DestroyBulletByOwnerIdAndName(item2.Id, bulletName, summonChild, interval);
				}
				return;
			}
		}
		DestroyBulletByOwnerIdAndName(ownerId, bulletName, summonChild, interval);
	}

	public void DestroyBulletByOwnerIdAndName(int ownerId, FName bulletName, bool summonChild = false, float interval = 0f)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyCollection<BulletEntity> bulletSetByAttacker = BulletModel.Instance.GetBulletSetByAttacker(ownerId);
		if (bulletSetByAttacker == null)
		{
			return;
		}
		List<BulletEntity> list = new List<BulletEntity>();
		foreach (BulletEntity item in bulletSetByAttacker)
		{
			BulletDataMain? bulletDataMain = item.GetBulletInfo().BulletDataMain;
			if (bulletDataMain != null && bulletDataMain.BulletFName == bulletName)
			{
				list.Add(item);
			}
		}
		if (interval <= 0f)
		{
			foreach (BulletEntity item2 in list)
			{
				DestroyBullet(((ObjectBase)item2).Id, summonChild);
			}
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			DelayDestroyBullet(list[i].GetBulletInfo(), summonChild, (float)i * interval);
		}
	}

	public void DelayDestroyBullet(BulletInfo bulletInfo, bool summonChild, float delayTime)
	{
		if (delayTime <= 0f)
		{
			DestroyBullet(bulletInfo.BulletEntityId, summonChild);
		}
		else if (!(GetActionCenter().CreateBulletActionInfo(EBulletAction.DelayDestroyBullet) is BulletActionInfoDelayDestroyBullet bulletActionInfoDelayDestroyBullet))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("BulletId", bulletInfo.BulletRowName);
			buffer[1] = ("EntityId", bulletInfo.BulletEntityId);
			buffer[2] = ("delayTime", delayTime);
			instance.Error((ELogModule)74, (ELogAuthor)17, "创建延迟销毁子弹Action失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			bulletActionInfoDelayDestroyBullet.DelayTime = delayTime * (float)TimeUtil.Instance.InverseMillisecond;
			bulletActionInfoDelayDestroyBullet.SummonChild = summonChild;
			bulletActionInfoDelayDestroyBullet.IgnoreBulletActorTimeScale = true;
			GetActionRunner().AddAction(bulletInfo, bulletActionInfoDelayDestroyBullet);
			_ = BulletConstant.Instance.OpenDestroyLog;
		}
	}

	public int GetSpecifiedBulletCount(int ownerId, FName bulletName)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		IReadOnlyCollection<BulletEntity> bulletSetByAttacker = BulletModel.Instance.GetBulletSetByAttacker(ownerId);
		if (bulletSetByAttacker != null)
		{
			foreach (BulletEntity item in bulletSetByAttacker)
			{
				BulletDataMain? bulletDataMain = item.GetBulletInfo().BulletDataMain;
				if (bulletDataMain != null && bulletDataMain.BulletFName == bulletName)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void AddSimpleAction(BulletInfo bulletInfo, EBulletAction bulletActionType)
	{
		BulletActionInfoBase actionInfo = GetActionCenter().CreateBulletActionInfo(bulletActionType);
		ActionRunner.AddAction(bulletInfo, actionInfo);
	}

	public void SetTimeDilation(float timeDilation)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		foreach (OrderedSet<BulletEntity> item in BulletModel.Instance.GetAttackerBulletIterator())
		{
			Enumerator<BulletEntity> enumerator2 = item.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					((Entity)enumerator2.Current).SetTimeDilation(timeDilation);
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
			}
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void CreateBulletNotify(Entity? owner, CreateBulletNotify data, CombatCommon? combatCommon = null)
	{
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeModel.Instance.WorldDone || owner == null)
		{
			return;
		}
		int skillId = (int)data.SkillId;
		string text = data.BulletId.ToString();
		long? num = ((data != null) ? new long?(data.LocationEntityId) : ((long?)null));
		bool flag = false;
		if (num.HasValue)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(MathUtils.Instance.LongToNumber(num.Value));
			if (entity != null && entity.Valid)
			{
				if (entity.IsInit)
				{
					Nullable targetSocketTransform = SkillUtils.GetTargetSocketTransform((Entity)(object)entity.Entity, data.HitCase, (ERelativeTransformSpace)0, "子弹" + text, ESocketTransformDefault.BaseActor);
					Transform tempTransform = Instance.TempTransform;
					FTransformDouble value = targetSocketTransform.Value;
					tempTransform.FromUeTransform(ref value);
				}
				else
				{
					CreatureDataComponent component = ((Entity)entity.Entity).GetComponent<CreatureDataComponent>();
					Transform tempTransform2 = Instance.TempTransform;
					FTransformDouble value = component.D_GetTransform();
					tempTransform2.FromUeTransform(ref value);
					_ = BulletConstant.Instance.OpenCreateLog;
				}
				flag = true;
			}
		}
		if (!flag)
		{
			if (((data != null) ? data.Location : null) != null || ((data != null) ? data.Rotation : null) != null)
			{
				Instance.TempTransform.Reset();
				Vector location = data.Location;
				Rotator rotation = data.Rotation;
				if (rotation != null)
				{
					Instance.TempRotator.Set(rotation.Pitch, rotation.Yaw, rotation.Roll);
					Instance.TempRotator.Quaternion(Instance.TempQuat);
					Instance.TempTransform.SetRotation((IQuat)(object)Instance.TempQuat);
				}
				if (location != null)
				{
					Instance.TempTransform.SetLocation((IVector)(object)location);
				}
				Instance.TempTransform.SetScale3D((IVector)(object)Vector.OneVectorProxy);
			}
			else
			{
				BaseActorComponent baseActorComponent = ((owner != null) ? owner.CheckGetComponent<BaseActorComponent>() : null);
				if (baseActorComponent != null)
				{
					Instance.TempTransform.SetLocation((IVector)(object)baseActorComponent.ActorLocationProxy);
					Instance.TempRotator.DeepCopy(baseActorComponent.ActorRotationProxy);
					Instance.TempTransform.SetRotation((IQuat)(object)baseActorComponent.ActorQuatProxy);
				}
			}
		}
		int entityId = CreatureModel.Instance.GetEntityId(MathUtils.Instance.LongToNumber(data.SpawnEntityId));
		int entityId2 = CreatureModel.Instance.GetEntityId(MathUtils.Instance.LongToNumber(data.SpawnVelocityEntityId));
		int entityId3 = CreatureModel.Instance.GetEntityId(MathUtils.Instance.LongToNumber(data.TargetId));
		Nullable targetLocation = null;
		if (data.TarLocation != null)
		{
			targetLocation = new FVectorDouble((double)data.TarLocation.X, (double)data.TarLocation.Y, (double)data.TarLocation.Z);
		}
		_ = BulletConstant.Instance.OpenCreateLog;
		BulletEntity bulletEntity = Instance.CreateBulletRemote(owner, text, Instance.TempTransform.ToUeTransform(), skillId, entityId, entityId2, entityId3, data.CombatCommon.MessageId, targetLocation, (IVector?)(object)data.RandomInitPosOffset, (IVector?)(object)data.RandomInitSpeed, (IVector?)(object)data.Size);
		if (bulletEntity == null)
		{
			return;
		}
		BulletModel.Instance.RegisterBullet(data.Handle, ((ObjectBase)bulletEntity).Id);
		if (bulletEntity.Data.Render.HandOverParentEffect)
		{
			int idByBulletHandle = BulletModel.Instance.GetIdByBulletHandle(data.ParentHandle);
			BulletInfo bulletInfo = BulletModel.Instance.GetBulletEntityById(idByBulletHandle)?.GetBulletInfo();
			BulletInfo bulletInfo2 = bulletEntity.GetBulletInfo();
			if (bulletInfo != null && bulletInfo2 != null)
			{
				BulletStaticFunction.HandOverEffects(bulletInfo, bulletInfo2);
			}
			_ = BulletConstant.Instance.OpenCreateLog;
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void DestroyBulletNotify(Entity? entity, DestroyBulletNotify data, CombatCommon? combatCommon = null)
	{
		_ = BulletConstant.Instance.OpenDestroyLog;
		BulletModel.Instance.DestroyBulletRemote(data.Handle, data.IsCreateSubBullet);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void ModifyBulletParamsNotify(Entity? owner, ModifyBulletParamsNotify data, CombatCommon? combatCommon = null)
	{
		BulletModel instance = BulletModel.Instance;
		object handle;
		if (data == null)
		{
			handle = null;
		}
		else
		{
			ModifyBulletParams modifyBulletParams = data.ModifyBulletParams;
			handle = ((modifyBulletParams != null) ? modifyBulletParams.Handle : null);
		}
		int idByBulletHandle = instance.GetIdByBulletHandle((ActiveBulletHandle?)handle);
		BulletEntity bulletEntity = EntitySystem.Instance.Get<BulletEntity>(idByBulletHandle);
		long creatureDataId = MathUtils.Instance.LongToNumber(data.ModifyBulletParams.TargetId);
		EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
		_ = BulletConstant.Instance.OpenCreateLog;
		BulletInfo bulletInfo = bulletEntity?.GetBulletInfo();
		if (bulletInfo != null && entity != null && entity.Valid)
		{
			bulletInfo.SetTargetById(entity.Id);
		}
	}

	private BulletEntity? CreateBulletRemote(Entity owner, string bulletRowName, FTransformDouble initialTransform, int skillId, int spawnEntityId, int spawnVelocityEntityId, int targetId, long contextId, Nullable targetLocation = null, IVector? randomPosOffset = null, IVector? randomInitSpeedOffset = null, IVector? size = null)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		CreateBulletStatStart(bulletRowName);
		BulletEntity? result = CreateBullet(owner, bulletRowName, initialTransform, new BulletCreateParams
		{
			SkillId = skillId,
			SyncType = EBulletSyncType.SyncFromRemote,
			BaseTransformId = spawnEntityId,
			BaseVelocityId = spawnVelocityEntityId,
			TargetId = targetId,
			InitTargetLocation = targetLocation,
			RandomPosOffset = randomPosOffset,
			RandomInitSpeedOffset = randomInitSpeedOffset,
			Size = ((size != null) ? Vector.Create(size) : null)
		}, contextId);
		CreateBulletStatSop(bulletRowName);
		return result;
	}

	private int GetCustomEntityId(Entity owner, int pos, string bulletRowName)
	{
		if (float.IsNaN(pos))
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "pos NAN！", new ReadOnlySpan<(string, object)>(("bulletRowName", (object)bulletRowName)));
			return 0;
		}
		IList<long> customServerEntityIds = owner.GetComponent<CreatureDataComponent>().CustomServerEntityIds;
		if (pos > customServerEntityIds.Count || pos == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("bulletRowName", bulletRowName);
			buffer[1] = ("pos", pos);
			buffer[2] = ("serverEntityIds", customServerEntityIds);
			instance.Error((ELogModule)74, (ELogAuthor)21, "pos不合法！", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		EntityHandle entity = CreatureModel.Instance.GetEntity(customServerEntityIds[pos - 1]);
		if (entity != null)
		{
			return entity.Id;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("bulletRowName", bulletRowName);
		buffer2[1] = ("pos", pos);
		buffer2[2] = ("serverEntityIds", customServerEntityIds);
		instance2.Error((ELogModule)74, (ELogAuthor)21, "无法找到伴生物实体", (ReadOnlySpan<(string, object)>)buffer2);
		return 0;
	}

	public Stat GetBulletCreateStat(string bulletRowName)
	{
		if (!BulletCreateStatMap.TryGetValue(bulletRowName, out Stat value))
		{
			value = null;
			BulletCreateStatMap[bulletRowName] = value;
		}
		return value;
	}

	public Stat GetBulletDestroyStat(string bulletRowName)
	{
		if (!BulletDestroyStatMap.TryGetValue(bulletRowName, out Stat value))
		{
			value = null;
			BulletDestroyStatMap[bulletRowName] = value;
		}
		return value;
	}

	public Stat GetBulletMoveTickStat(string bulletRowName)
	{
		if (!BulletMoveTickStatMap.TryGetValue(bulletRowName, out Stat value))
		{
			value = null;
			BulletMoveTickStatMap[bulletRowName] = value;
		}
		return value;
	}

	public Stat GetBulletCollisionTickStat(string bulletRowName)
	{
		if (!BulletCollisionTickStatMap.TryGetValue(bulletRowName, out Stat value))
		{
			value = null;
			BulletCollisionTickStatMap[bulletRowName] = value;
		}
		return value;
	}

	public Stat GetBulletCollisionAfterTickStat(string bulletRowName)
	{
		if (!BulletCollisionAfterTickStatMap.TryGetValue(bulletRowName, out Stat value))
		{
			value = null;
			BulletCollisionAfterTickStatMap[bulletRowName] = value;
		}
		return value;
	}

	public EntityHandle? GetSceneBulletOwner()
	{
		return CreatureModel.Instance.GetEntity(BulletModel.Instance.SceneBulletOwnerId);
	}

	public void SetBulletSpeedRatio(int id, float newSpeed)
	{
		BulletMoveInfo bulletMoveInfo = (BulletModel.Instance.GetBulletEntityById(id)?.GetBulletInfo())?.MoveInfo;
		if (bulletMoveInfo != null)
		{
			bulletMoveInfo.BulletSpeedRatio = newSpeed;
		}
	}

	public void SetBulletLiveRatio(int id, float ratio)
	{
		BulletInfo bulletInfo = BulletModel.Instance.GetBulletEntityById(id)?.GetBulletInfo();
		if (bulletInfo != null)
		{
			bulletInfo.LiveTimeRatio = ratio;
		}
	}

	public int SpawnPattern(Entity ownerEntity, UKuroBulletPatternDataAsset patternData, FWorldEntityBulletParam extraParam)
	{
		return BulletModel.Instance.SpawnPattern(ownerEntity, patternData, extraParam);
	}

	public void DestroyPatternById(int patternId)
	{
		BulletModel.Instance.DestroyPatternById(patternId);
	}

	public void ProcessKuroBulletOperationList()
	{
		BulletModel.Instance.ProcessKuroBulletOperationList();
	}

	public void ProcessKuroBulletOperation(FBulletHitWorldEntityOperation operation)
	{
		BulletModel.Instance.ProcessKuroBulletOperation(operation);
	}

	public static BulletController GetOrCreateInstance()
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
		_Instance = new BulletController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BulletController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
