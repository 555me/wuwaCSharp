using System;
using System.Collections.Generic;

namespace Aki.Game.LevelGamePlay.SceneInteract.View;

public sealed class SceneInteractPointViewProviderRegistry : IStaticVariableResetter
{
	private static Dictionary<ESceneInteractType, ISceneInteractPointViewProvider>? Providers;

	static SceneInteractPointViewProviderRegistry()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private SceneInteractPointViewProviderRegistry()
	{
	}

	public static void Register(ESceneInteractType type, ISceneInteractPointViewProvider provider)
	{
		if (Providers != null)
		{
			if (Providers.TryGetValue(type, out ISceneInteractPointViewProvider value) && value != provider)
			{
				Log.Instance.Error((ELogModule)17, (ELogAuthor)27, "场景交互点ViewProvider重复注册", new ReadOnlySpan<(string, object)>(("InteractType", (object)type)));
			}
			else
			{
				Providers[type] = provider;
			}
		}
	}

	public static void Unregister(ESceneInteractType type, ISceneInteractPointViewProvider provider)
	{
		Dictionary<ESceneInteractType, ISceneInteractPointViewProvider>? providers = Providers;
		if (providers != null && providers.TryGetValue(type, out ISceneInteractPointViewProvider value) && value == provider)
		{
			Providers.Remove(type);
		}
	}

	public static ISceneInteractPointViewProvider? Get(ESceneInteractType type)
	{
		return Providers?.GetValueOrDefault(type);
	}

	public static void CreateStaticDefaultValue()
	{
		Providers = new Dictionary<ESceneInteractType, ISceneInteractPointViewProvider>();
	}

	public static void ResetStaticDefaultValue()
	{
		Providers = null;
	}
}
