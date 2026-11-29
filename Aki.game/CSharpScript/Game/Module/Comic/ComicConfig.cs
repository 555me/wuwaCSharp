using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Comic;

[Config(0)]
public class ComicConfig : ConfigBase
{
	private static ComicConfig? _Instance;

	public static ComicConfig Instance => _Instance;

	public Nullable GetComicDisplayConfig(int id)
	{
		return ConfigComicDisplayConfigById.GetConfig(id, true);
	}

	public Nullable GetComicPrefabConfig(int id)
	{
		return ConfigComicPrefabConfigById.GetConfig(id, true);
	}

	public static ComicConfig GetOrCreateInstance()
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
		_Instance = new ComicConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ComicConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
