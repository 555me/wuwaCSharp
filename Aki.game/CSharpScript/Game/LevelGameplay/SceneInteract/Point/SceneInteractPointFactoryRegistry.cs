using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.SceneInteract.Point.Context;
using CSharpScript.Game.LevelGamePlay.SceneInteractExplore;
using CSharpScript.Game.LevelGamePlay.SceneInteractExplorePlaced;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract.Point;

public class SceneInteractPointFactoryRegistry : Singleton
{
	private readonly Dictionary<ESceneInteractPointType, SceneInteractPointFactory> Factories = new Dictionary<ESceneInteractPointType, SceneInteractPointFactory>
	{
		[ESceneInteractPointType.ExploreInteractPoint] = new ExploreInteractPointFactory(),
		[ESceneInteractPointType.PlacedExploreInteractPoint] = new PlacedExploreInteractPointFactory()
	};

	private static SceneInteractPointFactoryRegistry? _instance;

	public static SceneInteractPointFactoryRegistry Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SceneInteractPointFactoryRegistry();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public ISceneInteractPoint? Create(SceneInteractPointContext context)
	{
		return Factories[context.GetInteractPointType()].Create(context);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SceneInteractPointFactoryRegistry? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static SceneInteractPointFactoryRegistry()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
