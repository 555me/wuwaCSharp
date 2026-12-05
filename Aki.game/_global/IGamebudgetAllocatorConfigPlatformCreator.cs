public interface IGamebudgetAllocatorConfigPlatformCreator
{
	GameBudgetAllocatorConfig CreateNormalEntityConfig();

	GameBudgetAllocatorConfig CreateBossEntityConfig();

	GameBudgetAllocatorConfig CreateCharacterEntityConfig();

	GameBudgetAllocatorConfig CreateNormalNpcEntityConfig();

	GameBudgetAllocatorConfig CreateSimpleNpcEntityConfig();

	TsGameBudgetAllocatorTickIntervalDetailConfig CreateFightEffectConfig();

	GameBudgetAllocatorConfig CreateEffectConfig();

	GameBudgetAllocatorConfig CreateEffectImportanceConfig();

	GameBudgetAllocatorConfig CreateStabilizeLowEntityConfig();

	GameBudgetAllocatorConfig CreateAlwaysTickHotfixConfig();

	GameBudgetAllocatorConfig CreateMoveSceneItemEntityConfig();

	TsGameBudgetAllocatorTickIntervalDetailConfig CreatePlayerAlwaysTickConfig();

	GameBudgetAllocatorConfig CreateNormalEntityAlwaysTickConfig();

	GameBudgetAllocatorConfig CreateNormalEntityAlwaysTickWithoutNotRenderedConfig();

	TsGameBudgetAllocatorTickIntervalDetailConfig CreateAlwaysTickConfig();

	TsGameBudgetAllocatorTickIntervalDetailConfig CreateCameraAlwaysTickConfig();

	TsGameBudgetAllocatorTickIntervalDetailConfig CreateIdleExecConfig();

	TsGameBudgetAllocatorTickIntervalDetailConfig CreateHUDTickConfig();

	GameBudgetAllocatorConfig CreateCharacterRenderConfig();

	GameBudgetAllocatorConfig CreateNpcRenderConfig();

	TsGameBudgetAllocatorTickIntervalDetailConfig CreateBattleHeadViewConfig();

	GameBudgetAllocatorConfig CreateCollisionPlantConfig();

	TsGameBudgetAllocatorTickIntervalDetailConfig CreateBlueprintSingletonConfig();

	GameBudgetAllocatorConfig CreateSceneBlueprintActorConfig();

	GameBudgetAllocatorConfig CreateFarBlueprintActorConfig();

	GameBudgetAllocatorConfig CreateSuperFarBlueprintActorConfig();

	GameBudgetAllocatorConfig CreateDynamicPhysicsInteractionActorConfig();

	GameBudgetAllocatorConfig CreateStaticPhysicsInteractionActorConfig();

	GameBudgetAllocatorConfig CreateHighPriorityPhysicsInteractionActorConfig();

	GameBudgetAllocatorConfig CreateSpecialBlueprintActorConfig();

	GameBudgetAllocatorConfig CreateScreenDecalActorConfig();
}
