using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.World.Controller;
using UnrealEngine;

namespace CSharpScript.Game.World.Define;

public class GameBudgetAllocatorConfigCreator : Singleton
{
	private const int SCREEN_DECAL_PRIORITY = 2;

	private const int PRE_PLAYER_MOVE_TICK_PRIORITY = 3;

	private const int PLAYER_ALWAYS_TICK_PRIORITY = 4;

	private const int ALWAYS_TICK_PRIORITY = 5;

	private const int FIGHT_EFFECT_PRIPRITY = 7;

	private const int Boss_PRIORITY = 8;

	private const int ROLE_PRIORITY = 9;

	private const int NPC_PRIORITY = 10;

	private const int SIMPLE_NPC_PRIORITY = 11;

	private const int HUD_PRIORITY = 12;

	private const int BATTLE_HEAD_STATE_VIEW_PRIORITY = 12;

	private const int OTHER_PRIORITY = 12;

	private const int CAMERA_PRIORITY = 90;

	private const int IDLE_EXEC_PRIORITY = 100;

	public const int EFFECT_ENABLE_RANGE = 30001;

	public const int EFFECT_USE_BOUNDS_RANGE = 10000;

	public const int EFFECT_IMPORTANCE_ENABLE_RANGE = 200000;

	private const int EFFECT_IMPORTANCE_ENABLE_MAX_RANGE = 1000000;

	private const int HUD_ENABLE_RANGE = 5000;

	private const int BATTLE_HEAD_STATE_VIEW_RANGE = 5000;

	private const int CHARCTER_RENDER_ENABLE_MAX_RANGE = 18000;

	private const int COLLISION_PLANT_RANGE = 1000;

	private const int SCENE_BLUEPRINT_ACTOR_RANGE = 10000;

	private const int FAR_BLUEPRINT_ACTOR_RANGE = 28000;

	private const int HIGH_PRIORITY_PHYSICS_INTERACTION_ACTOR_RANGE = 5000;

	private const int DYNAMIC_PHYSICS_INTERACTION_ACTOR_RANGE = 2500;

	private const int STATIC_PHYSICS_INTERACTION_ACTOR_RANGE = 1500;

	private TsGameBudgetGroupConfigCache TsNormalEntityGroupConfigInternal;

	private TsGameBudgetGroupConfigCache TsBossEntityGroupConfigInternal;

	private TsGameBudgetGroupConfigCache TsCharacterEntityGroupConfigInternal;

	private TsGameBudgetGroupConfigCache TsNormalNpcEntityGroupConfigInternal;

	private TsGameBudgetGroupConfigCache TsSimpleNpcEntityGroupConfigInternal;

	private TsGameBudgetGroupConfigCache TsFightEffectGroupConfigInternal;

	private TsGameBudgetGroupConfigCache TsEffectGroupConfigInternal;

	private TsGameBudgetGroupConfigCache TsEffectInportanceGroupConfigInternal;

	private TsGameBudgetGroupConfigCache TsAlwaysTickConfigInternal;

	private TsGameBudgetGroupConfigCache TsPlayerAlwaysTickConfigInternal;

	private TsGameBudgetGroupConfigCache TsNormalEntityAlwaysTickConfigInternal;

	private TsGameBudgetGroupConfigCache TsNormalEntityAlwaysTickWithoutNotRenderedConfigInternal;

	private TsGameBudgetGroupConfigCache TsIdleExecConfigInternal;

	private TsGameBudgetGroupConfigCache TsAlwaysTick2ConfigInternal;

	private TsGameBudgetGroupConfigCache TsHUDTickConfigInternal;

	private TsGameBudgetGroupConfigCache TsCharacterRenderConfigInternal;

	private TsGameBudgetGroupConfigCache TsNpcRenderConfigInternal;

	private TsGameBudgetGroupConfigCache TsStabilizeLowEntityGroupConfigInternal;

	private TsGameBudgetGroupConfigCache TsBattleHeadStateViewConfigInternal;

	private GameBudgetAllocatorConfig TsCharacterDtailConfigInternal;

	private TsGameBudgetGroupConfigCache TsAlwaysTickHotFixConfigInternal;

	private TsGameBudgetGroupConfigCache TsMoveSceneItemEntityConfigInternal;

	private TsGameBudgetGroupConfigCache TsCollisionPlantConfigInternal;

	private TsGameBudgetGroupConfigCache TsBlueprintSingletonConfigInternal;

	private TsGameBudgetGroupConfigCache TsSceneBlueprintActorConfigInternal;

