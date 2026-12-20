using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteractEntityPart;
using Aki.Game.LevelGamePlay.SceneInteractExplore;
using Aki.Game.LevelGamePlay.SceneInteractExplorePlaced;
using Aki.Game.LevelGamePlay.SceneInteractHook;
using Aki.Game.LevelGamePlay.SceneInteractHook.FixedHook;
using Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;

namespace Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;

public class SceneInteractSearchStrategyRegistry : Singleton
{
	private const int EXPLORE_INTERACT_PRIORITY = 50;

	private const int ENTITY_PART_INTERACT_PRIORITY = 75;

	private const int COMBAT_GAMEPLAY_INTERACT_PRIORITY = 100;

	private Dictionary<ESceneInteractSearchStrategyType, SceneInteractSearchStrategy> Strategies = CreateStrategies();

	private static SceneInteractSearchStrategyRegistry? _instance;

	public static SceneInteractSearchStrategyRegistry Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SceneInteractSearchStrategyRegistry();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		if (Strategies.Count <= 0)
		{
			Strategies = CreateStrategies();
		}
	}

	public SceneInteractSearchStrategy GetStrategyByType(ESceneInteractSearchStrategyType strategyType)
	{
		return Strategies[strategyType];
	}

	public SceneInteractSearchStrategy? TryGetStrategyByType(ESceneInteractSearchStrategyType strategyType)
	{
		return Strategies.GetValueOrDefault(strategyType);
	}

	public void Clear()
	{
		foreach (SceneInteractSearchStrategy value in Strategies.Values)
		{
			value.Dispose();
		}
		Strategies.Clear();
	}

	private static Dictionary<ESceneInteractSearchStrategyType, SceneInteractSearchStrategy> CreateStrategies()
	{
		return new Dictionary<ESceneInteractSearchStrategyType, SceneInteractSearchStrategy>
		{
			[ESceneInteractSearchStrategyType.PlacedExploreInteractPoint] = new PlacedExploreInteractPointSearchStrategy(),
			[ESceneInteractSearchStrategyType.ExploreInteractPoint] = new ExploreInteractSearchStrategy(),
			[ESceneInteractSearchStrategyType.CombatGameplayInteractPoint] = new ExploreInteractSearchStrategy(100),
			[ESceneInteractSearchStrategyType.EntityPartInteractPoint] = new EntityPartInteractSearchStrategy(75),
			[ESceneInteractSearchStrategyType.CharacterHook] = new FixedHookSearchStrategy(EHookInteractorForm.Character),
			[ESceneInteractSearchStrategyType.MechaHook] = new FixedHookSearchStrategy(EHookInteractorForm.Mecha),
			[ESceneInteractSearchStrategyType.MechaRangedCollect] = new MechaRangedCollectSearchStrategy()
		};
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SceneInteractSearchStrategyRegistry? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static SceneInteractSearchStrategyRegistry()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
