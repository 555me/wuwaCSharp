using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.NewWorld.Vehicle.Motorcycle;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

public class MotorcycleArrowSubController : KscSubControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestCollectionRefresh_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MotorcycleArrowCollectionSelectViewModel viewModel;

		public MotorcycleArrowSubController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Expected Obj, but got Unknown
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleArrowSubController motorcycleArrowSubController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MotorFightRefreshCollectionRequest val = MotorFightRefreshCollectionRequest.Create();
					val.SubLevelIndex = viewModel.SubLevelIndex;
					val.WaveGroupIndex = viewModel.WaveGroupIndex;
					val.BossId = viewModel.BossId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)22653, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestCollectionRefresh_003Ed__63>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MotorFightRefreshCollectionResponse val3 = (MotorFightRefreshCollectionResponse)val2.GetResult();
				if (val3 == null || (int)val3.ErrCode != 0)
				{
					result = false;
				}
				else
				{
					motorcycleArrowSubController.GetModel().ViewModeCollectionSelect.UpdateDrop(val3.Drops);
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestCollectionSelect_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MotorcycleArrowCollectionItemData itemData;

		public MotorcycleArrowCollectionSelectViewModel viewModel;

		public MotorcycleArrowSubController _003C_003E4__this;

		private MotorFightSelectCollectionRequest _003Crequest_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Expected Obj, but got Unknown
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleArrowSubController motorcycleArrowSubController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					_003Crequest_003E5__2 = MotorFightSelectCollectionRequest.Create();
					_003Crequest_003E5__2.Pos = (MotorFightCollectionPos)itemData.Pos;
					_003Crequest_003E5__2.SubLevelIndex = viewModel.SubLevelIndex;
					_003Crequest_003E5__2.WaveGroupIndex = viewModel.WaveGroupIndex;
					_003Crequest_003E5__2.BossId = viewModel.BossId;
					AKSC_Entity kscPlayerEntity = motorcycleArrowSubController.GetModel().KscPlayerEntity;
					object obj;
					if (kscPlayerEntity == null)
					{
						obj = null;
					}
					else
					{
						UKSC_SkillComp skillComp = kscPlayerEntity.GetSkillComp();
						if (skillComp == null)
						{
							obj = null;
						}
						else
						{
							UKSC_AttrSet attrSet_ = skillComp.AttrSet_;
							obj = ((attrSet_ != null) ? attrSet_.Attrs_ : null);
						}
					}
					TMap<EKSC_AttrType, int> val = (TMap<EKSC_AttrType, int>)obj;
					if (val != null)
					{
						_003Crequest_003E5__2.PlayerHp = ((IReadOnlyDictionary<EKSC_AttrType, int>)val).GetValueOrDefault((EKSC_AttrType)3, 0);
					}
					else
					{
						_003Crequest_003E5__2.PlayerHp = 0;
					}
					val2 = Net.Instance.CallAsync((ERequestMessageId)19245, (IMessage)(object)_003Crequest_003E5__2, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestCollectionSelect_003Ed__62>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MotorFightSelectCollectionResponse val3 = (MotorFightSelectCollectionResponse)val2.GetResult();
				if (val3 == null || (int)val3.ErrCode != 0)
				{
					result = false;
				}
				else
				{
					MotorcycleArrowGenerate generate = motorcycleArrowSubController.GetModel().Generate;
					HashSet<int> waitCollectionSelect = generate.WaitCollectionSelect;
					int num2 = generate.GenerateUniqueId(_003Crequest_003E5__2.SubLevelIndex, _003Crequest_003E5__2.WaveGroupIndex, _003Crequest_003E5__2.BossId);
					if (!waitCollectionSelect.Contains(num2))
					{
						KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]藏品选择找不到对应的boss", ("recordId", (object)num2));
					}
					else
					{
						waitCollectionSelect.Remove(num2);
					}
					if (waitCollectionSelect.Count == 0 && generate.IsFinish())
					{
						EventSystem.Instance.Emit(EEventName.MotorArrowSave);
						if (!generate.WaitToNextSubLevel)
						{
							motorcycleArrowSubController.EnterNextSubLevel();
						}
					}
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crequest_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crequest_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public MotorcycleArrowEffectManager EffectManager;

	private readonly ActivityPlayerHpHandle PlayerHpHandle = new ActivityPlayerHpHandle();

	public FTransformDouble TemptTransformDouble = new FTransformDouble();

	protected MotorcycleArrowInputHandler? InputHandler;

	protected MotorcycleArrowBlockHandler? BlockHandler;

	protected override void CreateModel()
	{
		EffectManager = MotorcycleArrowEffectManager.Create(this);
		SubModel = new MotorcycleArrowSubModel();
	}

	public MotorcycleArrowSubModel GetModel()
	{
		return (MotorcycleArrowSubModel)SubModel;
	}

	public override bool IsTargetMap(int instSubType)
	{
		return instSubType == 44;
	}

	protected override void InitEntityAndSkillDt()
	{
		base.InitEntityAndSkillDt();
		KscUtil.LoadDt<FKSCSceneSegmentTableRow>((UObject?)(object)KscEnv.Instance.KscWorld, GetModel().SceneSegmentDtPathMethod(), GetModel().SceneSegmentDataDt);
	}

	protected override void OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)22478, (Action<IMessage, CallbackStatus>)MotorFightRefreshSubLevelNotify);
		Net.Instance.Register((ENotifyMessageId)26380, (Action<IMessage, CallbackStatus>)MotorFightRoundInfoNotify);
		Net.Instance.Register((ENotifyMessageId)15088, (Action<IMessage, CallbackStatus>)MotorFightBossDropNotify);
		Net.Instance.Register((ENotifyMessageId)18613, (Action<IMessage, CallbackStatus>)MotorFightScoreNotify);
		Net.Instance.Register((ENotifyMessageId)27596, (Action<IMessage, CallbackStatus>)MotorFightMonsterDropNotify);
		Net.Instance.Register((ENotifyMessageId)18353, (Action<IMessage, CallbackStatus>)MotorFightAddBuffNotify);
		Net.Instance.Register((ENotifyMessageId)17969, (Action<IMessage, CallbackStatus>)MotorFightAddEnemyBuffNotify);
		Net.Instance.Register((ENotifyMessageId)27020, (Action<IMessage, CallbackStatus>)MotorFightAddCollectionNotify);
		Net.Instance.Register((ENotifyMessageId)16712, (Action<IMessage, CallbackStatus>)MotorFightRefreshCollectionTimesChangeNotify);
		TemptTransformDouble.SetScale3D(ref Vector.OneVectorDouble);
	}

	protected override void OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)22478);
		Net.Instance.UnRegister((ENotifyMessageId)26380);
		Net.Instance.UnRegister((ENotifyMessageId)15088);
		Net.Instance.UnRegister((ENotifyMessageId)18613);
		Net.Instance.UnRegister((ENotifyMessageId)27596);
		Net.Instance.UnRegister((ENotifyMessageId)18353);
		Net.Instance.UnRegister((ENotifyMessageId)17969);
		Net.Instance.UnRegister((ENotifyMessageId)27020);
		Net.Instance.UnRegister((ENotifyMessageId)16712);
	}

	protected override void OnInitMap()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected Obj, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		InitPropertyConfigs();
		InstanceDungeon value = GameModeModel.Instance.InstanceDungeon.Value;
		int id = value.Id;
		Nullable levelByInstId = MotorcycleArrowConfig.Instance.GetLevelByInstId(id);
		if (!levelByInstId.HasValue)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]关卡配置为空", ("instanceId", (object)id));
			return;
		}
		MotorcycleArrowSubModel model = GetModel();
		model.LevelConfig = levelByInstId;
		model.MotorArrowDropThreshold = ConfigCommonParamById.GetIntConfig("MotorArrowDropThreshold") ?? 1000;
		model.MotorArrowAccelerateTime = ConfigCommonParamById.GetFloatConfig("MotorArrowAccelerateTime").GetValueOrDefault();
		model.MotorArrowDecelerateTime = ConfigCommonParamById.GetFloatConfig("MotorArrowDecelerateTime").GetValueOrDefault();
		int num = 0;
		model.WaveGroupCount.Clear();
		model.WaveGroupCount.Add(0);
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			MotorFightMainLevel value2 = levelByInstId.Value;
			if (num3 >= value2.GetSubLevelsArray().Length)
			{
				break;
			}
			value2 = levelByInstId.Value;
			int id2 = value2.GetSubLevelsArray()[num2];
			Nullable subLevelByInstId = MotorcycleArrowConfig.Instance.GetSubLevelByInstId(id2);
			int num4 = num;
			int? num5;
			if (!subLevelByInstId.HasValue)
			{
				num5 = null;
			}
			else
			{
				MotorFightSubLevel valueOrDefault = subLevelByInstId.GetValueOrDefault();
				num5 = valueOrDefault.GetWaveGroupIdsArray()?.Length;
			}
			int? num6 = num5;
			num = num4 + num6.GetValueOrDefault();
			model.WaveGroupCount.Add(num);
			num2++;
		}
		FDamageConfig val = new FDamageConfig();
		val.PcFontSizeScale = 0.6f;
		val.MobileFontSizeScale = 0.9f;
		val.MaxDamagePerFrame = 1;
		val.AtkDamageId = 13;
		val.CureDamageId = 14;
		val.EnableCompactNumberFormat = true;
		val.MergeDurationByDamageId.Add(13, 0.1f);
		DamageUiController.Instance.SetUeDamageConfig(val, hideDamageCritEffect: true);
		AddListenEvent();
		MotorcycleMusicPlayerModel.Instance.IncreaseDisableCount();
		PreloadModelNew.Instance.PreCreateEffect.SetForceLruCapacity(600);
	}

	protected override void OnWorldDone()
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		base.OnWorldDone();
		CreateVehicleKscEntity();
		InitBulletWorldGround();
		MotorcycleArrowSubModel model = GetModel();
		double worldTime = Time.Instance.WorldTime;
		MotorFightRoundInfoNotify? motorFightRoundInfo = model.MotorFightRoundInfo;
		model.LevelStartTime = (int)(worldTime - (double)(((motorFightRoundInfo != null) ? motorFightRoundInfo.GameTime : 0) * 1000));
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		if (kscWorld != null)
		{
			FOnKSCEntitySpawn val = DelegateUtils.ToManualReleaseDelegate<FOnKSCEntitySpawn>((Delegate)new _003C_003EA_007B00000018_007D<FTransformDouble, TArray<FKSC_SpawnEntity>>(OnKscEntitySpawn));
			kscWorld.AssignKSCEntitySpawn(ref val);
		}
		InitAttribute();
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("MotorArrowPlayerHurtUICueId").GetValueOrDefault();
		float valueOrDefault2 = ConfigCommonParamById.GetFloatConfig("MotorArrowPlayerHurtUICueIdCD").GetValueOrDefault();
		PlayerHpHandle.Init(0L, 0f, valueOrDefault, (int)valueOrDefault2);
		KscHeadStateData kscPlayerHeadStateData = model.KscPlayerHeadStateData;
		if (kscPlayerHeadStateData != null)
		{
			PlayerHpHandle.OnPlayerHpChange(kscPlayerHeadStateData);
		}
		model.DelayShowCollectionSelectView = ConfigCommonParamById.GetFloatConfig("MotorArrowCollectionSelectDelay").GetValueOrDefault();
		MotorFightMainLevel value = model.LevelConfig.Value;
		PlayMusic(value.NormalMusic);
	}

	protected override void OnMapLoaded()
	{
		base.OnMapLoaded();
		InitSceneMovement();
		InitBulletWorld();
		EnterFirstSubLevel();
		TryAddPlayerAndMotorBuff();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new _003C_003EA_007B00000018_007D<FTransformDouble, TArray<FKSC_SpawnEntity>>(OnKscEntitySpawn));
		PreloadBuffDa();
	}

	public override void OnEntityRemoved(KscRemoveContext context, Dictionary<long, SimpleCombatEntityDieContext> protoContexts)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowSubModel model = GetModel();
		if (!model.IsGameOver)
		{
			model.Generate.OnEntityRemove(context.CreatureDataId, context.ReasonName, context.Location);
		}
		if (context.CreatureDataId == model.KscPlayerCreatureDataId)
		{
			RequestPlayerDead();
		}
	}

	protected override void OnWorldReset()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		ClearBulletWorld();
		RemoveListenEvent();
		RemoveInputHandler();
		EffectManager.Clear();
		PlayerHpHandle.Clear();
		MotorcycleMusicPlayerModel.Instance.DecreaseDisableCount();
		MotorcycleArrowSubModel model = GetModel();
		MotorFightMainLevel value = model.LevelConfig.Value;
		PlayMusic(value.StopMusic);
		PreloadModelNew.Instance.PreCreateEffect.SetForceLruCapacity(null);
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		object obj;
		if (kscWorld == null)
		{
			obj = null;
		}
		else
		{
			UKSC_SceneMovement sceneMovement = kscWorld.SceneMovement;
			obj = ((sceneMovement != null) ? sceneMovement.SceneSegments : null);
		}
		TArray<AKSC_SceneSegment> val = (TArray<AKSC_SceneSegment>)obj;
		if (val != null)
		{
			for (int i = 0; i < val.Num(); i++)
			{
				((AActor)val.Get(i)).K2_DestroyActor();
			}
			val.Empty(true);
		}
	}

	protected override void OnTick(float delta)
	{
		TickBossFight();
		GetModel().HeadStateManager.Tick();
		int motorcycleKscEntityId = GetModel().MotorcycleKscEntityId;
		if (motorcycleKscEntityId != 0)
		{
			KscSubModelBase? model = Model;
			((model != null && model.KscEntities.TryGetValue(motorcycleKscEntityId, out KscEntityHandle value)) ? value : null)?.SyncEntityLocation();
		}
	}

	protected override void InitBulletWorld()
	{
		base.InitBulletWorld();
		UDataTable val = ResourceSystem.Instance.Load<UDataTable>(MotorcycleArrowSubModel.BulletDtPath, "js_undefined");
		if (val != null && ((UnrealObject)val).IsValid())
		{
			GetModel().BulletDataTable = val;
		}
		else
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "加载子弹DT失败", default(ReadOnlySpan<(string, object)>));
		}
		UBulletWorld kuroBulletWorld = BulletModel.Instance.GetKuroBulletWorld();
		if (kuroBulletWorld != null && val != null)
		{
			kuroBulletWorld.AddCommonBulletDataTable(val);
		}
	}

	private void InitBulletWorldGround()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]InitBulletWorldGround", default(ReadOnlySpan<(string, object)>));
		UBulletWorld kuroBulletWorld = BulletModel.Instance.GetKuroBulletWorld();
		EntityHandle entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		if (entityHandle != null && entityHandle.Valid)
		{
			FVectorDouble actorLocation = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>().ActorLocation;
			if (kuroBulletWorld != null)
			{
				kuroBulletWorld.EnableFlatGroundByAbovePoint(actorLocation);
			}
		}
		else
		{
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "Ksc找不到玩家角色,未设置地面坐标", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void InitAttribute()
	{
		KscEnv.Instance.KscWorld.AttributeIdsWithMax.Add((EKSC_AttrType)211, (EKSC_AttrType)210);
		TMap<EKSC_AttrType, int> attributeEffectiveDamageType = KscEnv.Instance.KscWorld.AttributeEffectiveDamageType;
		attributeEffectiveDamageType.Add((EKSC_AttrType)20, GenerateMask(new EKSC_CalculateType[2]
		{
			default,
			(EKSC_CalculateType)3
		}));
		attributeEffectiveDamageType.Add((EKSC_AttrType)17, GenerateMask(new EKSC_CalculateType[1] { (EKSC_CalculateType)3 }));
	}

	private int GenerateMask(EKSC_CalculateType[] type)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (EKSC_CalculateType val in type)
		{
			if ((int)val < 32)
			{
				num |= 1 << (int)val;
			}
		}
		return num;
	}

	private void MotorFightRoundInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightRoundInfoNotify val = (MotorFightRoundInfoNotify)msg;
		MotorcycleArrowSubModel model = GetModel();
		model.MotorFightRoundInfo = val;
		foreach (MotorFightRoundCollectionPb collection in val.Collections)
		{
			model.ViewModeCollectionSelect.AddItemData(collection.CollectionId);
		}
		model.ViewModeCollectionSelect.SetMaxRefreshCount(val.RefreshCollectionTimes);
		model.Score = val.Score;
		model.SubLevelIndex = val.PassSubLevelIndex + 1;
		UpdateBossIconPath();
		EffectManager.AddMonsterBornEffect((IList<MotorFightRoundBuffPb>)val.EnemyBuffs);
		EnterFirstSubLevel();
	}

	private void UpdateBossIconPath()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowSubModel model = GetModel();
		List<string> bossIconPathList = model.BossIconPathList;
		bossIconPathList.Clear();
		bool flag = false;
		foreach (int bossId in model.MotorFightRoundInfo.BossIds)
		{
			if (flag)
			{
				flag = false;
				continue;
			}
			Nullable bossRefreshById = MotorcycleArrowConfig.Instance.GetBossRefreshById(bossId);
			MotorcycleArrowConfig instance = MotorcycleArrowConfig.Instance;
			MotorFightBossRefresh value = bossRefreshById.Value;
			Nullable monsterConfigById = instance.GetMonsterConfigById(value.MonsterId);
			MotorMonster value2 = monsterConfigById.Value;
			bossIconPathList.Add(value2.TextureIcon);
			value2 = monsterConfigById.Value;
			if (value2.MonsterGroup > 0)
			{
				flag = true;
			}
		}
		int count = bossIconPathList.Count;
		MotorFightMainLevel value3 = model.LevelConfig.Value;
		if (count != value3.GetSubLevelsArray().Length)
		{
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("bossIconPathList", bossIconPathList);
			ref(string, object) reference = ref buffer[1];
			value3 = model.LevelConfig.Value;
			reference = ("SubLevels", value3.GetSubLevelsArray());
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld, "[摩托战斗]bossIconPathList长度与子关卡数不一致", buffer);
		}
	}

	public override void OnPlayerEntityCreated()
	{
		base.OnPlayerEntityCreated();
		MotorcycleArrowSubModel model = GetModel();
		if (model.MotorFightRoundInfo.PlayerHp > 0)
		{
			AKSC_Entity kscPlayerEntity = model.KscPlayerEntity;
			if (kscPlayerEntity != null)
			{
				kscPlayerEntity.SetAttr((EKSC_AttrType)3, model.MotorFightRoundInfo.PlayerHp);
			}
		}
		TryAddPlayerAndMotorBuff();
	}

	public bool IsPlayerInitFinish()
	{
		MotorcycleArrowSubModel model = GetModel();
		if (model.KscPlayerEntityId != 0 && model.MotorcycleKscEntityId != 0)
		{
			return model.IsMapLoadOrWorldDone();
		}
		return false;
	}

	public void TryAddPlayerAndMotorBuff()
	{
		MotorcycleArrowSubModel model = GetModel();
		if (IsPlayerInitFinish())
		{
			EffectManager.AddPlayerBornEffect((IList<MotorFightRoundBuffPb>)model.MotorFightRoundInfo.Buffs);
			EffectManager.AddPlayerBornEffect(model.PendingPlayerBuff);
			model.PendingPlayerBuff.Clear();
		}
	}

	public void EnterFirstSubLevel()
	{
		MotorcycleArrowSubModel model = GetModel();
		if (model.IsMapLoadOrWorldDone() && model.MotorFightRoundInfo != null)
		{
			MotorFightRoundInfoNotify? motorFightRoundInfo = model.MotorFightRoundInfo;
			int num = ((motorFightRoundInfo != null) ? motorFightRoundInfo.PassSubLevelIndex : 0);
			EnterSubLevel(num + 1);
		}
	}

	public void EnterNextSubLevel()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowSubModel model = GetModel();
		int num = model.SubLevelIndex + 1;
		MotorFightMainLevel value = model.LevelConfig.Value;
		if (num < value.GetSubLevelsArray().Length)
		{
			EnterSubLevel(num);
		}
	}

	public void EnterSubLevel(int levelIndex)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowSubModel model = GetModel();
		MotorFightMainLevel value = model.LevelConfig.Value;
		int currentSubLevelId = value.GetSubLevelsArray()[levelIndex];
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("currentSubLevelId", currentSubLevelId);
		buffer[1] = ("levelIndex", levelIndex);
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld, "[摩托战斗]进入子关卡", buffer);
		Nullable subLevelByInstId = MotorcycleArrowConfig.Instance.GetSubLevelByInstId(currentSubLevelId);
		if (!subLevelByInstId.HasValue)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]子关卡配置为空", ("currentSubLevelId", (object)currentSubLevelId));
			return;
		}
		model.SubLevelIndex = levelIndex;
		model.CurrentGroupWaveIndex = 0;
		model.EndDistance = 0;
		model.IsInBossBattle = false;
		model.BossCreatureDataId = 0;
		model.CurrentSubLevelId = currentSubLevelId;
		model.SubLevelConfig = subLevelByInstId;
		model.Generate.Clear();
		MotorcycleArrowGenerate generate = model.Generate;
		MotorFightSubLevel value2 = subLevelByInstId.Value;
		generate.EndDistance = value2.DistanceToNext;
		EffectManager.OnEnterNextSubLevel();
		Vector playerDirect = model.PlayerDirect;
		value2 = subLevelByInstId.Value;
		Vector val = playerDirect.Multiply((double)value2.BornDistance, MathUtils.Instance.CommonTempVector);
		model.PlayerBornPos.Addition(val, model.Generate.BornPos);
		UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
		value = model.LevelConfig.Value;
		float baseWorldSpeed = value.BaseWorldSpeed;
		value2 = subLevelByInstId.Value;
		kscWorld2.SetWorldAttr((EKSC_WorldAttrType)4, (int)(baseWorldSpeed * value2.WorldSpeedMultiply * 0.0001f));
		KscEnv.Instance.KscWorld.SceneMovement.MoveDistance = 0f;
		value2 = subLevelByInstId.Value;
		if (value2.PreSegmentLength > 0)
		{
			model.InLoopSceneSegment = false;
			value2 = subLevelByInstId.Value;
			float num = value2.PreSegmentLength;
			value = model.LevelConfig.Value;
			int generateCount = (int)Math.Ceiling(num / value.SceneSegmentLength);
			value2 = subLevelByInstId.Value;
			SetSceneSegmentId(value2.PreSegmentId, generateCount);
		}
		else
		{
			model.InLoopSceneSegment = true;
			value2 = subLevelByInstId.Value;
			SetSceneSegmentId(value2.SegmentId, -1);
		}
		MotorFightEnterSubLevelRequest val2 = MotorFightEnterSubLevelRequest.Create();
		val2.SubLevelIndex = levelIndex;
		Net.Instance.Call((ERequestMessageId)28999, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			MotorFightEnterSubLevelResponse val3 = (MotorFightEnterSubLevelResponse)msg;
			if (val3 != null && (int)val3.ErrCode != 0)
			{
				UKSC_World? kscWorld3 = KscEnv.Instance.KscWorld;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Id", currentSubLevelId);
				buffer2[1] = ("ErrCode", val3.ErrCode);
				KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld3, "[摩托战斗]请求进入子关卡失败", buffer2);
			}
		}), 0);
	}

	public void InitSceneMovement()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowSubModel model = GetModel();
		Nullable levelConfig = model.LevelConfig;
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		UKSC_SceneMovement val = ((kscWorld != null) ? kscWorld.SceneMovement : null);
		if (val == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]场景移动组件为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		InstanceDungeonConfig instance = InstanceDungeonConfig.Instance;
		MotorFightMainLevel value = levelConfig.Value;
		Nullable config = instance.GetConfig(value.InstId);
		Vector playerBornPos = model.PlayerBornPos;
		InstanceDungeon value2 = config.Value;
		double num = value2.GetBornPositionArray()[0];
		value2 = config.Value;
		double num2 = value2.GetBornPositionArray()[1];
		value2 = config.Value;
		playerBornPos.Set(num, num2, (double)value2.GetBornPositionArray()[2]);
		Rotator playerBornRot = model.PlayerBornRot;
		value2 = config.Value;
		float num3 = value2.GetBornRotationArray()[0];
		value2 = config.Value;
		float num4 = value2.GetBornRotationArray()[2];
		value2 = config.Value;
		playerBornRot.Set(num3, num4, (float)value2.GetBornRotationArray()[1]);
		playerBornRot.Quaternion((Quat)null).RotateVector(Vector.ForwardVectorProxy, model.PlayerDirect);
		playerBornRot.Quaternion((Quat)null).RotateVector(Vector.RightVectorProxy, model.PlayerRight);
		float yaw = MathUtils.Instance.WrapAngle(playerBornRot.Yaw + 180f);
		model.Generate.SetBornRotation(playerBornRot.Pitch, yaw, playerBornRot.Roll);
		FRotator val2 = model.Generate.BornRotation.ToUeRotator();
		val.SetSegmentRotation(ref val2);
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		Vector playerBornPos2 = model.PlayerBornPos;
		Vector playerDirect = model.PlayerDirect;
		value = levelConfig.Value;
		playerBornPos2.Subtraction(playerDirect.Multiply((double)value.SceneSegmentLength, commonTempVector), commonTempVector);
		FVectorDouble val3 = commonTempVector.ToUeVector(false);
		val.D_SetMovementTarget(ref val3);
		value = levelConfig.Value;
		val.SceneSegmentLength = value.SceneSegmentLength;
		val.MoveDistance = 0f;
		FOnSceneSegmentFinish onSceneSegmentFinish = val.OnSceneSegmentFinish;
		if (onSceneSegmentFinish != null)
		{
			onSceneSegmentFinish.Bind((Action)OnSceneSegmentFinish);
		}
	}

	public void OnSceneSegmentFinish()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowSubModel model = GetModel();
		if (!model.InLoopSceneSegment)
		{
			model.InLoopSceneSegment = true;
			MotorFightSubLevel value = model.SubLevelConfig.Value;
			SetSceneSegmentId(value.SegmentId, -1);
		}
	}

	public void SetSceneSegmentId(int segmentId, int generateCount)
	{
		if (!GetModel().SceneSegmentDataDt.TryGetValue(segmentId, out (FKSCSceneSegmentTableRow, string) value))
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]场景段资产路径为空", ("segmentId", (object)segmentId));
			return;
		}
		string assetPath = value.Item2;
		if (string.IsNullOrEmpty(assetPath))
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]场景段资产路径为空", ("segmentId", (object)segmentId));
			return;
		}
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("assetPath", assetPath);
		buffer[1] = ("generateCount", generateCount);
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld, "开始加载[摩托战斗]场景段", buffer);
		KscUtil.AsyncLoadKscAsset<UKSC_DA_SceneSegmentContainer>(new LoadAssetParams<UKSC_DA_SceneSegmentContainer>
		{
			Context = (UObject?)(object)KscEnv.Instance.KscWorld,
			Id = segmentId,
			Path = assetPath,
			Callback = (UKSC_DA_SceneSegmentContainer resultAsset) =>
			{
				KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]场景段资产加载成功", ("assetPath", (object)assetPath));
				UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
				if (kscWorld2 != null)
				{
					UKSC_SceneMovement sceneMovement = kscWorld2.SceneMovement;
					if (sceneMovement != null)
					{
						sceneMovement.SetSceneSegment(resultAsset, generateCount);
					}
				}
			},
			FailCallback = (string error) =>
			{
				KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]场景段资产加载失败", ("assetPath", (object)assetPath));
			},
			KscWorldHandle = KscEnv.Instance.KscWorldHandle
		});
	}

	private void AddGenerate(GenerateGroup generateGroup, int waveId, int configId, EGenerateType generateType)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorFightWaveById = MotorcycleArrowConfig.Instance.GetMotorFightWaveById(waveId);
		if (!motorFightWaveById.HasValue)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]波次配置不存在", ("waveId", (object)waveId));
			return;
		}
		MathUtils instance = MathUtils.Instance;
		MotorFightWave value = motorFightWaveById.Value;
		float num = value.GetBornDistanceArray()[0];
		value = motorFightWaveById.Value;
		float randomFloatNumber = instance.GetRandomFloatNumber(num, (float)value.GetBornDistanceArray()[1]);
		if (generateType == EGenerateType.Boss)
		{
			Nullable bossRefreshById = MotorcycleArrowConfig.Instance.GetBossRefreshById(configId);
			int? num2;
			if (!bossRefreshById.HasValue)
			{
				num2 = null;
			}
			else
			{
				MotorFightBossRefresh valueOrDefault = bossRefreshById.GetValueOrDefault();
				num2 = valueOrDefault.BossType;
			}
			if (num2 == 1)
			{
				generateType = EGenerateType.Elite;
			}
		}
		List<IGenerate> generateList = generateGroup.GenerateList;
		Generate generate = new Generate();
		value = motorFightWaveById.Value;
		generate.BornTrack = value.BornTrack;
		generate.BornDistance = randomFloatNumber;
		generate.GenerateType = generateType;
		generate.RefreshId = configId;
		value = motorFightWaveById.Value;
		generate.BuffGateBornGroup = value.BuffGateBornGroup;
		generateList.Add(generate);
	}

	private void MotorFightAddWaveGroup(MotorFightWaveGroupPb data, int index)
	{
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowSubModel model = GetModel();
		Nullable motorFightWaveGroupById = MotorcycleArrowConfig.Instance.GetMotorFightWaveGroupById(data.WaveGroupId);
		if (!motorFightWaveGroupById.HasValue)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]波次组配置不存在", ("Id", (object)data.WaveGroupId));
			return;
		}
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("id", data.WaveGroupId);
		buffer[1] = ("monster", data.Monsters);
		buffer[2] = ("boss", data.Bosses);
		buffer[3] = ("BuffGates", data.BuffGates);
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld, "[摩托战斗]添加波次数据", buffer);
		GenerateGroup lastGenerateGroup = model.Generate.GetLastGenerateGroup();
		GenerateGroup generateGroup = model.Generate.CreateGenerateGroup();
		foreach (MotorFightMonsterPb monster in data.Monsters)
		{
			AddGenerate(generateGroup, monster.WaveId, monster.MonsterId, EGenerateType.Monster);
		}
		foreach (MotorFightBossPb boss in data.Bosses)
		{
			AddGenerate(generateGroup, boss.WaveId, boss.BossId, EGenerateType.Boss);
		}
		foreach (MotorFightBuffGatePb buffGate in data.BuffGates)
		{
			AddGenerate(generateGroup, buffGate.WaveId, buffGate.BuffGateId, EGenerateType.Buff);
		}
		if (lastGenerateGroup == null)
		{
			generateGroup.GroupStartDistance = KscEnv.Instance.KscWorld.SceneMovement.MoveDistance;
		}
		else
		{
			generateGroup.GroupStartDistance = lastGenerateGroup.GroupEndDistance;
		}
		generateGroup.WaveGroupId = data.WaveGroupId;
		generateGroup.WaveGroupIndex = index;
		MotorFightWaveGroup value = motorFightWaveGroupById.Value;
		generateGroup.BossFightTime = value.BossFightTime;
		float groupStartDistance = generateGroup.GroupStartDistance;
		value = motorFightWaveGroupById.Value;
		generateGroup.GroupEndDistance = groupStartDistance + (float)value.GroupLength;
		generateGroup.GenerateList.Sort((IGenerate a, IGenerate b) => a.BornDistance.CompareTo(b.BornDistance));
	}

	private void MotorFightRefreshSubLevelNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightRefreshSubLevelNotify val = (MotorFightRefreshSubLevelNotify)msg;
		if (KscEnv.Instance.KscWorld == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]不在KSC场景中", default(ReadOnlySpan<(string, object)>));
			return;
		}
		MotorcycleArrowSubModel model = GetModel();
		if (!model.IsCountDownEnd)
		{
			model.PendingMotorFightRefreshNotify = val;
		}
		else
		{
			ProcessPendingMotorFightRefreshNotify(val);
		}
	}

	private void ProcessPendingMotorFightRefreshNotify(MotorFightRefreshSubLevelNotify data, CallbackStatus? status = null)
	{
		MotorcycleArrowSubModel model = GetModel();
		if (data.SubLevelIndex != model.SubLevelIndex)
		{
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("SubLevelIndex", model.SubLevelIndex);
			buffer[1] = ("proto_SubLevelIndex", data.SubLevelIndex);
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld, "[摩托战斗]子关卡刷新SubLevelIndex不匹配", buffer);
			return;
		}
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]添加子关卡数据", ("index", (object)data.SubLevelIndex));
		for (int i = 0; i < data.WaveGroups.Count; i++)
		{
			MotorFightAddWaveGroup(data.WaveGroups[i], i);
		}
		model.EndDistance = (int)(model.Generate.GetLastGenerateGroup()?.GetEndDistance() ?? 0f);
		EventSystem.Instance.Emit(EEventName.MotorArrowSubLevelNotify, model.SubLevelIndex, p2: false);
		model.Generate.StartGenerate();
	}

	private void TryStartGenerate()
	{
		MotorcycleArrowSubModel model = GetModel();
		if (model.PendingMotorFightRefreshNotify != null)
		{
			ProcessPendingMotorFightRefreshNotify(model.PendingMotorFightRefreshNotify);
			model.PendingMotorFightRefreshNotify = null;
		}
	}

	public override void InitPropertyConfigs()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (GetModel() == null)
		{
			return;
		}
		IReadOnlyList<MotorFightAttr> configList = ConfigMotorFightAttrAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (MotorFightAttr item in configList)
		{
			MotorFightAttr current = item;
			GetModel().MotorPropertyConfigs[current.Id] = current;
		}
	}

	public override Dictionary<EKSC_AttrType, float> GetAttrsDefault(int propertyId)
	{
		GetModel().MotorPropertyConfigs.TryGetValue(propertyId, out var value);
		return new Dictionary<EKSC_AttrType, float>
		{
			[(EKSC_AttrType)2] = value.LifeMax,
			[(EKSC_AttrType)3] = value.Life,
			[(EKSC_AttrType)13] = value.LifeMax,
			[(EKSC_AttrType)7] = value.Atk,
			[(EKSC_AttrType)4] = value.Shield,
			[(EKSC_AttrType)8] = value.Crit,
			[(EKSC_AttrType)9] = value.CritDamage,
			[(EKSC_AttrType)11] = value.AtkChange,
			[(EKSC_AttrType)12] = value.MaxLifeShieldChange,
			[(EKSC_AttrType)14] = value.CritChange,
			[(EKSC_AttrType)15] = value.DamageChange,
			[(EKSC_AttrType)16] = value.DamageReduce,
			[(EKSC_AttrType)17] = value.DamageLifeSteal,
			[(EKSC_AttrType)36] = value.HealedChange,
			[(EKSC_AttrType)19] = value.DamageReduceCollision,
			[(EKSC_AttrType)18] = value.HealBase,
			[(EKSC_AttrType)190] = value.MoveSpeed,
			[(EKSC_AttrType)20] = value.DamageAbsorptionCount,
			[(EKSC_AttrType)220] = value.AttackSpeed,
			[(EKSC_AttrType)221] = value.AttackSpeedChange
		};
	}

	public Dictionary<int, int> GetOverrideAttrs(GenerateGroup group, int propertyId)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		GetModel().MotorPropertyConfigs.TryGetValue(propertyId, out var value);
		Nullable motorFightWaveGroupById = MotorcycleArrowConfig.Instance.GetMotorFightWaveGroupById(group.WaveGroupId);
		Nullable subLevelConfig = GetModel().SubLevelConfig;
		if (!motorFightWaveGroupById.HasValue || !subLevelConfig.HasValue)
		{
			return dictionary;
		}
		MotorFightWaveGroup value2 = motorFightWaveGroupById.Value;
		int[] attrRateArray = value2.GetAttrRateArray();
		MotorFightSubLevel value3 = subLevelConfig.Value;
		int[] levelAttrRateArray = value3.GetLevelAttrRateArray();
		dictionary[7] = (int)Math.Ceiling((float)(value.Atk * attrRateArray[0]) * 0.0001f * (float)levelAttrRateArray[0] * 0.0001f);
		float num = (float)attrRateArray[1] * 0.0001f * (float)levelAttrRateArray[1] * 0.0001f;
		dictionary[3] = (int)Math.Ceiling((float)value.Life * num);
		dictionary[2] = (int)Math.Ceiling((float)value.LifeMax * num);
		dictionary[13] = (int)Math.Ceiling((float)value.LifeMax * num);
		dictionary[20] = (int)Math.Ceiling((float)(value.DamageAbsorptionCount * attrRateArray[2]) * 0.0001f * (float)levelAttrRateArray[2] * 0.0001f);
		return dictionary;
	}

	public void AddListenEvent()
	{
		EventSystem.Instance.Add(EEventName.OnVehicleActivate, (Delegate)new Action<Entity>(OnVehicleActivate));
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnCharacterActivate);
		EventSystem.Instance.Add(EEventName.LevelGamePlayPrepareCountDownEnd, (Action)OnCountDownEnd);
		EventSystem.Instance.Add(EEventName.MotorArrowGameOver, (Action)EventOnMotorArrowGameOver);
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
	}

	public void RemoveListenEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnVehicleActivate, (Delegate)new Action<Entity>(OnVehicleActivate));
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnCharacterActivate);
		EventSystem.Instance.Remove(EEventName.LevelGamePlayPrepareCountDownEnd, (Action)OnCountDownEnd);
		EventSystem.Instance.Remove(EEventName.MotorArrowGameOver, (Action)EventOnMotorArrowGameOver);
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
	}

	private void OnCountDownEnd()
	{
		GetModel().IsCountDownEnd = true;
		TryStartGenerate();
	}

	private void OnVehicleActivate(Entity vehicle)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		MotorcycleArrowSubModel model = GetModel();
		if ((int)(vehicle.GetComponent<BaseVehiclePerformComponent>()?.VehicleType).GetValueOrDefault() == 5)
		{
			long? num = vehicle.GetComponent<CreatureDataComponent>()?.GetCreatureDataId();
			if (model.MotorcycleCreatureDataId != 0L)
			{
				KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]重复的摩托", ("creatureId", (object)num));
				return;
			}
			if (!num.HasValue)
			{
				KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]摩托没有CreatureDataId", default(ReadOnlySpan<(string, object)>));
				return;
			}
			model.MotorcycleCreatureDataId = num.Value;
			CreateVehicleKscEntity();
			TryAutoDriver();
		}
	}

	private void OnCharacterActivate()
	{
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]玩家编队创建完毕", default(ReadOnlySpan<(string, object)>));
		TryAutoDriver();
	}

	public void CreateVehicleKscEntity()
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowSubModel model = GetModel();
		if (model.KscInitState != EKscInitState.WorldDone || model.MotorcycleCreatureDataId == 0L)
		{
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("KscInitState", model.KscInitState);
			buffer[1] = ("id", model.MotorcycleCreatureDataId);
			KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld, "[摩托战斗]等待创建摩托实体", buffer);
			return;
		}
		WorldEntity worldEntity = CreatureModel.Instance?.GetEntity(model.MotorcycleCreatureDataId)?.Entity;
		if (worldEntity == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]没有找到摩托实体", ("id", (object)model.MotorcycleCreatureDataId));
			return;
		}
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]添加Ksc摩托实体", ("motorcycle", (object)model.MotorcycleCreatureDataId));
		FTransformDouble actorTransform = ((Entity)worldEntity).GetComponent<BaseActorComponent>().ActorTransform;
		KuroSimpleCombatController.Instance.AddEntityDt(model.MotorcycleCreatureDataId, 1002, null, actorTransform, (AKSC_Entity kscEntity) =>
		{
			model.SetMotorcycleKscEntity(kscEntity);
			TryAddPlayerAndMotorBuff();
		});
	}

	public void TryAutoDriver()
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowSubModel model = GetModel();
		if (model.MotorcycleCreatureDataId == 0L || !SceneTeamModel.Instance.IsTeamReady)
		{
			return;
		}
		WorldEntity worldEntity = CreatureModel.Instance?.GetEntity(model.MotorcycleCreatureDataId)?.Entity;
		BaseVehiclePerformComponent baseVehiclePerformComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseVehiclePerformComponent>() : null);
		if (baseVehiclePerformComponent == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]自动上车失败:vehiclePerformComp为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		WorldEntity worldEntity2 = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity2 == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]自动上车失败:玩家实体为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		VehicleActorComponent component = ((Entity)worldEntity).GetComponent<VehicleActorComponent>();
		float valueOrDefault = ConfigCommonParamById.GetFloatConfig("MotorFloorToCenter").GetValueOrDefault();
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		commonTempVector.DeepCopy(model.PlayerBornPos);
		commonTempVector.Z += (double)valueOrDefault;
		model.MotorPosZ = (int)commonTempVector.Z;
		FQuat val = model.PlayerBornRot.Quaternion((Quat)null).ToUeQuat();
		FVectorDouble val2 = commonTempVector.ToUeVector(false);
		FVector val3 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
		FTransformDouble value = new FTransformDouble(ref val, ref val2, ref val3);
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]自动上车", default(ReadOnlySpan<(string, object)>));
		component?.SetActorTransform(value, "SummonAndRideMotorcycle", sweep: false);
		baseVehiclePerformComponent?.TryEnterAtOnce((Entity)(object)worldEntity2, 0);
		VehicleMoveComponent component2 = ((Entity)worldEntity).GetComponent<VehicleMoveComponent>();
		if (component2 != null)
		{
			component2.IsSpecialMove = true;
			component2.DisableUeMovementTick("摩托箭箭箭");
			component2.SetMotorSubState((EMotorSubState)1, ESetMotorSubStateSource.MotorArrowCombat);
			component2.VehicleMovement.MoveMotorcycle(Vector.ZeroVectorProxy.ToUeVectorOld(), FQuat.Identity, false);
		}
		string stringConfig = ConfigCommonParamById.GetStringConfig("MotorArrowEngineAudioEvent");
		if (!string.IsNullOrEmpty(stringConfig))
		{
			((worldEntity != null) ? ((Entity)worldEntity).GetComponent<MotorcycleAudioComponent>() : null)?.SetAudioEventOverride(EMotorMoveAudioEvent.MotorEngine, stringConfig);
		}
		AddInputHandler();
	}

	protected bool AddInputHandler()
	{
		if (InputHandler == null)
		{
			InputHandler = new MotorcycleArrowInputHandler();
		}
		if (BlockHandler == null)
		{
			BlockHandler = new MotorcycleArrowBlockHandler();
		}
		InputController.Instance.AddInputHandler(InputHandler);
		InputController.Instance.AddInputHandler(BlockHandler);
		KscLog.Info(KscLog.EModule.Input, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]添加输入处理", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	protected void RemoveInputHandler()
	{
		if (InputHandler != null)
		{
			InputController.Instance.RemoveInputHandler(InputHandler);
			InputHandler = null;
		}
		if (BlockHandler != null)
		{
			InputController.Instance.RemoveInputHandler(BlockHandler);
			BlockHandler = null;
		}
		KscLog.Info(KscLog.EModule.Input, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]移除输入处理", default(ReadOnlySpan<(string, object)>));
	}

	private void UpdateRollAngle(float deltaTime, float rightInput)
	{
		MotorcycleArrowSubModel model = GetModel();
		int num = ((rightInput > 0f) ? 18 : ((rightInput < 0f) ? (-18) : 0));
		float num2 = 50f * deltaTime;
		if (model.MotorRollRot < num)
		{
			model.MotorRollRot = (int)Math.Min((float)model.MotorRollRot + num2, num);
		}
		else if (model.MotorRollRot > num)
		{
			model.MotorRollRot = (int)Math.Max((float)model.MotorRollRot - num2, num);
		}
	}

	private void UpdateCurrentSpeed(float rightInput, float deltaTime, float moveSpeed)
	{
		MotorcycleArrowSubModel model = GetModel();
		float num;
		if (rightInput == 0f)
		{
			num = 0f;
		}
		else
		{
			num = ((rightInput > 0f) ? moveSpeed : (0f - moveSpeed));
		}
		float num2 = model.MotorArrowCurSpeed;
		if (num2 == 0f && num == 0f)
		{
			return;
		}
		float num3 = num - num2;
		if (num3 != 0f)
		{
			float num4 = ((num == 0f) ? model.MotorArrowDecelerateTime : model.MotorArrowAccelerateTime);
			if ((num2 > 0f && num < 0f) || (num2 < 0f && num > 0f))
			{
				num2 = 0f;
			}
			float num5 = ((num4 > 0f) ? (moveSpeed / num4 * deltaTime) : Math.Abs(num3));
			num2 = ((!(num3 > 0f)) ? Math.Max(num2 - num5, num) : Math.Min(num2 + num5, num));
			model.MotorArrowCurSpeed = (int)num2;
		}
	}

	public void MoveRight(float rightInput, float deltaTime)
	{
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowSubModel model = GetModel();
		deltaTime *= Time.Instance.TimeDilation;
		if (model.MotorcycleCreatureDataId == 0L)
		{
			return;
		}
		WorldEntity worldEntity = CreatureModel.Instance?.GetEntity(model.MotorcycleCreatureDataId)?.Entity;
		VehicleActorComponent component = ((Entity)worldEntity).GetComponent<VehicleActorComponent>();
		if (component == null || model.MotorcycleKscEntity == null || !((UnrealObject)model.MotorcycleKscEntity).IsValid())
		{
			return;
		}
		UKSC_SkillComp skillComp = model.MotorcycleKscEntity.GetSkillComp();
		object obj;
		if (skillComp == null)
		{
			obj = null;
		}
		else
		{
			UKSC_AttrSet attrSet_ = skillComp.AttrSet_;
			obj = ((attrSet_ != null) ? attrSet_.Attrs_ : null);
		}
		TMap<EKSC_AttrType, int> val = (TMap<EKSC_AttrType, int>)obj;
		if (val == null)
		{
			return;
		}
		int valueOrDefault = ((IReadOnlyDictionary<EKSC_AttrType, int>)val).GetValueOrDefault((EKSC_AttrType)190, 0);
		VehicleMoveComponent component2 = ((Entity)worldEntity).GetComponent<VehicleMoveComponent>();
		if (component2 != null)
		{
			UKuroVehicleMovementComponent vehicleMovement = component2.VehicleMovement;
			int worldAttr = KscEnv.Instance.KscWorld.GetWorldAttr((EKSC_WorldAttrType)4);
			int worldAttr2 = KscEnv.Instance.KscWorld.GetWorldAttr((EKSC_WorldAttrType)5);
			float num = (float)worldAttr * (1f + (float)worldAttr2 * 0.0001f);
			component2.SetForceSpeed((IVector)(object)Vector.Create((double)num, (double)(rightInput * (float)valueOrDefault), 0.0));
			if (((vehicleMovement != null) ? vehicleMovement.WheelDisplayInfosObj : null) != null && vehicleMovement.WheelDisplayInfosObj.DisplayInfos.Num() >= 2)
			{
				vehicleMovement.WheelDisplayInfosObj.DisplayInfos.Get(0).WheelSpeed = num;
				vehicleMovement.WheelDisplayInfosObj.DisplayInfos.Get(1).WheelSpeed = num;
				vehicleMovement.WheelDisplayInfosObj.DisplayInfos.Get(0).WheelAccel = 10f;
				vehicleMovement.WheelDisplayInfosObj.DisplayInfos.Get(1).WheelAccel = 10f;
			}
			if (vehicleMovement != null)
			{
				vehicleMovement.SetMotorInput(new FVector(0f, rightInput, 0f), 0f, 0f, (Nullable)new FVector(0f, 0f, 0f));
			}
		}
		UpdateRollAngle(deltaTime, rightInput);
		MathUtils.Instance.CommonTempRotator.Set(0f, 0f, (float)model.MotorRollRot);
		UpdateCurrentSpeed(rightInput, deltaTime, valueOrDefault);
		float num2 = deltaTime * (float)model.MotorArrowCurSpeed;
		float num3 = (float)model.MotorHorizontalMoveDistance + num2;
		model.MotorHorizontalMoveDistance = (int)MathUtils.Instance.Clamp(num3, -1000f, 1000f);
		float num4 = (float)model.MotorHorizontalMoveDistance - num3 + num2;
		Vector actorLocationProxy = component.ActorLocationProxy;
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		actorLocationProxy.Addition(model.PlayerRight.Multiply((double)num4, MathUtils.Instance.CommonTempVector2), commonTempVector);
		commonTempVector.Z = model.MotorPosZ;
		ref FTransformDouble temptTransformDouble = ref TemptTransformDouble;
		FRotator val2 = MathUtils.Instance.CommonTempRotator.ToUeRotator();
		FQuat val3 = val2.Quaternion();
		temptTransformDouble.SetRotation(ref val3);
		ref FTransformDouble temptTransformDouble2 = ref TemptTransformDouble;
		FVectorDouble val4 = commonTempVector.ToUeVector(false);
		temptTransformDouble2.SetLocation(ref val4);
		component.SetActorTransform(TemptTransformDouble, "MotorcycleArrow", sweep: false);
	}

	public void ExecSkillAction()
	{
		MotorcycleArrowBattleSkillData motorcycleArrowBattleSkillData = GetModel().GetMotorcycleArrowBattleSkillData();
		if (!motorcycleArrowBattleSkillData.IsEnable() || !motorcycleArrowBattleSkillData.IsVisible())
		{
			return;
		}
		AKSC_Entity kscPlayerEntity = SubModel.KscPlayerEntity;
		if (kscPlayerEntity != null)
		{
			UKSC_SkillComp skillComp = kscPlayerEntity.GetSkillComp();
			TArray<UKSC_Skill> val = ((skillComp != null) ? skillComp.Skills_ : null);
			if (val != null && val.Num() > 0)
			{
				KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]技能释放成功", default(ReadOnlySpan<(string, object)>));
				kscPlayerEntity.TryActiveSKill(0);
			}
		}
	}

	public void RequestPlayerDead()
	{
		MotorFightPlayerDeadRequest val = MotorFightPlayerDeadRequest.Create();
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]通知玩家死亡", default(ReadOnlySpan<(string, object)>));
		OnMotorArrowGameOver(delayRemove: true);
		Net.Instance.Call((ERequestMessageId)22425, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			MotorFightPlayerDeadResponse val2 = (MotorFightPlayerDeadResponse)msg;
			if (val2 != null && (int)val2.ErrCode != 0)
			{
				KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]通知玩家死亡失败", ("ErrCode", (object)val2.ErrCode));
			}
		}), 0);
	}

	private void MotorFightScoreNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightScoreNotify val = (MotorFightScoreNotify)msg;
		MotorcycleArrowSubModel model = GetModel();
		model.Score = val.Score;
		EventSystem.Instance.Emit(EEventName.MotorArrowScoreUpdate, model.Score);
	}

	public static void RequestEnterInst(int levelId, bool isContinue, int roleId)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		MotorFightCtx val = MotorFightCtx.Create();
		Nullable levelByLevelId = MotorcycleArrowConfig.Instance.GetLevelByLevelId(levelId);
		if (!levelByLevelId.HasValue)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]副本进入请求异常：关卡配置为空", ("levelId", (object)levelId));
			return;
		}
		Nullable motorFightRoleById = MotorcycleArrowConfig.Instance.GetMotorFightRoleById(roleId);
		if (!motorFightRoleById.HasValue)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]副本进入请求异常：角色配置为空", ("roleId", (object)roleId));
			return;
		}
		val.Continue = isContinue;
		val.LevelId = levelId;
		val.RoleId = roleId;
		InstanceDungeonModel.Instance.InstanceEnterContentText.MotorFightCtx = val;
		InstanceDungeonController instance = InstanceDungeonController.Instance;
		MotorFightMainLevel value = levelByLevelId.Value;
		int instId = value.InstId;
		List<int> list = new List<int>();
		MotorFightRole value2 = motorFightRoleById.Value;
		list.Add(value2.TrialRole);
		UniTaskExtensions.Forget<bool>(instance.PrewarTeamFightRequest(instId, list));
	}

	public void OnBossCreate(int creatureId, int bossFightTime, string bossName)
	{
		MotorcycleArrowSubModel model = GetModel();
		model.BossCreatureDataId = creatureId;
		model.ActiveBossCount++;
		EventSystem.Instance.Emit(EEventName.MotorArrowBossCreate, bossName);
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		if (kscWorld != null)
		{
			kscWorld.SetWorldAttr((EKSC_WorldAttrType)6, 0);
		}
		OnBossFightStart(bossFightTime);
		EntityHandle? entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		if (entityHandle != null)
		{
			WorldEntity? entity = entityHandle.Entity;
			if (entity != null)
			{
				((Entity)entity).GetComponent<BaseTagComponent>()?.AddTag(GameplayTagUtils.GetTagIdByName("系统.活动.箭箭剑.boss战斗"));
			}
		}
	}

	public void OnBossFightStart(int bossFightTime)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowSubModel model = GetModel();
		model.IsInBossBattle = true;
		model.BossFightTime = bossFightTime;
		model.BossFightStartTime = (int)Time.Instance.WorldTime;
		MotorFightMainLevel value = model.LevelConfig.Value;
		PlayMusic(value.BossMusic);
		EventSystem.Instance.Emit(EEventName.MotorArrowBossStateChange, model.SubLevelIndex, EBossState.Battle);
	}

	public void TickBossFight()
	{
		MotorcycleArrowSubModel model = GetModel();
		if (model.IsInBossBattle && (double)model.BossFightTime <= Time.Instance.WorldTime - (double)model.BossFightStartTime)
		{
			model.IsInBossBattle = false;
			model.BossFightTime = 0;
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			if (kscWorld != null)
			{
				kscWorld.SetWorldAttr((EKSC_WorldAttrType)6, 2);
			}
		}
	}

	public void OnBossRemove()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowSubModel model = GetModel();
		EventSystem.Instance.Emit(EEventName.MotorArrowBossRemove);
		EntityHandle entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		model.ActiveBossCount--;
		if (model.ActiveBossCount > 0)
		{
			return;
		}
		EventSystem.Instance.Emit(EEventName.MotorArrowBossStateChange, model.SubLevelIndex, EBossState.Finish);
		MotorFightMainLevel value = model.LevelConfig.Value;
		PlayMusic(value.NormalMusic);
		if (entityHandle != null)
		{
			WorldEntity? entity = entityHandle.Entity;
			if (entity != null)
			{
				((Entity)entity).GetComponent<BaseTagComponent>()?.RemoveTag(GameplayTagUtils.GetTagIdByName("系统.活动.箭箭剑.boss战斗"));
			}
		}
	}

	public void MotorFightBossDropNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightBossDropNotify val = (MotorFightBossDropNotify)msg;
		MotorcycleArrowSubModel model = GetModel();
		if (model.DelayShowCollectionSelectViewTimer != null)
		{
			model.ViewModeCollectionSelect.PushPendingData(val);
			return;
		}
		model.ViewModeCollectionSelect.SetCollectionList(val);
		TryOpenCollectionSelectView();
	}

	private void TryOpenCollectionSelectView()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		MotorcycleArrowSubModel model = GetModel();
		if (model.IsGameOver)
		{
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]打开藏品选择界面失败:关卡已结束", default(ReadOnlySpan<(string, object)>));
		}
		else if (model.DelayShowCollectionSelectView > 0f)
		{
			model.DelayShowCollectionSelectViewTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				model.DelayShowCollectionSelectViewTimer = null;
				model.ViewModeCollectionSelect.OnOpenView();
				UiManager.Instance.OpenView(EUiViewName.MotorcycleArrowCollectionSelectView, model.ViewModeCollectionSelect);
			}), model.DelayShowCollectionSelectView, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			model.ViewModeCollectionSelect.OnOpenView();
			UiManager.Instance.OpenView(EUiViewName.MotorcycleArrowCollectionSelectView, model.ViewModeCollectionSelect);
		}
	}

	[AsyncStateMachine(typeof(_003CRequestCollectionSelect_003Ed__62))]
	public UniTask<bool> RequestCollectionSelect(MotorcycleArrowCollectionSelectViewModel viewModel, MotorcycleArrowCollectionItemData itemData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestCollectionSelect_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewModel = viewModel;
		obj.itemData = itemData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestCollectionSelect_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestCollectionRefresh_003Ed__63))]
	public UniTask<bool> RequestCollectionRefresh(MotorcycleArrowCollectionSelectViewModel viewModel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestCollectionRefresh_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewModel = viewModel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestCollectionRefresh_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void MotorFightAddCollectionNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		MotorFightAddCollectionNotify val = (MotorFightAddCollectionNotify)msg;
		MotorcycleArrowSubModel model = GetModel();
		foreach (MotorFightRoundCollectionPb collection in val.Collections)
		{
			model.ViewModeCollectionSelect.AddItemData(collection.CollectionId);
		}
	}

	public void MotorFightRefreshCollectionTimesChangeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightRefreshCollectionTimesChangeNotify val = (MotorFightRefreshCollectionTimesChangeNotify)msg;
		GetModel().ViewModeCollectionSelect.SetMaxRefreshCount(val.RefreshCollectionTimes);
	}

	private void MotorFightMonsterDropNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightMonsterDropNotify val = (MotorFightMonsterDropNotify)msg;
		GetModel().Generate.CreateBuffDropGate(val.SubLevelIndex, val.WaveGroupIndex, val.MonsterId, val.BuffGateId);
	}

	private void MotorFightAddBuffNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightAddBuffNotify val = (MotorFightAddBuffNotify)msg;
		if (!IsPlayerInitFinish())
		{
			GetModel().PendingPlayerBuff.AddRange((IEnumerable<MotorFightRoundBuffPb>)val.Buffs);
		}
		else
		{
			EffectManager.AddPlayerBornEffect((IList<MotorFightRoundBuffPb>)val.Buffs);
		}
	}

	protected void OnChangedTimeScale()
	{
		if (Time.Instance.TimeDilation > 0f)
		{
			TimerHandle? delayShowCollectionSelectViewTimer = GetModel().DelayShowCollectionSelectViewTimer;
			if (delayShowCollectionSelectViewTimer != null)
			{
				delayShowCollectionSelectViewTimer.Resume();
			}
		}
		else
		{
			TimerHandle? delayShowCollectionSelectViewTimer2 = GetModel().DelayShowCollectionSelectViewTimer;
			if (delayShowCollectionSelectViewTimer2 != null)
			{
				delayShowCollectionSelectViewTimer2.Pause();
			}
		}
	}

	protected override void OnHandleHeadHpInfo(FKSC_HeadHpContext headInfo)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Invalid comparison between Unknown and I4
		MotorcycleArrowSubModel model = GetModel();
		if ((int)headInfo.HeadUiType == 3)
		{
			long entityCreatureId = model.GetEntityCreatureId(headInfo.EntityId);
			model.Generate.BuffGateDescInfoMap.TryGetValue(entityCreatureId, out IBuffGateDesc value);
			if (value != null && value.IsDropBuffGate)
			{
				model.HeadStateManager.UpdateHeadState(() => new MotorcycleDropBuffGateHeadState(), headInfo, value);
			}
			else
			{
				model.HeadStateManager.UpdateHeadState(() => new MotorcycleBuffGateHeadState(), headInfo, value);
			}
		}
		else if ((int)headInfo.HeadUiType == 5)
		{
			model.HeadStateManager.UpdateHeadState(() => new DigitalHpHeadStateHeadState(), headInfo);
		}
		else if ((int)headInfo.HeadUiType == 4)
		{
			EventSystem.Instance.Emit<FKSC_HeadHpContext>(EEventName.MotorArrowBossHpChange, headInfo);
		}
		else
		{
			base.OnHandleHeadHpInfo(headInfo);
		}
	}

	protected override void OnHandlePlayerHeadHpInfo(KscHeadStateData kscPlayerHeadStateData, FKSC_HeadHpContext headInfo)
	{
		base.OnHandlePlayerHeadHpInfo(kscPlayerHeadStateData, headInfo);
		PlayerHpHandle.OnPlayerHpChange(kscPlayerHeadStateData);
	}

	private void OnKscEntitySpawn(FTransformDouble ueOwnerTransform, in TArray<FKSC_SpawnEntity> contexts)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleArrowGenerate generate = GetModel().Generate;
		GenerateGroup generateGroup = generate.GetCurGenerateGroup() ?? generate.GetLastGenerateGroup();
		if (generateGroup == null)
		{
			KscLog.Error(KscLog.EModule.Skill, (ELogAuthor)21, (UObject?)(object)KscEnv.Instance.KscWorld, "curGroup为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int num = contexts.Num();
		for (int i = 0; i < num; i++)
		{
			int spawnUid = generate.GetSpawnUid();
			FKSC_SpawnEntity val = contexts.Get(i);
			FTransformDouble entityTrans = val.EntityTrans;
			FTransformDouble transform = UKismetMathLibrary.D_ComposeTransforms(ref entityTrans, ref ueOwnerTransform);
			generate.SpawnMonsterByMonsterId(spawnUid, val.EntityId, transform, generateGroup);
		}
	}

	private void MotorFightAddEnemyBuffNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorFightAddEnemyBuffNotify val = (MotorFightAddEnemyBuffNotify)msg;
		EffectManager.AddMonsterBornEffect((IList<MotorFightRoundBuffPb>)val.EnemyBuffs);
	}

	public HashSet<int> GetMonsterExtraBuffs()
	{
		return EffectManager.MonsterBuff;
	}

	private void EventOnMotorArrowGameOver()
	{
		OnMotorArrowGameOver();
	}

	private void OnMotorArrowGameOver(bool delayRemove = false)
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected Obj, but got Unknown
		MotorcycleArrowSubModel model = GetModel();
		if (model.IsGameOver)
		{
			return;
		}
		model.Generate.StopGenerate();
		model.IsGameOver = true;
		long playerEntityId = model.KscPlayerCreatureDataId;
		long motorcycleEntityId = model.MotorcycleCreatureDataId;
		EntityHandle? entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		if (entityHandle != null)
		{
			WorldEntity? entity = entityHandle.Entity;
			if (entity != null)
			{
				((Entity)entity).GetComponent<BaseTagComponent>()?.RemoveTag(GameplayTagUtils.GetTagIdByName("系统.活动.箭箭剑.boss战斗"));
			}
		}
		TimerHandle? delayShowCollectionSelectViewTimer = model.DelayShowCollectionSelectViewTimer;
		if (delayShowCollectionSelectViewTimer != null && delayShowCollectionSelectViewTimer.Valid())
		{
			model.DelayShowCollectionSelectViewTimer.Remove();
			model.DelayShowCollectionSelectViewTimer = null;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.MotorcycleArrowCollectionSelectView))
		{
			UiManager.Instance.CloseView(EUiViewName.MotorcycleArrowCollectionSelectView);
		}
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]关卡结束移除实体", default(ReadOnlySpan<(string, object)>));
		if (delayRemove)
		{
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				CallBack();
			}), (Stat)null, (string)null);
		}
		else
		{
			CallBack();
		}
		void CallBack()
		{
			foreach (long allEntityId in model.GetAllEntityIds())
			{
				if (allEntityId != playerEntityId && allEntityId != motorcycleEntityId)
				{
					KuroSimpleCombatController.Instance.RemoveEntityByReasonType(allEntityId, EKscEntityRemoveReasonType.Dead);
				}
			}
		}
	}

	public void PlayMusic(string eventName)
	{
		if (!string.IsNullOrEmpty(eventName))
		{
			GetModel().AudioEventHandle = AudioSystem.Instance.PostEvent(eventName);
		}
	}

	public void PreloadBuffDa()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("MotorArrowPreloadBuff");
		if (intArrayConfig == null)
		{
			return;
		}
		foreach (int buffId in intArrayConfig)
		{
			Nullable config = ConfigKSCBuffById.GetConfig(buffId, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				KSCBuff valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.AssetPath;
			}
			string text = (string)obj;
			if (string.IsNullOrEmpty(text))
			{
				break;
			}
			LoadAssetParams<UKSC_DA_Buff> loadAssetParams = new LoadAssetParams<UKSC_DA_Buff>
			{
				Context = (UObject?)(object)KscEnv.Instance.KscWorld,
				Id = buffId,
				Path = text
			};
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			loadAssetParams.NativeContainer = ((kscWorld != null) ? kscWorld.LoadedBuffDa : null);
			loadAssetParams.Callback = (UKSC_DA_Buff resultAsset) =>
			{
				if (KuroSimpleCombatController.Instance.WorldInit)
				{
					UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
					if (kscWorld2 != null)
					{
						UKSC_BuffId buffData = kscWorld2.BuffData;
						if (buffData != null)
						{
							buffData.AddBuffDA((long)buffId, resultAsset);
						}
					}
				}
			};
			loadAssetParams.KscWorldHandle = KscEnv.Instance.KscWorldHandle;
			KscUtil.AsyncLoadKscAsset<UKSC_DA_Buff>(loadAssetParams);
		}
	}

	public MotorcycleArrowSubController()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