	private TsGameBudgetGroupConfigCache TsFarBlueprintActorConfigInternal;

	private TsGameBudgetGroupConfigCache TsSuperFarBlueprintActorConfigInternal;

	private TsGameBudgetGroupConfigCache TsDynamicPhysicsInteractionActorConfigInternal;

	private TsGameBudgetGroupConfigCache TsStaticPhysicsInteractionActorConfigInternal;

	private TsGameBudgetGroupConfigCache TsHighPriorityPhysicsInteractionActorConfigInternal;

	private TsGameBudgetGroupConfigCache TsSpecialBlueprintActorConfigInternal;

	private TsGameBudgetGroupConfigCache TsSparseGridPhysicsInteractionActorConfigInternal;

	private TsGameBudgetGroupConfigCache TsScreenDecalActorConfigInternal;

	public readonly Dictionary<uint, TsGameBudgetGroupConfigCache> TsEffectDynamicGroupConfigMap = new Dictionary<uint, TsGameBudgetGroupConfigCache>();

	private static GameBudgetAllocatorConfigCreator? _instance;

	public TsGameBudgetGroupConfigCache TsNormalEntityGroupConfig => TsNormalEntityGroupConfigInternal;

	public TsGameBudgetGroupConfigCache TsBossEntityGroupConfig => TsBossEntityGroupConfigInternal;

	public TsGameBudgetGroupConfigCache TsCharacterEntityGroupConfig => TsCharacterEntityGroupConfigInternal;

	public TsGameBudgetGroupConfigCache TsNormalNpcEntityGroupConfig => TsNormalNpcEntityGroupConfigInternal;

	public TsGameBudgetGroupConfigCache TsSimpleNpcEntityGroupConfig => TsSimpleNpcEntityGroupConfigInternal;

	public TsGameBudgetGroupConfigCache TsFightEffectGroupConfig => TsFightEffectGroupConfigInternal;

	public TsGameBudgetGroupConfigCache TsEffectGroupConfig => TsEffectGroupConfigInternal;

	public TsGameBudgetGroupConfigCache TsEffectInportanceGroupConfig => TsEffectInportanceGroupConfigInternal;

	public TsGameBudgetGroupConfigCache TsAlwaysTickConfig => TsAlwaysTickConfigInternal;

	public TsGameBudgetGroupConfigCache TsPlayerAlwaysTickConfig => TsPlayerAlwaysTickConfigInternal;

	public TsGameBudgetGroupConfigCache TsNormalEntityAlwaysTickConfig => TsNormalEntityAlwaysTickConfigInternal;

	public TsGameBudgetGroupConfigCache TsNormalEntityAlwaysTickWithoutNotRenderedConfig => TsNormalEntityAlwaysTickWithoutNotRenderedConfigInternal;

	public TsGameBudgetGroupConfigCache TsIdleExecConfig => TsIdleExecConfigInternal;

	public TsGameBudgetGroupConfigCache TsAlwaysTick2Config => TsAlwaysTick2ConfigInternal;

	public TsGameBudgetGroupConfigCache TsHUDTickConfig => TsHUDTickConfigInternal;

	public TsGameBudgetGroupConfigCache TsCharacterRenderConfig => TsCharacterRenderConfigInternal;

	public TsGameBudgetGroupConfigCache TsNpcRenderConfig => TsNpcRenderConfigInternal;

	public TsGameBudgetGroupConfigCache TsStabilizeLowEntityGroupConfig => TsStabilizeLowEntityGroupConfigInternal;

	public TsGameBudgetGroupConfigCache TsBattleHeadStateViewConfig => TsBattleHeadStateViewConfigInternal;

	public GameBudgetAllocatorConfig TsCharacterDtailConfig => TsCharacterDtailConfigInternal;

	public TsGameBudgetGroupConfigCache TsAlwaysTickHotFixConfig => TsAlwaysTickHotFixConfigInternal;

	public TsGameBudgetGroupConfigCache TsMoveSceneItemEntityConfig => TsMoveSceneItemEntityConfigInternal;

	public TsGameBudgetGroupConfigCache TsCollisionPlantConfig => TsCollisionPlantConfigInternal;

	public TsGameBudgetGroupConfigCache TsBlueprintSingletonConfig => TsBlueprintSingletonConfigInternal;

	public TsGameBudgetGroupConfigCache TsSceneBlueprintActorConfig => TsSceneBlueprintActorConfigInternal;

	public TsGameBudgetGroupConfigCache TsFarBlueprintActorConfig => TsFarBlueprintActorConfigInternal;

