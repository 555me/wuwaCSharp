using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Interaction;

[Config(0)]
public class InteractionConfig : ConfigBase
{
	private static InteractionConfig? _Instance;

	public static InteractionConfig Instance => _Instance;

	public Nullable GetInteractionConfig(string guid)
	{
		Nullable config = ConfigInteractDataByGuid.GetConfig(guid, false);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)130, (ELogAuthor)43, "找不到交互配置", new ReadOnlySpan<(string, object)>(("Interact GUID", (object)guid)));
		}
		return config;
	}

	public static InteractionConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new InteractionConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InteractionConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
