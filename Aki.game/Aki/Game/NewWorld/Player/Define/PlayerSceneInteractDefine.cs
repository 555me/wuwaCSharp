using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using CSharpScript.Game.Input;

namespace Aki.Game.NewWorld.Player.Define;

public static class PlayerSceneInteractDefine
{
	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<EPlayerInteractType, string> MechaExploreToolOverride = new Dictionary<EPlayerInteractType, string> { [EPlayerInteractType.Mecha] = "机甲探索工具" };

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<ESceneInteractType, ISceneInteractActionConfig> SceneInteractActionConfigs = new Dictionary<ESceneInteractType, ISceneInteractActionConfig>
	{
		[ESceneInteractType.ThrowFollowShooter] = new ISceneInteractActionConfig(EInputAction.幻象1, "幻象1", MechaExploreToolOverride),
		[ESceneInteractType.Custom] = new ISceneInteractActionConfig(EInputAction.幻象1, "幻象1", MechaExploreToolOverride),
		[ESceneInteractType.FoxJumping] = new ISceneInteractActionConfig(EInputAction.跳跃, "跳跃"),
		[ESceneInteractType.MonsterSummon] = new ISceneInteractActionConfig(EInputAction.幻象1, "幻象1", MechaExploreToolOverride),
		[ESceneInteractType.Eavesdrop] = new ISceneInteractActionConfig(EInputAction.幻象1, "幻象1"),
		[ESceneInteractType.FixedHook] = new ISceneInteractActionConfig(EInputAction.幻象1, "幻象1"),
		[ESceneInteractType.MechaPreInteractTransform] = new ISceneInteractActionConfig(EInputAction.幻象1, "幻象1"),
		[ESceneInteractType.MechaFixedHook] = new ISceneInteractActionConfig(EInputAction.幻象1, "幻象1", MechaExploreToolOverride),
		[ESceneInteractType.MechaBurrowHook] = new ISceneInteractActionConfig(EInputAction.幻象1, "幻象1", MechaExploreToolOverride),
		[ESceneInteractType.MechaRangedCollect] = new ISceneInteractActionConfig(EInputAction.幻象1, "幻象1", MechaExploreToolOverride)
	};

	public static bool TryGetSceneInteractInputAction(ESceneInteractType sceneInteractType, out EInputAction inputAction)
	{
		if (SceneInteractActionConfigs.TryGetValue(sceneInteractType, out ISceneInteractActionConfig value))
		{
			inputAction = value.InputAction;
			return true;
		}
		inputAction = EInputAction.None;
		return false;
	}

	public static bool TryGetSceneInteractActionName(ESceneInteractType sceneInteractType, EPlayerInteractType playerInteractType, out string actionName)
	{
		if (!SceneInteractActionConfigs.TryGetValue(sceneInteractType, out ISceneInteractActionConfig value))
		{
			actionName = string.Empty;
			return false;
		}
		if (value.PlayerStateOverrides != null && value.PlayerStateOverrides.TryGetValue(playerInteractType, out string value2))
		{
			actionName = value2;
			return true;
		}
		actionName = value.DefaultActionName;
		return true;
	}
}