	public TsGameBudgetGroupConfigCache TsSuperFarBlueprintActorConfig => TsSuperFarBlueprintActorConfigInternal;

	public TsGameBudgetGroupConfigCache TsDynamicPhysicsInteractionActorConfig => TsDynamicPhysicsInteractionActorConfigInternal;

	public TsGameBudgetGroupConfigCache TsStaticPhysicsInteractionActorConfig => TsStaticPhysicsInteractionActorConfigInternal;

	public TsGameBudgetGroupConfigCache TsHighPriorityPhysicsInteractionActorConfig => TsHighPriorityPhysicsInteractionActorConfigInternal;

	public TsGameBudgetGroupConfigCache TsSpecialBlueprintActorConfig => TsSpecialBlueprintActorConfigInternal;

	public TsGameBudgetGroupConfigCache TsSparseGridPhysicsInteractionActorConfig => TsSparseGridPhysicsInteractionActorConfigInternal;

	public TsGameBudgetGroupConfigCache TsScreenDecalActorConfig => TsScreenDecalActorConfigInternal;

	public static GameBudgetAllocatorConfigCreator Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameBudgetAllocatorConfigCreator();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void CreateCharacterEntityConfigOnly()
	{
		TsCharacterDtailConfigInternal = CreateCharacterEntityConfig(new GameBudgetAllocatorConfigMobileCreator(), isApply: false);
	}

	public void CreateConfigs()
	{
		IGamebudgetAllocatorConfigPlatformCreator gamebudgetAllocatorConfigPlatformCreator = null;
		gamebudgetAllocatorConfigPlatformCreator = ((!Info.Instance.IsPcPlatform()) ? ((IGamebudgetAllocatorConfigPlatformCreator)new GameBudgetAllocatorConfigMobileCreator()) : ((IGamebudgetAllocatorConfigPlatformCreator)new GameBudgetAllocatorConfigPcCreator()));
		CreateNormalEntityConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateBossEntityConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateCharacterEntityConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateNormalNpcEntityConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateSimpleNpcEntityConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateFightEffectConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateEffectConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateEffectImportanceConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateStabilizeLowEntityConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateAlwaysTickHotfixConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateMoveSceneItemEntityConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreatePlayerAlwaysTickConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateNormalEntityAlwaysTickConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateNormalEntityAlwaysTickWithoutNotRenderedConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateAlwaysTickConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateCameraAlwaysTickConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateIdleExecConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateHUDTickConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateCharacterRenderConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateNpcRenderConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateBattleHeadViewConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateCollisionPlantConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateBlueprintSingletonConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateSceneBlueprintActorConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateFarBlueprintActorConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateSuperFarBlueprintActorConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateDynamicPhysicsInteractionActorConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateStaticPhysicsInteractionActorConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateHighPriorityPhysicsInteractionActorConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateSpecialBlueprintActorConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateSparseGridPhysicsInteractionActorConfig(gamebudgetAllocatorConfigPlatformCreator);
		CreateScreenDecalActorConfig(gamebudgetAllocatorConfigPlatformCreator);
	}

