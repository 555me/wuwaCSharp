using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.SceneInteractExplore;
using CSharpScript.Game.LevelGamePlay.SceneInteractExplorePlaced;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public class SceneInteractSearchStrategyRegistry : Singleton
{
	private readonly Dictionary<ESceneInteractSearchStrategyType, SceneInteractSearchStrategy> Strategies = new Dictionary<ESceneInteractSearchStrategyType, SceneInteractSearchStrategy>
	{
		[ESceneInteractSearchStrategyType.PlacedExploreInteractPoint] = new PlacedExploreInteractPointSearchStrategy(),
		[ESceneInteractSearchStrategyType.ExploreInteractPoint] = new ExploreInteractSearchStrategy()
	};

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

	public SceneInteractSearchStrategy GetStrategyByType(ESceneInteractSearchStrategyType strategyType)
	{
		return Strategies[strategyType];
	}

	public void Clear()
	{
		foreach (SceneInteractSearchStrategy value in Strategies.Values)
		{
			value.Dispose();
		}
		Strategies.Clear();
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
