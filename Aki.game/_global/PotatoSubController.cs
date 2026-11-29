using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.Module.Gamepad;
using CSharpScript.Game.Module.Kurotato;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;
using UnrealEngine.Extension;

public class PotatoSubController : KscSubControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadDodgeBuffAsync_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PotatoSubController _003C_003E4__this;

		private int _003CbuffId_003E5__2;

		private Awaiter<Dictionary<int, UKSC_DA_Buff>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PotatoSubController potatoSubController = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003CbuffId_003E5__2 = 950100219;
				}
				try
				{
					Awaiter<Dictionary<int, UKSC_DA_Buff>> val;
					if (num != 0)
					{
						val = KuroSimpleCombatController.Instance.LoadBuffAssets(new int[1] { _003CbuffId_003E5__2 }).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<int, UKSC_DA_Buff>>, _003CPreloadDodgeBuffAsync_003Ed__54>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					if (!val.GetResult().TryGetValue(_003CbuffId_003E5__2, out var value))
					{
						KscLog.Error(KscLog.EModule.Common, (ELogAuthor)21, null, "PreloadDodgeBuffAsync: Buff资源加载失败", ("buffId", (object)_003CbuffId_003E5__2));
					}
					else
					{
						potatoSubController.DodgeBuffDa = value;
					}
				}
				catch (Exception value2)
				{
					KscLog.Error(KscLog.EModule.Common, (ELogAuthor)21, (UObject?)null, $"PreloadDodgeBuffAsync: 异常 {value2}", default(ReadOnlySpan<(string, object)>));
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	public const int MULTI_RELATED_DAMAGE = 6;

	public const int ITEM_HEAL = 8;

	private const int PROPERTY_MIN = int.MinValue;

	private const int PROPERTY_MAX = int.MaxValue;

	private const string PLAYER_DEATH_FORCE_FEEDBACK_PATH = "/Game/Aki/Data/SimpleCombat/3_4Potato/Player/PlayerDeath_ForceFeedback.PlayerDeath_ForceFeedback";

	private EntityHandle? PlayerEntityHandle;

	private int WaveNum;

	private readonly PotatoEntityRedirectFilter EntityRedirectFilter = new PotatoEntityRedirectFilter();

	private TimerHandle? Timer;

	private bool NeedBroadcastPlayerOneHp;

	private CharacterSkillCdComponent? SkillCdComp;

	private CharacterSkillComponent? SkillComp;

	private UKSC_DA_Buff? DodgeBuffDa;

	protected override void OnInit()
	{
		base.OnInit();
		EnableSyncEntityTimeScaleToPlayer = true;
	}

	protected override void CreateModel()
	{
		SubModel = new PotatoSubModel();
	}

	public PotatoSubModel GetModel()
	{
		return (PotatoSubModel)SubModel;
	}

	public override bool IsTargetMap(int instSubType)
	{
		return instSubType == 51;
	}

	public override void InitPropertyConfigs()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		base.InitPropertyConfigs();
		PotatoSubModel model = GetModel();
		foreach (KurotatoProperty item in KurotatoConfig.Instance.GetAllProperty())
		{
			KurotatoProperty current = item;
			if (current.Min > int.MinValue)
			{
				model.PropertyLowerBoundMap[current.Id] = current.Min;
			}
			if (current.Max < int.MaxValue)
			{
				model.PropertyUpperBoundMap[current.Id] = current.Max;
			}
		}
	}

	protected override void InitConstVar()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		base.InitConstVar();
		int activityId = KurotatoModel.Instance.GetActivityId();
		Nullable activityConfig = KurotatoConfig.Instance.GetActivityConfig(activityId);
		float? num;
		if (!activityConfig.HasValue)
		{
			num = null;
		}
		else
		{
			KurotatoActivityConfig valueOrDefault = activityConfig.GetValueOrDefault();
			num = valueOrDefault.DamageDefenseConst;
		}
		float? num2 = num;
		string text = StringUtils.Format("ksc.damage.defense.const {0}", new string[1] { num2?.ToString() ?? "20" });
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, text, (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "fx.Niagara.SystemSimulation.AllowASync 0", (APlayerController)null);
	}

	protected override void OnInitMap()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		EnableSyncEntityTimeScaleToPlayer = true;
		FDamageConfig val = new FDamageConfig();
		val.PcFontSizeScale = 0.6f;
		val.MobileFontSizeScale = 0.9f;
		val.MaxDamagePerFrame = 1;
		DamageUiController.Instance.SetUeDamageConfig(val, hideDamageCritEffect: true);
	}

	protected override void OnMapLoaded()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(PreloadDodgeBuffAsync());
		InitBulletWorld();
		UBulletWorld kuroBulletWorld = BulletModel.Instance.GetKuroBulletWorld();
		if (kuroBulletWorld != null)
		{
			Nullable activityConfig = KurotatoModel.Instance.GetActivityConfig();
			if (activityConfig.HasValue)
			{
				int num = 0;
				KurotatoActivityConfig value;
				while (true)
				{
					int num2 = num;
					value = activityConfig.Value;
					if (num2 >= value.BulletCountMaxLength)
					{
						break;
					}
					value = activityConfig.Value;
					Nullable val = value.BulletCountMax(num);
					if (val.HasValue)
					{
						DicIntInt value2 = val.Value;
						int key = value2.Key;
						value2 = val.Value;
						kuroBulletWorld.SetBulletGroupMaxCountSingle(key, value2.Value);
					}
					num++;
				}
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					value = activityConfig.Value;
					if (num4 >= value.CameraShakeLength)
					{
						break;
					}
					value = activityConfig.Value;
					Nullable val2 = value.CameraShake(num3);
					if (val2.HasValue)
					{
						DicIntString value3 = val2.Value;
						int key2 = value3.Key;
						value3 = val2.Value;
						kuroBulletWorld.RegisterCameraShakeConfig(key2, value3.Value);
					}
					num3++;
				}
				value = activityConfig.Value;
				kuroBulletWorld.SetCameraShakeCooldown((double)value.CameraShakeCd);
			}
			kuroBulletWorld.RegisterBulletActionClassByTag(GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["系统.活动.土豆.爆炸子弹"]).Value, TSubclassOf<UBulletActionBase>.op_Implicit(UActionInitExplosionBulletPTT.StaticClass()));
		}
		UDataTable val3 = ResourceSystem.Instance.Load<UDataTable>(PotatoSubModel.BulletDtPath, "js_undefined");
		if (val3 != null && ((UnrealObject)val3).IsValid())
		{
			GetModel().BulletDataTable = val3;
		}
		else
		{
			Log.Instance.Error((ELogModule)293, (ELogAuthor)21, "加载子弹DT失败", default(ReadOnlySpan<(string, object)>));
		}
		UBulletWorld kuroBulletWorld2 = BulletModel.Instance.GetKuroBulletWorld();
		if (kuroBulletWorld2 != null && val3 != null)
		{
			kuroBulletWorld2.AddCommonBulletDataTable(val3);
		}
		UKSC_World kscWorld = KscEnv.Instance.KscWorld;
		UDataAsset val4 = ResourceSystem.Instance.Load<UDataAsset>(PotatoSubModel.HitContextTextDaPath, "js_undefined");
		if (kscWorld != null && val4 != null)
		{
			kscWorld.SetHitContextTextData((UKSC_DA_HitContextText)(object)((val4 is UKSC_DA_HitContextText) ? val4 : null));
		}
	}

	protected override void OnWorldDone()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UBulletWorld kuroBulletWorld = BulletModel.Instance.GetKuroBulletWorld();
		EntityHandle entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		if (entityHandle != null && entityHandle.Valid)
		{
			FVectorDouble actorLocation = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>().ActorLocation;
			if (kuroBulletWorld != null)
			{
				kuroBulletWorld.EnableFlatGroundByAbovePoint(actorLocation);
			}
			PlayerEntityHandle = entityHandle;
			SkillCdComp = ((Entity)entityHandle.Entity).GetComponent<CharacterSkillCdComponent>();
			SkillComp = ((Entity)entityHandle.Entity).GetComponent<CharacterSkillComponent>();
		}
		else
		{
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)KscEnv.Instance.KscWorld, "Ksc找不到玩家角色,未设置地面坐标", default(ReadOnlySpan<(string, object)>));
		}
		Timer = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
		{
			SyncWeaponDamage();
			SyncGoldGrowth();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnWorldReset()
	{
		if (Timer != null)
		{
			TimerSystem.Instance.Remove(Timer);
			Timer = null;
		}
		ClearBulletWorld();
		DodgeBuffDa = null;
		PlayerEntityHandle = null;
		SkillCdComp = null;
		SkillComp = null;
		WaveNum = 0;
	}

	protected override void OnClearMap()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "ksc.damage.defense.const 1520.0", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "fx.Niagara.SystemSimulation.AllowASync 1", (APlayerController)null);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		EventSystem.Instance.Add(EEventName.KurotatoOnWeaponUpdate, (Action)OnUpdateWeapon);
		EventSystem.Instance.Add<EKurotatoStep>(EEventName.KurotatoOnStepChanged, OnStepChanged);
	}

	protected override void RemoveEvents()
	{
		base.RemoveEvents();
		EventSystem.Instance.Remove(EEventName.KurotatoOnWeaponUpdate, (Action)OnUpdateWeapon);
		EventSystem.Instance.Remove<EKurotatoStep>(EEventName.KurotatoOnStepChanged, OnStepChanged);
	}

	public override void OnSystemInfoNotify()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = KurotatoConfig.Instance.GetLevelConfig(KurotatoModel.Instance.GetCurLevelId());
		if (levelConfig.HasValue)
		{
			UKSC_DA_WorldBoundsRound val = UE.NewObject<UKSC_DA_WorldBoundsRound>((UnrealUObject)(object)GlobalData.World, (string)null, (EObjectFlags)0);
			KurotatoLevel value = levelConfig.Value;
			val.WorldRadius = value.BoundRadius;
			value = levelConfig.Value;
			float num = value.BoundCenter(2);
			value = levelConfig.Value;
			double num2 = value.BoundCenter(0);
			value = levelConfig.Value;
			val.WorldCenterOffset = new FVectorDouble(num2, (double)value.BoundCenter(1), (double)num);
			((UKSC_DA_WorldBounds)val).GroundPositionZ = num;
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			if (kscWorld != null)
			{
				kscWorld.SetWorldBounds((UKSC_DA_WorldBounds)(object)val);
			}
		}
	}

	private void OnUpdateWeapon()
	{
		RefreshWeaponIndexInfo();
	}

	private void OnStepChanged(EKurotatoStep step)
	{
		if (step == EKurotatoStep.WaveUpdate)
		{
			WaveNum++;
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			if (kscWorld != null)
			{
				kscWorld.SetWorldAttr((EKSC_WorldAttrType)3, WaveNum);
			}
			ClearWeaponDamage();
			NeedBroadcastPlayerOneHp = KurotatoModel.Instance.GetIsSpecialWave();
			_ = NeedBroadcastPlayerOneHp;
		}
	}

	public override void OnEntityRemoved(KscRemoveContext context, Dictionary<long, SimpleCombatEntityDieContext> protoContexts)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		int? logicProxy = Model.GetLogicProxy(context.CreatureDataId);
		foreach (KeyValuePair<int, AKSC_Entity> item in GetModel().WeaponKscEntityMap)
		{
			if (item.Value.EntityId_ == logicProxy)
			{
				GetModel().WeaponKscEntityMap.Remove(item.Key);
				break;
			}
		}
		GetModel().DamageMap.Remove(context.CreatureDataId);
		IPotatoCombatInfo entity = GetModel().GetEntity(context.CreatureDataId);
		if (entity == null)
		{
			return;
		}
		if (entity.EntityType == EPotatoEntityType.Monster)
		{
			IPotatoActivityEntityInfo potatoActivityEntityInfo = (IPotatoActivityEntityInfo)entity;
			NotifyMonsterUpdate(potatoActivityEntityInfo.ConfigId, logicProxy.Value, isAdd: false);
		}
		else if (entity.EntityType == EPotatoEntityType.Structure)
		{
			IPotatoActivityEntityInfo potatoActivityEntityInfo2 = (IPotatoActivityEntityInfo)entity;
			NotifyStructureUpdate(potatoActivityEntityInfo2.ConfigId, logicProxy.Value, isAdd: false);
		}
		SimpleCombatEntityDieContext val = SimpleCombatEntityDieContext.Create();
		Vector val2 = Vector.Create();
		val2.X = (float)context.Location.X;
		val2.Y = (float)context.Location.Y;
		val2.Z = (float)context.Location.Z;
		val.DiePos = val2;
		Nullable dynamicFName = FNameUtil.GetDynamicFName(((object)context.ReasonName/*cast due to constrained. prefix*/).ToString());
		Nullable val3 = dynamicFName;
		FName dead = KscEntityRemoveReason.Dead;
		if (val3.HasValue && val3.GetValueOrDefault() == dead)
		{
			if (entity.EntityType == EPotatoEntityType.PlayerCharacter)
			{
				KurotatoRoleKilledCtxPb kurotatoRoleKilledCtxPb = KurotatoRoleKilledCtxPb.Create();
				val.KurotatoRoleKilledCtxPb = kurotatoRoleKilledCtxPb;
				PlayPlayerDeathForceFeedback();
				RemoveAllMonsterNextFrame();
			}
			else if (entity.EntityType == EPotatoEntityType.Structure)
			{
				KurotatoStructureKilledCtxPb kurotatoStructureKilledCtxPb = KurotatoStructureKilledCtxPb.Create();
				val.KurotatoStructureKilledCtxPb = kurotatoStructureKilledCtxPb;
			}
			else
			{
				KurotatoMonsterKilledCtxPb val4 = KurotatoMonsterKilledCtxPb.Create();
				val4.EntityId = context.KillerId;
				val.KurotatoMonsterKilledCtxPb = val4;
			}
		}
		else
		{
			val3 = dynamicFName;
			dead = KscEntityRemoveReason.Coin;
			if (!val3.HasValue || !(val3.GetValueOrDefault() == dead))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("creatureDataId", context.CreatureDataId);
				buffer[1] = ("reasonName", context.ReasonName);
				instance.Error((ELogModule)283, (ELogAuthor)21, "移除Potato实体失败: 未处理移除原因", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			KurotatoDropAbsorbedCtxPb kurotatoDropAbsorbedCtxPb = KurotatoDropAbsorbedCtxPb.Create();
			val.KurotatoDropAbsorbedCtxPb = kurotatoDropAbsorbedCtxPb;
		}
		protoContexts[context.CreatureDataId] = val;
	}

	private void RemoveAllMonsterNextFrame()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			List<IPotatoCombatInfo> list = new List<IPotatoCombatInfo>();
			GetModel().GetAllEntities(list);
			foreach (IPotatoCombatInfo item in list)
			{
				if (item.EntityType == EPotatoEntityType.Monster)
				{
					KuroSimpleCombatController.Instance.RemoveEntityByReasonType(item.Uid, EKscEntityRemoveReasonType.Dead);
				}
				else if (item.EntityType == EPotatoEntityType.GoldenCoin || item.EntityType == EPotatoEntityType.Weapon || item.EntityType == EPotatoEntityType.Structure)
				{
					KuroSimpleCombatController.Instance.RemoveEntityByReasonType(item.Uid, EKscEntityRemoveReasonType.Destroy);
				}
			}
		}), (Stat)null, (string)null);
	}

	private void PlayPlayerDeathForceFeedback()
	{
		if (!Info.Instance.IsInGamepad())
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<UKuroForceFeedbackEffect>("/Game/Aki/Data/SimpleCombat/3_4Potato/Player/PlayerDeath_ForceFeedback.PlayerDeath_ForceFeedback", (Action<UKuroForceFeedbackEffect, string>)((UKuroForceFeedbackEffect? effect, string loadPath) =>
		{
			if (effect != null)
			{
				GamepadController.Instance.PlayKuroForceFeedback(effect, null, bLooping: false, bIgnoreTimeDilation: false, bPlayWhilePaused: false, "PotatoPlayerDeath");
			}
		}), 100, "js_undefined");
	}

	protected override void CreateEntityFilter()
	{
		RedirectFilter = EntityRedirectFilter;
	}

	protected override EntityHandle? GetPossessedPlayerEntity()
	{
		return PlayerEntityHandle;
	}

	protected override bool AddInputLayer()
	{
		PotatoInputLayer inputLayer = GetInputLayer();
		if (inputLayer != null)
		{
			RemoveInputLayer();
		}
		if (InputController.Instance.CreateInputLayer(EInputLayer.Potato) is PotatoInputLayer layer)
		{
			EntityHandle possessedPlayerEntity = GetPossessedPlayerEntity();
			if (possessedPlayerEntity != null)
			{
				InputController.Instance.AddInputLayer(possessedPlayerEntity.Id, layer);
			}
			else
			{
				KscLog.Error(KscLog.EModule.Input, (ELogAuthor)21, (UObject?)(object)KscEnv.Instance.KscWorld, "Potato输入层加入异常,无法绑定实体", default(ReadOnlySpan<(string, object)>));
			}
			return true;
		}
		KscLog.Error(KscLog.EModule.Input, (ELogAuthor)21, (UObject?)(object)KscEnv.Instance.KscWorld, "Potato输入层加入异常", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	protected override bool RemoveInputLayer()
	{
		PotatoInputLayer inputLayer = GetInputLayer();
		if (inputLayer != null)
		{
			InputController.Instance.RemoveInputLayer(inputLayer);
			inputLayer.Clear();
			return true;
		}
		KscLog.Error(KscLog.EModule.Input, (ELogAuthor)21, (UObject?)(object)KscEnv.Instance.KscWorld, "Potato输入层移除异常", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	private PotatoInputLayer? GetInputLayer()
	{
		EntityHandle possessedPlayerEntity = GetPossessedPlayerEntity();
		if (possessedPlayerEntity != null)
		{
			return InputController.Instance.GetInputLayer(possessedPlayerEntity.Id, EInputLayer.Potato) as PotatoInputLayer;
		}
		return null;
	}

	protected override void AddKscPlayerEntity()
	{
		AddInputLayer();
	}

	public override void OnPlayerEntityCreated()
	{
		base.OnPlayerEntityCreated();
		PotatoSubModel model = GetModel();
		AKSC_Entity kscPlayerEntity = model.KscPlayerEntity;
		model.KscPlayerEntityId = ((kscPlayerEntity != null) ? kscPlayerEntity.EntityId_ : 0);
	}

	protected override void SyncPlayerTransform()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (GetModel().KscPlayerEntity == null)
		{
			return;
		}
		EntityHandle? playerEntityHandle = PlayerEntityHandle;
		if (playerEntityHandle != null && playerEntityHandle.Valid)
		{
			FTransformDouble val = ((AActor)((Entity)PlayerEntityHandle.Entity).GetComponent<CharacterActorComponent>().Actor).D_GetTransform();
			AKSC_Entity kscPlayerEntity = GetModel().KscPlayerEntity;
			if (kscPlayerEntity != null)
			{
				kscPlayerEntity.SetTransformByWorld(ref val);
			}
		}
	}

	public void OnWeaponCreated(AKSC_Entity kscEntity, int incId)
	{
		GetModel().WeaponKscEntityMap[incId] = kscEntity;
		OnSummonedCreated(kscEntity, isWeapon: true);
	}

	public void OnSummonedCreated(AKSC_Entity kscEntity, bool isWeapon = false)
	{
		PotatoSubModel model = GetModel();
		if (model.KscPlayerEntity == null)
		{
			KscLog.Error(KscLog.EModule.Load, (ELogAuthor)17, (UObject?)(object)kscEntity, "设置武器主人时玩家还未创建", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UKSC_Move moveComponent = kscEntity.GetMoveComponent();
		UKSC_Move_Around val = (UKSC_Move_Around)(object)((moveComponent is UKSC_Move_Around) ? moveComponent : null);
		if (val != null)
		{
			val.SetAroundTarget(model.KscPlayerEntity);
		}
		if (isWeapon)
		{
			RefreshWeaponIndexInfo();
		}
	}

	private void RefreshWeaponIndexInfo()
	{
		PotatoSubModel model = GetModel();
		List<IKurotatoWeaponData> holdWeaponData = KurotatoModel.Instance.GetHoldWeaponData();
		List<AKSC_Entity> list = new List<AKSC_Entity>();
		foreach (IKurotatoWeaponData item in holdWeaponData)
		{
			if (model.WeaponKscEntityMap.TryGetValue(item.IncId, out AKSC_Entity value))
			{
				list.Add(value);
			}
		}
		int count = list.Count;
		if (count <= 0)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			UKSC_Move moveComponent = list[i].GetMoveComponent();
			UKSC_Move_Around val = (UKSC_Move_Around)(object)((moveComponent is UKSC_Move_Around) ? moveComponent : null);
			if (val != null)
			{
				val.SetIndexInfo(count, i);
			}
		}
	}

	protected override void OnHandlePlayerHeadHpInfo(KscHeadStateData kscPlayerHeadStateData, FKSC_HeadHpContext headInfo)
	{
		base.OnHandlePlayerHeadHpInfo(kscPlayerHeadStateData, headInfo);
		if (NeedBroadcastPlayerOneHp && kscPlayerHeadStateData.Hp <= 1)
		{
			NeedBroadcastPlayerOneHp = false;
			EventSystem.Instance.Emit(EEventName.KurotatoPlayerOneHpLeft);
		}
	}

	public override void GmPrintInfo()
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		PotatoSubModel model = GetModel();
		List<string> list = new List<string> { "[ksc]Potato玩法" };
		list.Add($"玩家 EntityId:{model.KscPlayerEntityId}, 服务端Id:{model.KscPlayerCreatureDataId}");
		foreach (AKSC_Entity value in model.WeaponKscEntityMap.Values)
		{
			int entityId_ = value.EntityId_;
			list.Add($"武器 EntityId:{entityId_}, 服务端Id:{model.GetEntityCreatureId(entityId_)}");
		}
		list.Add("-------------------");
		string text = string.Join("\n", list);
		if (UKuroStaticLibrary.IsEditor((UObject)(object)GlobalData.World))
		{
			UWorld world = UObjectExtensions.GetWorld((UObject)(object)GlobalData.World);
			if (world != null)
			{
				UKismetSystemLibrary.PrintString((UObject)(object)world, text, true, false, (Nullable)new FLinearColor(0f, 0.66f, 1f, 1f), 10f);
			}
		}
	}

	public override void InitDamageConfigs()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Expected Obj, but got Unknown
		UKSC_World kscWorld = KscEnv.Instance.KscWorld;
		if (kscWorld == null)
		{
			KscLog.Error(KscLog.EModule.Load, (ELogAuthor)21, (UObject?)(object)KscEnv.Instance.KscWorld, "Potato InitDamageIdConfig failed", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UKSC_DamageId damageData = kscWorld.DamageData;
		if (damageData == null || !((UnrealObject)damageData).IsValid())
		{
			KscLog.Error(KscLog.EModule.Load, (ELogAuthor)21, (UObject?)(object)KscEnv.Instance.KscWorld, "Potato InitDamageIdConfig failed", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IReadOnlyList<KSCDamage> configList = ConfigKSCDamageByKscGameplayType.GetConfigList((int)Model.GameplayType, true);
		if (configList == null)
		{
			return;
		}
		foreach (KSCDamage item in configList)
		{
			KSCDamage current = item;
			if (current.CalculateType == 6)
			{
				FKSCDamage val = new FKSCDamage();
				val.DamageID = (int)current.Id;
				val.Knocked = current.Knocked;
				val.CalculateType = (EKSC_CalculateType)(byte)current.CalculateType;
				val.Element = (EKSC_Element)(byte)current.Element;
				val.CritAttrType = (EKSC_AttrType)(byte)current.CritAttrType;
				if (current.Amplify > 0)
				{
					val.RelatedInfos.Add(new FKSCDamageRelated
					{
						Amplify = (float)current.Amplify * 0.0001f,
						RelatedProperty = (EKSC_AttrType)(byte)current.RelatedProperty,
						MainDamageType = (EKSC_AttrType)(byte)current.MainDamageType,
						SubDamageType = (EKSC_AttrType)(byte)current.SubDamageType
					});
				}
				if (current.Amplify1 > 0)
				{
					val.RelatedInfos.Add(new FKSCDamageRelated
					{
						Amplify = (float)current.Amplify1 * 0.0001f,
						RelatedProperty = (EKSC_AttrType)(byte)current.RelatedProperty1,
						MainDamageType = (EKSC_AttrType)(byte)current.MainDamageType1,
						SubDamageType = (EKSC_AttrType)(byte)current.SubDamageType1
					});
				}
				if (current.Amplify2 > 0)
				{
					val.RelatedInfos.Add(new FKSCDamageRelated
					{
						Amplify = (float)current.Amplify2 * 0.0001f,
						RelatedProperty = (EKSC_AttrType)(byte)current.RelatedProperty2,
						MainDamageType = (EKSC_AttrType)(byte)current.MainDamageType2,
						SubDamageType = (EKSC_AttrType)(byte)current.SubDamageType2
					});
				}
				if (current.Amplify3 > 0)
				{
					val.RelatedInfos.Add(new FKSCDamageRelated
					{
						Amplify = (float)current.Amplify3 * 0.0001f,
						RelatedProperty = (EKSC_AttrType)(byte)current.RelatedProperty3,
						MainDamageType = (EKSC_AttrType)(byte)current.MainDamageType3,
						SubDamageType = (EKSC_AttrType)(byte)current.SubDamageType3
					});
				}
				damageData.AddDamageData((int)current.Id, ref val);
			}
			else
			{
				FKSCDamage val2 = new FKSCDamage();
				val2.DamageID = (int)current.Id;
				val2.CalculateType = (EKSC_CalculateType)(byte)current.CalculateType;
				val2.Element = (EKSC_Element)(byte)current.Element;
				val2.Amplify = (float)current.Amplify * 0.0001f;
				val2.RelatedProperty = (EKSC_AttrType)(byte)current.RelatedProperty;
				if (current.CalculateType == 8)
				{
					val2.RelatedInfos.Add(new FKSCDamageRelated
					{
						Amplify = 0f,
						RelatedProperty = (EKSC_AttrType)0,
						MainDamageType = (EKSC_AttrType)(byte)current.MainDamageType,
						SubDamageType = (EKSC_AttrType)0
					});
				}
				val2.CritAttrType = (EKSC_AttrType)(byte)current.CritAttrType;
				damageData.AddDamageData((int)current.Id, ref val2);
			}
		}
	}

	public override void SetAttrs(AKSC_Entity entity, int propertyId, Dictionary<int, int>? attributeMap = null)
	{
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Invalid comparison between Unknown and I4
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Invalid comparison between Unknown and I4
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		if (entity == null)
		{
			KscLog.Warn(KscLog.EModule.Attr, (ELogAuthor)17, (UObject?)(object)KscEnv.Instance.KscWorld, "Potato属性设置失败:异常Entity", ("propertyId", (object)propertyId));
			return;
		}
		KscSubModelBase? subModel = SubModel;
		KscEntityHandle kscEntityHandle = ((subModel != null && subModel.KscEntities.TryGetValue(entity.EntityId_, out KscEntityHandle value)) ? value : null);
		if (attributeMap == null || kscEntityHandle == null)
		{
			KscLog.Error(KscLog.EModule.Attr, (ELogAuthor)21, (UObject?)(object)KscEnv.Instance.KscWorld, "属性没有下发", ("entityId", (object)entity.EntityId_));
			return;
		}
		int num = Math.Max(1, attributeMap.TryGetValue(2, out var value2) ? value2 : 0);
		UKSC_SkillComp skillComp = entity.GetSkillComp();
		UKSC_AttrSet val = ((skillComp != null) ? skillComp.AttrSet_ : null);
		if (val != null)
		{
			val.Attrs_?.Empty(0);
			val.SourceAttrs_?.Empty(0);
			PotatoSubModel model = GetModel();
			foreach (KeyValuePair<int, int> item in model.PropertyUpperBoundMap)
			{
				val.AddUpperBoundLocker((EKSC_AttrType)(byte)item.Key, item.Value);
			}
			foreach (KeyValuePair<int, int> item2 in model.PropertyLowerBoundMap)
			{
				val.AddLowerBoundLocker((EKSC_AttrType)(byte)item2.Key, item2.Value);
			}
		}
		foreach (KeyValuePair<int, int> item3 in attributeMap)
		{
			EKSC_AttrType val2 = (EKSC_AttrType)(byte)item3.Key;
			int num2 = item3.Value;
			if ((int)val2 == 2)
			{
				num2 = num;
				kscEntityHandle.SetAttr(val2, num2);
			}
			else if ((int)val2 == 3)
			{
				num2 = Math.Min(num, num2);
			}
			else
			{
				kscEntityHandle.SetAttr(val2, num2);
			}
			entity.SetAttr(val2, num2);
		}
	}

	private void ClearWeaponDamage()
	{
		foreach (AKSC_Entity value in GetModel().WeaponKscEntityMap.Values)
		{
			value.SetAttr((EKSC_AttrType)225, 0);
		}
	}

	private void SyncWeaponDamage()
	{
		Dictionary<long, int> dictionary = new Dictionary<long, int>();
		bool flag = false;
		foreach (KeyValuePair<long, int> item in GetModel().DamageMap)
		{
			long key = item.Key;
			int value = item.Value;
			KscEntityHandle kscEntityHandle = GetModel().GetKscEntityHandle(key);
			if (kscEntityHandle == null || !kscEntityHandle.Valid)
			{
				continue;
			}
			AKSC_Entity? kscEntity = kscEntityHandle.KscEntity;
			object obj;
			if (kscEntity == null)
			{
				obj = null;
			}
			else
			{
				UKSC_SkillComp skillComp = kscEntity.GetSkillComp();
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
				int valueOrDefault = ((IReadOnlyDictionary<EKSC_AttrType, int>)val).GetValueOrDefault((EKSC_AttrType)225, 0);
				if (valueOrDefault != value)
				{
					GetModel().DamageMap[key] = valueOrDefault;
					dictionary[key] = valueOrDefault;
					flag = true;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		KurotatoSyncEntityDealDamagePush val2 = KurotatoSyncEntityDealDamagePush.Create();
		foreach (KeyValuePair<long, int> item2 in dictionary)
		{
			val2.EntityDealDamages.Add(item2.Key, item2.Value);
		}
		Net.Instance.Send((EPushMessageId)29411, (IMessage)(object)val2);
	}

	private void SyncGoldGrowth()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		int num = ((kscWorld != null) ? kscWorld.GetWorldAttr((EKSC_WorldAttrType)9) : 0);
		if (num > 0)
		{
			UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
			if (kscWorld2 != null)
			{
				kscWorld2.SetWorldAttr((EKSC_WorldAttrType)9, 0);
			}
			UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoGoldAdd(num));
		}
	}

	protected override void PushPlayerHp()
	{
	}

	public void NotifyMonsterUpdate(int configId, int kscEntityId, bool isAdd)
	{
		if (KurotatoConfig.Instance.GetMonsterRiskType(configId) == 3)
		{
			EventSystem.Instance.Emit(EEventName.KurotatoBossTrackedMarkerUpdate, kscEntityId, isAdd);
		}
	}

	public void NotifyStructureUpdate(int configId, int kscEntityId, bool isAdd)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable structureConfigById = KurotatoConfig.Instance.GetStructureConfigById(configId);
		if (structureConfigById.HasValue)
		{
			KurotatoStructure value = structureConfigById.Value;
			if (value.Type == "Tree")
			{
				EventSystem.Instance.Emit(EEventName.KurotatoTreasureBoxTrackedMarkerUpdate, kscEntityId, isAdd);
			}
		}
	}

	public void ExecSkillDodge()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		AKSC_Entity kscPlayerEntity = SubModel.KscPlayerEntity;
		if (kscPlayerEntity == null || SkillCdComp == null || SkillComp == null)
		{
			return;
		}
		if (DodgeBuffDa == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)21, (UObject?)null, "ExecSkillDodge: DodgeBuffDa未预加载", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int skillId = 700105;
		if (!SkillCdComp.IsSkillInCd(skillId))
		{
			UniTaskExtensions.Forget<bool>(SkillComp.BeginSkillAsync(skillId));
			kscPlayerEntity.ApplyBuffSelf(DodgeBuffDa);
		}
	}

	[AsyncStateMachine(typeof(_003CPreloadDodgeBuffAsync_003Ed__54))]
	private UniTask PreloadDodgeBuffAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadDodgeBuffAsync_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadDodgeBuffAsync_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
