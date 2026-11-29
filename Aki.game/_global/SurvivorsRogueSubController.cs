using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.KuroSimpleCombat;
using UnrealEngine;
using UnrealEngine.Extension;

public class SurvivorsRogueSubController : KscSubControllerBase
{
	private EntityHandle? PlayerEntityHandle;

	private CharacterSkillCdComponent? SkillCdComp;

	private CharacterSkillComponent? SkillComp;

	private readonly SurvivorsRogueEntityRedirectFilter EntityRedirectFilter = new SurvivorsRogueEntityRedirectFilter();

	private readonly ActivityPlayerHpHandle PlayerHpHandle = new ActivityPlayerHpHandle();

	protected override void CreateModel()
	{
		SubModel = new SurvivorsRogueSubModel();
	}

	public SurvivorsRogueSubModel GetModel()
	{
		return (SurvivorsRogueSubModel)SubModel;
	}

	public override bool IsTargetMap(int instSubType)
	{
		return instSubType == 41;
	}

	protected override void OnInitMap()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		FDamageConfig val = new FDamageConfig();
		val.PcFontSizeScale = 0.6f;
		val.MobileFontSizeScale = 0.9f;
		val.MaxDamagePerFrame = 1;
		DamageUiController.Instance.SetUeDamageConfig(val, hideDamageCritEffect: true);
	}

	protected override void OnMapLoaded()
	{
		InitBulletWorld();
		UDataTable val = ResourceSystem.Instance.Load<UDataTable>(SurvivorsRogueSubModel.BulletDtPath, "js_undefined");
		if (val != null && ((UnrealObject)val).IsValid())
		{
			GetModel().BulletDataTable = val;
		}
		else
		{
			Log.Instance.Error((ELogModule)293, (ELogAuthor)17, "加载子弹DT失败", default(ReadOnlySpan<(string, object)>));
		}
		UBulletWorld kuroBulletWorld = BulletModel.Instance.GetKuroBulletWorld();
		if (kuroBulletWorld != null && val != null)
		{
			kuroBulletWorld.AddCommonBulletDataTable(val);
		}
		AddTreeListener();
	}

	protected override void OnWorldDone()
	{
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
		PlayerHpHandle.Init();
		KscHeadStateData kscPlayerHeadStateData = GetModel().KscPlayerHeadStateData;
		if (kscPlayerHeadStateData != null)
		{
			PlayerHpHandle.OnPlayerHpChange(kscPlayerHeadStateData);
		}
	}

	protected override void OnWorldReset()
	{
		ClearBulletWorld();
		PlayerEntityHandle = null;
		SkillCdComp = null;
		RemoveTreeListener();
		PlayerHpHandle.Clear();
	}

	public override void OnEntityRemoved(KscRemoveContext context, Dictionary<long, SimpleCombatEntityDieContext> protoContexts)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		int? logicProxy = Model.GetLogicProxy(context.CreatureDataId);
		List<AKSC_Entity> weaponKscEntities = GetModel().WeaponKscEntities;
		for (int i = 0; i < weaponKscEntities.Count; i++)
		{
			if (weaponKscEntities[i].EntityId_ == logicProxy)
			{
				weaponKscEntities.RemoveAt(i);
				break;
			}
		}
		ISurvivorsRogueCombatInfo entity = GetModel().GetEntity(context.CreatureDataId);
		if (entity == null)
		{
			return;
		}
		if (entity.EntityType == ESurvivorsRogueEntityType.Monster && SurvivorsRogueConfig.Instance.IsBoss(entity.TemplateId))
		{
			EventSystem.Instance.Emit(EEventName.SurvivorsRogueBossTrackedMarkerUpdate, logicProxy.Value, p2: false);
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
			if (entity.EntityType == ESurvivorsRogueEntityType.PlayerCharacter)
			{
				SurvivorsRoleKilledCtxPb survivorsRoleKilledCtx = SurvivorsRoleKilledCtxPb.Create();
				val.SurvivorsRoleKilledCtx = survivorsRoleKilledCtx;
				RemoveAllMonsterNextFrame();
			}
			else
			{
				SurvivorsMonsterKilledCtxPb val4 = SurvivorsMonsterKilledCtxPb.Create();
				val4.EntityId = context.KillerId;
				val.SurvivorsMonsterKilledCtx = val4;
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
				instance.Error((ELogModule)283, (ELogAuthor)61, "移除幸存者实体失败: 未处理移除原因", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			SurvivorsGoldenCoinAbosorbedCtxPb survivorsGoldenCoinAbosorbedCtx = SurvivorsGoldenCoinAbosorbedCtxPb.Create();
			val.SurvivorsGoldenCoinAbosorbedCtx = survivorsGoldenCoinAbosorbedCtx;
		}
		protoContexts[context.CreatureDataId] = val;
	}

	private void RemoveAllMonsterNextFrame()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			List<ISurvivorsRogueCombatInfo> list = new List<ISurvivorsRogueCombatInfo>();
			GetModel().GetAllEntities(list);
			foreach (ISurvivorsRogueCombatInfo item in list)
			{
				if (item.EntityType == ESurvivorsRogueEntityType.Monster)
				{
					KuroSimpleCombatController.Instance.RemoveEntityByReasonType(item.Uid, EKscEntityRemoveReasonType.Dead);
				}
				else if (item.EntityType == ESurvivorsRogueEntityType.GoldenCoin)
				{
					KuroSimpleCombatController.Instance.RemoveEntityByReasonType(item.Uid, EKscEntityRemoveReasonType.Destroy);
				}
				else if (item.EntityType == ESurvivorsRogueEntityType.Weapon)
				{
					KuroSimpleCombatController.Instance.RemoveEntityByReasonType(item.Uid, EKscEntityRemoveReasonType.Destroy);
				}
			}
		}), (Stat)null, (string)null);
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
		SurvivorsRogueInputLayer inputLayer = GetInputLayer();
		if (inputLayer != null)
		{
			RemoveInputLayer();
		}
		if (InputController.Instance.CreateInputLayer(EInputLayer.SurvivorsRogue) is SurvivorsRogueInputLayer layer)
		{
			EntityHandle possessedPlayerEntity = GetPossessedPlayerEntity();
			if (possessedPlayerEntity != null)
			{
				InputController.Instance.AddInputLayer(possessedPlayerEntity.Id, layer);
			}
			else
			{
				KscLog.Error(KscLog.EModule.Input, (ELogAuthor)29, (UObject?)(object)KscEnv.Instance.KscWorld, "幸存者肉鸽输入层加入异常,无法绑定实体", default(ReadOnlySpan<(string, object)>));
			}
			return true;
		}
		KscLog.Error(KscLog.EModule.Input, (ELogAuthor)29, (UObject?)(object)KscEnv.Instance.KscWorld, "幸存者肉鸽输入层加入异常", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	protected override bool RemoveInputLayer()
	{
		SurvivorsRogueInputLayer inputLayer = GetInputLayer();
		if (inputLayer != null)
		{
			InputController.Instance.RemoveInputLayer(inputLayer);
			inputLayer.Clear();
			return true;
		}
		KscLog.Error(KscLog.EModule.Input, (ELogAuthor)29, (UObject?)(object)KscEnv.Instance.KscWorld, "幸存者肉鸽输入层移除异常", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	private SurvivorsRogueInputLayer? GetInputLayer()
	{
		EntityHandle possessedPlayerEntity = GetPossessedPlayerEntity();
		if (possessedPlayerEntity != null)
		{
			return InputController.Instance.GetInputLayer(possessedPlayerEntity.Id, EInputLayer.SurvivorsRogue) as SurvivorsRogueInputLayer;
		}
		return null;
	}

	protected override void AddKscPlayerEntity()
	{
		AddInputLayer();
	}

	public override void OnPlayerEntityCreated()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		base.OnPlayerEntityCreated();
		SurvivorsRogueSubModel model = GetModel();
		AKSC_Entity kscPlayerEntity = model.KscPlayerEntity;
		model.KscPlayerEntityId = ((kscPlayerEntity != null) ? kscPlayerEntity.EntityId_ : 0);
		int killComboStage = model.KillComboStage;
		if (killComboStage <= 0)
		{
			return;
		}
		Nullable curComboConfig = SurvivorsRogueModel.Instance.CurComboConfig;
		if (curComboConfig.HasValue)
		{
			SurvivorsCombo value = curComboConfig.Value;
			int num = value.GetPlayerBuffIdsArray()[killComboStage - 1];
			if (num != 0 && model.KscPlayerEntity != null)
			{
				KuroSimpleCombatController.Instance.ModifyBuffAsync(model.KscPlayerEntity.EntityId_, isAdd: true, num);
			}
		}
	}

	protected override void SyncPlayerTransform()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (GetModel().KscPlayerEntity == null && GetModel().WeaponKscEntities.Count <= 0)
		{
			return;
		}
		EntityHandle? playerEntityHandle = PlayerEntityHandle;
		if (playerEntityHandle == null || !playerEntityHandle.Valid)
		{
			return;
		}
		FTransformDouble val = ((AActor)((Entity)PlayerEntityHandle.Entity).GetComponent<CharacterActorComponent>().Actor).D_GetTransform();
		AKSC_Entity kscPlayerEntity = GetModel().KscPlayerEntity;
		if (kscPlayerEntity != null)
		{
			kscPlayerEntity.SetTransformByWorld(ref val);
		}
		foreach (AKSC_Entity weaponKscEntity in GetModel().WeaponKscEntities)
		{
			weaponKscEntity.SetTransformByWorld(ref val);
		}
	}

	public void OnWeaponCreated(AKSC_Entity kscEntity)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsRogueSubModel model = GetModel();
		model.WeaponKscEntities.Add(kscEntity);
		int killComboStage = model.KillComboStage;
		if (killComboStage <= 0)
		{
			return;
		}
		Nullable curComboConfig = SurvivorsRogueModel.Instance.CurComboConfig;
		if (curComboConfig.HasValue)
		{
			SurvivorsCombo value = curComboConfig.Value;
			int num = value.GetWeaponBuffIdsArray()[killComboStage - 1];
			if (num != 0)
			{
				KuroSimpleCombatController.Instance.ModifyBuffAsync(kscEntity.EntityId_, isAdd: true, num);
			}
		}
	}

	public void ExecSkillAction()
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		AKSC_Entity kscPlayerEntity = SubModel.KscPlayerEntity;
		if (kscPlayerEntity == null)
		{
			return;
		}
		int num = 0;
		UKSC_SkillComp skillComp = kscPlayerEntity.GetSkillComp();
		TArray<UKSC_Skill> val = ((skillComp != null) ? skillComp.Skills_ : null);
		if (val == null || val.Num() <= num || SkillCdComp == null)
		{
			return;
		}
		int skillId = 220003;
		if (SkillCdComp.IsSkillInCd(skillId))
		{
			return;
		}
		UKSC_Skill val2 = val.Get(num);
		if (val2.GetSkillCoolDownRemain() > 0f)
		{
			return;
		}
		kscPlayerEntity.TryActiveSKill(num);
		float skillCoolDownMax = val2.GetSkillCoolDownMax();
		SkillCdComp.ModifyCdInfo(skillId, skillCoolDownMax);
		SkillCdComp.StartCd(skillId, new ESkillGenre[1] { ESkillGenre.破弱技能13 });
		if (SkillComp == null)
		{
			return;
		}
		int? num2 = SurvivorsRogueModel.Instance.GainData.GetRoleGainData()?.GetCurrentEvolveId();
		if (num2.HasValue)
		{
			Nullable survivorsRoleEvolve = SurvivorsRogueConfig.Instance.GetSurvivorsRoleEvolve(num2.Value);
			int? num3;
			if (!survivorsRoleEvolve.HasValue)
			{
				num3 = null;
			}
			else
			{
				SurvivorsRoleEvolve valueOrDefault = survivorsRoleEvolve.GetValueOrDefault();
				num3 = valueOrDefault.SkillId;
			}
			int? num4 = num3;
			if (num4.HasValue)
			{
				SkillComp.BeginSkillAsync(num4.Value);
			}
		}
	}

	private void AddTreeListener()
	{
		BehaviorTreeUpdateDelegateProxy behaviorDelegate = SurvivorsRogueModel.Instance.BattleData.BehaviorDelegate;
		AddTreeVarUpdateDelegate(behaviorDelegate, ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)0), OnSurvivorsCurrencyUpdate);
		AddTreeVarUpdateDelegate(behaviorDelegate, ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)5), OnSurvivorsComboUpdate);
	}

	private void AddTreeVarUpdateDelegate(BehaviorTreeUpdateDelegateProxy behaviorDelegate, string key, TTreeVarUpdateDelegate delegate_)
	{
		behaviorDelegate.AddTreeVarUpdateDelegate(key, delegate_);
		VarDefinePb behaviorTreeVar = behaviorDelegate.GetBehaviorTreeVar(key);
		if (behaviorTreeVar != null)
		{
			delegate_(null, behaviorTreeVar);
		}
	}

	private void RemoveTreeListener()
	{
		BehaviorTreeUpdateDelegateProxy behaviorDelegate = SurvivorsRogueModel.Instance.BattleData.BehaviorDelegate;
		behaviorDelegate.RemoveTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)0), OnSurvivorsCurrencyUpdate);
		behaviorDelegate.RemoveTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)5), OnSurvivorsComboUpdate);
	}

	private void OnSurvivorsCurrencyUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int num = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		if (GetModel().GoldNum != num)
		{
			GetModel().GoldNum = num;
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			if (kscWorld != null)
			{
				kscWorld.SetWorldAttr((EKSC_WorldAttrType)2, num);
			}
		}
	}

	private void OnSurvivorsComboUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		int newCombo = (int)MathUtils.Instance.LongToNumber(newVarDefine.Int);
		RefreshCombo(newCombo);
	}

	private void RefreshCombo(int newCombo)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		Nullable curComboConfig = SurvivorsRogueModel.Instance.CurComboConfig;
		if (!curComboConfig.HasValue)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)KscEnv.Instance.KscWorld, "幸存者获取连杀配置失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int num = 0;
		SurvivorsCombo value = curComboConfig.Value;
		int[] comboNumArray = value.GetComboNumArray();
		if (comboNumArray != null)
		{
			for (int i = 0; i <= comboNumArray.Length; i++)
			{
				if (newCombo < comboNumArray[i])
				{
					num = i;
					break;
				}
			}
		}
		SurvivorsRogueSubModel model = GetModel();
		int killComboStage = model.KillComboStage;
		if (killComboStage == num)
		{
			return;
		}
		if (killComboStage > 0)
		{
			value = curComboConfig.Value;
			int num2 = value.GetPlayerBuffIdsArray()[killComboStage - 1];
			if (num2 != 0 && model.KscPlayerEntity != null)
			{
				KuroSimpleCombatController.Instance.ModifyBuffAsync(model.KscPlayerEntity.EntityId_, isAdd: false, num2);
			}
			value = curComboConfig.Value;
			int num3 = value.GetWeaponBuffIdsArray()[killComboStage - 1];
			if (num3 != 0)
			{
				foreach (AKSC_Entity weaponKscEntity in model.WeaponKscEntities)
				{
					KuroSimpleCombatController.Instance.ModifyBuffAsync(weaponKscEntity.EntityId_, isAdd: false, num3);
				}
			}
		}
		if (num > 0)
		{
			value = curComboConfig.Value;
			int num4 = value.GetPlayerBuffIdsArray()[num - 1];
			if (num4 != 0 && model.KscPlayerEntity != null)
			{
				KuroSimpleCombatController.Instance.ModifyBuffAsync(model.KscPlayerEntity.EntityId_, isAdd: true, num4);
			}
			value = curComboConfig.Value;
			int num5 = value.GetWeaponBuffIdsArray()[num - 1];
			if (num5 != 0)
			{
				foreach (AKSC_Entity weaponKscEntity2 in model.WeaponKscEntities)
				{
					KuroSimpleCombatController.Instance.ModifyBuffAsync(weaponKscEntity2.EntityId_, isAdd: true, num5);
				}
			}
		}
		model.KillComboStage = num;
	}

	protected override void OnHandlePlayerHeadHpInfo(KscHeadStateData kscPlayerHeadStateData, FKSC_HeadHpContext headInfo)
	{
		base.OnHandlePlayerHeadHpInfo(kscPlayerHeadStateData, headInfo);
		PlayerHpHandle.OnPlayerHpChange(kscPlayerHeadStateData);
	}

	public override void GmPrintInfo()
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsRogueSubModel model = GetModel();
		List<string> list = new List<string> { "[ksc]幸存者玩法" };
		list.Add($"玩家 EntityId:{model.KscPlayerEntityId}, 服务端Id:{model.KscPlayerCreatureDataId}");
		foreach (AKSC_Entity weaponKscEntity in model.WeaponKscEntities)
		{
			int entityId_ = weaponKscEntity.EntityId_;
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
}