	private void CreateScreenDecalActorConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateScreenDecalActorConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("BlueprintTick.ScreenDecalActor").Value;
		val.SignificanceGroup = (ESignificanceGroup)3;
		val.TickPriority = 2u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)0;
		TsScreenDecalActorConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	public void UpdateGroupConfigTickStrategy(TsGameBudgetGroupConfigCache tsGroupConfig, int tickStrategy, uint distance)
	{
		tsGroupConfig.ueGroupConfig.DisableActorTickStrategy = (EDisableActorTickStrategy)(byte)tickStrategy;
		tsGroupConfig.ueGroupConfig.DisableActorTickDistance = distance;
	}

	public void RestoreGroupConfigTickStrategy(TsGameBudgetGroupConfigCache tsGroupConfig)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		tsGroupConfig.ueGroupConfig.DisableActorTickStrategy = tsGroupConfig.DefaultDisableActorTickStrategy;
		tsGroupConfig.ueGroupConfig.DisableActorTickDistance = tsGroupConfig.DefaultDisableActorTickDistance;
	}

	private void ApplyGroupConfig(FGameBudgetAllocatorGroupConfig groupConfig, GameBudgetAllocatorConfig detailConfigs)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		foreach (string key in detailConfigs.Keys)
		{
			TsGameBudgetAllocatorTickIntervalDetailConfig val = detailConfigs[key];
			if (key == "Default")
			{
				if (val == null)
				{
					Log.Instance.Error((ELogModule)23, (ELogAuthor)25, "Missing default config!", new ReadOnlySpan<(string, object)>(("GroupName", (object)((object)groupConfig.GroupName/*cast due to constrained. prefix*/).ToString())));
				}
				UKuroGameBudgetAllocatorCSharpInterface.SetDefaultTickIntervalDetailConfig(ref groupConfig, val.MaxInterval, val.TickReductionStartSize, val.TickReductionIntervalSize);
				if (val.TickReductionStartScreenRatio > 0f)
				{
					UKuroGameBudgetAllocatorCSharpInterface.SetDefaultTickIntervalDetailScreenRadiusConfig(ref groupConfig, val.TickReductionStartScreenRatio, val.TickReductionIntervalScreenRatio);
				}
			}
			else if (val != null)
			{
				UKuroGameBudgetAllocatorCSharpInterface.SetTickIntervalDetailConfig(ref groupConfig, val.GlobalMode, val.ActorMode, val.MaxInterval, val.TickReductionStartSize, val.TickReductionIntervalSize);
				if (val.TickReductionStartScreenRatio > 0f)
				{
					UKuroGameBudgetAllocatorCSharpInterface.SetTickIntervalDetailScreenRadiusConfig(ref groupConfig, val.GlobalMode, val.ActorMode, val.TickReductionStartScreenRatio, val.TickReductionIntervalScreenRatio);
				}
			}
		}
		FName groupName = groupConfig.GroupName;
		UKuroGameBudgetAllocatorCSharpInterface.SetGroupConfig(ref groupName, ref groupConfig);
	}

	private void CreateIdleExecConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		TsGameBudgetAllocatorTickIntervalDetailConfig val = creator.CreateIdleExecConfig();
		FGameBudgetAllocatorGroupConfig val2 = new FGameBudgetAllocatorGroupConfig();
		val2.GroupName = FNameUtil.GetDynamicFName("IdleExecGroup") ?? FName.NAME_None;
		val2.SignificanceGroup = (ESignificanceGroup)0;
		val2.TickPriority = 100u;
		TsIdleExecConfigInternal = new TsGameBudgetGroupConfigCache(val2);
		UKuroGameBudgetAllocatorCSharpInterface.SetDefaultTickIntervalDetailConfig(ref val2, val.MaxInterval, val.TickReductionStartSize, val.TickReductionIntervalSize);
		FName groupName = val2.GroupName;
		UKuroGameBudgetAllocatorCSharpInterface.SetGroupConfig(ref groupName, ref val2);
	}

	private GameBudgetAllocatorConfig CreateBossEntityConfig(IGamebudgetAllocatorConfigPlatformCreator creator, bool isApply = true)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig val = creator.CreateBossEntityConfig();
		if (isApply)
		{
			FGameBudgetAllocatorGroupConfig val2 = new FGameBudgetAllocatorGroupConfig();
			val2.GroupName = FNameUtil.GetDynamicFName("BossEntity").Value;
			val2.SignificanceGroup = (ESignificanceGroup)3;
			val2.TickPriority = 8u;
			TsBossEntityGroupConfigInternal = new TsGameBudgetGroupConfigCache(val2);
			ApplyGroupConfig(val2, val);
		}
		return val;
	}

	private GameBudgetAllocatorConfig CreateCharacterEntityConfig(IGamebudgetAllocatorConfigPlatformCreator creator, bool isApply = true)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig val = creator.CreateCharacterEntityConfig();
		if (isApply)
		{
			FGameBudgetAllocatorGroupConfig val2 = new FGameBudgetAllocatorGroupConfig();
			val2.GroupName = FNameUtil.GetDynamicFName("CharacterEntity").Value;
			val2.SignificanceGroup = (ESignificanceGroup)2;
			val2.TickPriority = 9u;
			TsCharacterEntityGroupConfigInternal = new TsGameBudgetGroupConfigCache(val2);
			ApplyGroupConfig(val2, val);
		}
		return val;
	}

	private GameBudgetAllocatorConfig CreateNormalNpcEntityConfig(IGamebudgetAllocatorConfigPlatformCreator creator, bool isApply = true)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig val = creator.CreateNormalNpcEntityConfig();
		if (isApply)
		{
			FGameBudgetAllocatorGroupConfig val2 = new FGameBudgetAllocatorGroupConfig();
			val2.GroupName = FNameUtil.GetDynamicFName("NormalNpcEntity").Value;
			val2.SignificanceGroup = (ESignificanceGroup)2;
			val2.TickPriority = 10u;
			TsNormalNpcEntityGroupConfigInternal = new TsGameBudgetGroupConfigCache(val2);
			ApplyGroupConfig(val2, val);
		}
		return val;
	}

	private GameBudgetAllocatorConfig CreateSimpleNpcEntityConfig(IGamebudgetAllocatorConfigPlatformCreator creator, bool isApply = true)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig val = creator.CreateSimpleNpcEntityConfig();
		if (isApply)
		{
			FGameBudgetAllocatorGroupConfig val2 = new FGameBudgetAllocatorGroupConfig();
			val2.GroupName = FNameUtil.GetDynamicFName("SimpleNpcEntity").Value;
			val2.SignificanceGroup = (ESignificanceGroup)1;
			val2.TickPriority = 11u;
			val2.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
			val2.DisableActorTickDistance = 3000u;
			TsSimpleNpcEntityGroupConfigInternal = new TsGameBudgetGroupConfigCache(val2);
			ApplyGroupConfig(val2, val);
		}
		return val;
	}

	private void CreateNormalEntityConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateNormalEntityConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("NormalEntity").Value;
		val.SignificanceGroup = (ESignificanceGroup)1;
		val.TickPriority = 12u;
		TsNormalEntityGroupConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateFightEffectConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		TsGameBudgetAllocatorTickIntervalDetailConfig val = creator.CreateFightEffectConfig();
		FGameBudgetAllocatorGroupConfig val2 = new FGameBudgetAllocatorGroupConfig();
		val2.GroupName = FNameUtil.GetDynamicFName("FightEffectGroup").Value;
		val2.SignificanceGroup = (ESignificanceGroup)4;
		val2.TickPriority = 7u;
		val2.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val2.DisableActorTickDistance = 30001u;
		TsFightEffectGroupConfigInternal = new TsGameBudgetGroupConfigCache(val2);
		UKuroGameBudgetAllocatorCSharpInterface.SetDefaultTickIntervalDetailConfig(ref val2, val.MaxInterval, val.TickReductionStartSize, val.TickReductionIntervalSize);
		FName groupName = val2.GroupName;
		UKuroGameBudgetAllocatorCSharpInterface.SetGroupConfig(ref groupName, ref val2);
	}

	private void CreateEffectConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateEffectConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("EffectGroup").Value;
		val.SignificanceGroup = (ESignificanceGroup)2;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val.DisableActorTickDistance = 30001u;
		TsEffectGroupConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateEffectImportanceConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateEffectImportanceConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("EffectImportanceGroup").Value;
		val.SignificanceGroup = (ESignificanceGroup)3;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val.DisableActorTickDistance = 1000000u;
		TsEffectInportanceGroupConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateStabilizeLowEntityConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateStabilizeLowEntityConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("CustomStabilizeLow").Value;
		val.SignificanceGroup = (ESignificanceGroup)1;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)0;
		TsStabilizeLowEntityGroupConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateAlwaysTickHotfixConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateAlwaysTickHotfixConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("AlwaysTickHotFix").Value;
		val.SignificanceGroup = (ESignificanceGroup)3;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)0;
		TsAlwaysTickHotFixConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateMoveSceneItemEntityConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateMoveSceneItemEntityConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("MoveSceneItemEntity").Value;
		val.SignificanceGroup = (ESignificanceGroup)1;
		val.TickPriority = 3u;
		TsMoveSceneItemEntityConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreatePlayerAlwaysTickConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		TsGameBudgetAllocatorTickIntervalDetailConfig val = creator.CreatePlayerAlwaysTickConfig();
		FGameBudgetAllocatorGroupConfig val2 = new FGameBudgetAllocatorGroupConfig();
		val2.GroupName = FNameUtil.GetDynamicFName("PlayerAlwaysTickGroup").Value;
		val2.SignificanceGroup = (ESignificanceGroup)4;
		val2.TickPriority = 4u;
		TsPlayerAlwaysTickConfigInternal = new TsGameBudgetGroupConfigCache(val2);
		UKuroGameBudgetAllocatorCSharpInterface.SetDefaultTickIntervalDetailConfig(ref val2, val.MaxInterval, val.TickReductionStartSize, val.TickReductionIntervalSize);
		FName groupName = val2.GroupName;
		UKuroGameBudgetAllocatorCSharpInterface.SetGroupConfig(ref groupName, ref val2);
	}

	private void CreateNormalEntityAlwaysTickConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateNormalEntityAlwaysTickConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("NormalEntityAlwaysTickGroup").Value;
		val.SignificanceGroup = (ESignificanceGroup)3;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)0;
		TsNormalEntityAlwaysTickConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateNormalEntityAlwaysTickWithoutNotRenderedConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateNormalEntityAlwaysTickWithoutNotRenderedConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("NormalEntityAlwaysTickWhitoutNotRenderedGroup").Value;
		val.SignificanceGroup = (ESignificanceGroup)3;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)0;
		TsNormalEntityAlwaysTickWithoutNotRenderedConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateAlwaysTickConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		TsGameBudgetAllocatorTickIntervalDetailConfig val = creator.CreateAlwaysTickConfig();
		FGameBudgetAllocatorGroupConfig val2 = new FGameBudgetAllocatorGroupConfig();
		val2.GroupName = FNameUtil.GetDynamicFName("AlwaysTickGroup").Value;
		val2.SignificanceGroup = (ESignificanceGroup)4;
		val2.TickPriority = 5u;
		TsAlwaysTickConfigInternal = new TsGameBudgetGroupConfigCache(val2);
		UKuroGameBudgetAllocatorCSharpInterface.SetDefaultTickIntervalDetailConfig(ref val2, val.MaxInterval, val.TickReductionStartSize, val.TickReductionIntervalSize);
		FName groupName = val2.GroupName;
		UKuroGameBudgetAllocatorCSharpInterface.SetGroupConfig(ref groupName, ref val2);
	}

	private void CreateCameraAlwaysTickConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		TsGameBudgetAllocatorTickIntervalDetailConfig val = creator.CreateCameraAlwaysTickConfig();
		FGameBudgetAllocatorGroupConfig val2 = new FGameBudgetAllocatorGroupConfig();
		val2.GroupName = FNameUtil.GetDynamicFName("CameraAlwaysTickGroup").Value;
		val2.SignificanceGroup = (ESignificanceGroup)4;
		val2.TickPriority = 90u;
		TsAlwaysTick2ConfigInternal = new TsGameBudgetGroupConfigCache(val2);
		UKuroGameBudgetAllocatorCSharpInterface.SetDefaultTickIntervalDetailConfig(ref val2, val.MaxInterval, val.TickReductionStartSize, val.TickReductionIntervalSize);
		FName groupName = val2.GroupName;
		UKuroGameBudgetAllocatorCSharpInterface.SetGroupConfig(ref groupName, ref val2);
	}

	private void CreateHUDTickConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		TsGameBudgetAllocatorTickIntervalDetailConfig val = creator.CreateHUDTickConfig();
		FGameBudgetAllocatorGroupConfig val2 = new FGameBudgetAllocatorGroupConfig();
		val2.GroupName = FNameUtil.GetDynamicFName("HUDGroup").Value;
		val2.SignificanceGroup = (ESignificanceGroup)2;
		val2.TickPriority = 12u;
		val2.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val2.DisableActorTickDistance = 5000u;
		TsHUDTickConfigInternal = new TsGameBudgetGroupConfigCache(val2);
		UKuroGameBudgetAllocatorCSharpInterface.SetDefaultTickIntervalDetailConfig(ref val2, val.MaxInterval, val.TickReductionStartSize, val.TickReductionIntervalSize);
		FName groupName = val2.GroupName;
		UKuroGameBudgetAllocatorCSharpInterface.SetGroupConfig(ref groupName, ref val2);
	}

	private void CreateBattleHeadViewConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		TsGameBudgetAllocatorTickIntervalDetailConfig val = creator.CreateBattleHeadViewConfig();
		FGameBudgetAllocatorGroupConfig val2 = new FGameBudgetAllocatorGroupConfig();
		val2.GroupName = FNameUtil.GetDynamicFName("BattleHeadViewGroup").Value;
		val2.SignificanceGroup = (ESignificanceGroup)2;
		val2.TickPriority = 12u;
		val2.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val2.DisableActorTickDistance = 5000u;
		TsBattleHeadStateViewConfigInternal = new TsGameBudgetGroupConfigCache(val2);
		UKuroGameBudgetAllocatorCSharpInterface.SetDefaultTickIntervalDetailConfig(ref val2, val.MaxInterval, val.TickReductionStartSize, val.TickReductionIntervalSize);
		FName groupName = val2.GroupName;
		UKuroGameBudgetAllocatorCSharpInterface.SetGroupConfig(ref groupName, ref val2);
	}

	public void CreateCharacterRenderConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateCharacterRenderConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("CharacterRenderGroup").Value;
		val.SignificanceGroup = (ESignificanceGroup)3;
		val.TickPriority = 8u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val.DisableActorTickDistance = 18000u;
		TsCharacterRenderConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	public void CreateNpcRenderConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateNpcRenderConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("NpcRenderGroup").Value;
		val.SignificanceGroup = (ESignificanceGroup)1;
		val.TickPriority = 11u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val.DisableActorTickDistance = 18000u;
		TsNpcRenderConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateCollisionPlantConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateCollisionPlantConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("CollisionPlant").Value;
		val.SignificanceGroup = (ESignificanceGroup)1;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val.DisableActorTickDistance = 1000u;
		TsCollisionPlantConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateBlueprintSingletonConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		TsGameBudgetAllocatorTickIntervalDetailConfig val = creator.CreateBlueprintSingletonConfig();
		FGameBudgetAllocatorGroupConfig val2 = new FGameBudgetAllocatorGroupConfig();
		val2.GroupName = FNameUtil.GetDynamicFName("BlueprintTick.BlueprintSingleton").Value;
		val2.SignificanceGroup = (ESignificanceGroup)2;
		val2.TickPriority = 12u;
		val2.DisableActorTickStrategy = (EDisableActorTickStrategy)0;
		TsBlueprintSingletonConfigInternal = new TsGameBudgetGroupConfigCache(val2);
		UKuroGameBudgetAllocatorCSharpInterface.SetDefaultTickIntervalDetailConfig(ref val2, val.MaxInterval, val.TickReductionStartSize, val.TickReductionIntervalSize);
		FName groupName = val2.GroupName;
		UKuroGameBudgetAllocatorCSharpInterface.SetGroupConfig(ref groupName, ref val2);
	}

	private void CreateSceneBlueprintActorConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateSceneBlueprintActorConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("BlueprintTick.SceneBlueprintActor").Value;
		val.SignificanceGroup = (ESignificanceGroup)2;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val.DisableActorTickDistance = 10000u;
		TsSceneBlueprintActorConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateFarBlueprintActorConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateFarBlueprintActorConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("BlueprintTick.FarBlueprintActor").Value;
		val.SignificanceGroup = (ESignificanceGroup)2;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val.DisableActorTickDistance = 28000u;
		TsFarBlueprintActorConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateSuperFarBlueprintActorConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateSuperFarBlueprintActorConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("BlueprintTick.SuperFarBlueprintActor").Value;
		val.SignificanceGroup = (ESignificanceGroup)2;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)0;
		TsSuperFarBlueprintActorConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateDynamicPhysicsInteractionActorConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateDynamicPhysicsInteractionActorConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("BlueprintTick.DynamicPhysicsInteractionActor").Value;
		val.SignificanceGroup = (ESignificanceGroup)2;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val.DisableActorTickDistance = 2500u;
		TsDynamicPhysicsInteractionActorConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateStaticPhysicsInteractionActorConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateStaticPhysicsInteractionActorConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("BlueprintTick.StaticPhysicsInteractionActor").Value;
		val.SignificanceGroup = (ESignificanceGroup)1;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val.DisableActorTickDistance = 1500u;
		TsStaticPhysicsInteractionActorConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateHighPriorityPhysicsInteractionActorConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateHighPriorityPhysicsInteractionActorConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("BlueprintTick.HighPriorityPhysicsInteractionActor").Value;
		val.SignificanceGroup = (ESignificanceGroup)2;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val.DisableActorTickDistance = 5000u;
		TsHighPriorityPhysicsInteractionActorConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateSpecialBlueprintActorConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateSpecialBlueprintActorConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("BlueprintTick.SpecialBlueprintActor").Value;
		val.SignificanceGroup = (ESignificanceGroup)2;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)0;
		TsSpecialBlueprintActorConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	private void CreateSparseGridPhysicsInteractionActorConfig(IGamebudgetAllocatorConfigPlatformCreator creator)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		GameBudgetAllocatorConfig detailConfigs = creator.CreateDynamicPhysicsInteractionActorConfig();
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("BlueprintTick.SparseGridPhysicsInteractionActor").Value;
		val.SignificanceGroup = (ESignificanceGroup)2;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)0;
		TsSparseGridPhysicsInteractionActorConfigInternal = new TsGameBudgetGroupConfigCache(val);
		ApplyGroupConfig(val, detailConfigs);
	}

	public TsGameBudgetGroupConfigCache GetEffectDynamicGroup(uint inMaxDistance)
	{
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected Obj, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected Obj, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected Obj, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected Obj, but got Unknown
		//IL_0212: Expected Obj, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected Obj, but got Unknown
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected Obj, but got Unknown
		uint num = inMaxDistance;
		if (num >= 200000)
		{
			return TsEffectInportanceGroupConfig;
		}
		if (UKuroStaticLibrary.IsLowMemoryDevice() && LowMemoryScalabilityController.Instance.IsSpecialLowMemoryMap() && num > 3000)
		{
			num = (uint)((double)num - (double)(num - 3000) * 0.8);
		}
		if (TsEffectDynamicGroupConfigMap.TryGetValue(num, out TsGameBudgetGroupConfigCache value))
		{
			return value;
		}
		double num2 = 0.1 * (double)num;
		double num3 = 0.2 * (double)num;
		double num4 = 0.05 * (double)num;
		double num5 = 0.1 * (double)num;
		double num6 = 0.02 * (double)num;
		double num7 = 0.1 * (double)num;
		double num8 = ((double)num - num2) / 179.0;
		double num9 = ((double)num - num3) / 59.0;
		double num10 = ((double)num - num4) / 299.0;
		double num11 = ((double)num - num5) / 299.0;
		double num12 = ((double)num - num6) / 599.0;
		double num13 = ((double)num - num7) / 299.0;
		GameBudgetAllocatorConfig detailConfigs = new GameBudgetAllocatorConfig
		{
			Default = new TsGameBudgetAllocatorTickIntervalDetailConfig((EGameBudgetAllocatorGlobalMode)0, (EGameBudgetAllocatorActorMode)0, 180u, (uint)num2, (uint)num8, 0f, 0f),
			Normal_Render = new TsGameBudgetAllocatorTickIntervalDetailConfig((EGameBudgetAllocatorGlobalMode)0, (EGameBudgetAllocatorActorMode)0, 60u, (uint)num3, (uint)num9, 0f, 0f),
			Normal_NotRendered = new TsGameBudgetAllocatorTickIntervalDetailConfig((EGameBudgetAllocatorGlobalMode)0, (EGameBudgetAllocatorActorMode)1, 300u, (uint)num4, (uint)num10, 0f, 0f),
			Normal_Fighting = null,
			Fighting_Rendered = new TsGameBudgetAllocatorTickIntervalDetailConfig((EGameBudgetAllocatorGlobalMode)1, (EGameBudgetAllocatorActorMode)0, 300u, (uint)num5, (uint)num11, 0f, 0f),
			Fighting_NotRendered = new TsGameBudgetAllocatorTickIntervalDetailConfig((EGameBudgetAllocatorGlobalMode)1, (EGameBudgetAllocatorActorMode)1, 600u, (uint)num6, (uint)num12, 0f, 0f),
			Fighting_Fighting = null,
			Cutscene_Rendered = new TsGameBudgetAllocatorTickIntervalDetailConfig((EGameBudgetAllocatorGlobalMode)2, (EGameBudgetAllocatorActorMode)0, 5u, (uint)num3, (uint)num9, 0f, 0f),
			Cutscene_NotRendered = new TsGameBudgetAllocatorTickIntervalDetailConfig((EGameBudgetAllocatorGlobalMode)2, (EGameBudgetAllocatorActorMode)1, 300u, (uint)num7, (uint)num13, 0f, 0f)
		};
		FGameBudgetAllocatorGroupConfig val = new FGameBudgetAllocatorGroupConfig();
		val.GroupName = FNameUtil.GetDynamicFName("EffectGroup_" + num).Value;
		val.SignificanceGroup = (ESignificanceGroup)2;
		val.TickPriority = 12u;
		val.DisableActorTickStrategy = (EDisableActorTickStrategy)1;
		val.DisableActorTickDistance = num;
		TsGameBudgetGroupConfigCache val2 = new TsGameBudgetGroupConfigCache(val);
		TsEffectDynamicGroupConfigMap[num] = val2;
		ApplyGroupConfig(val, detailConfigs);
		return val2;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		GameBudgetAllocatorConfigCreator? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static GameBudgetAllocatorConfigCreator()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
