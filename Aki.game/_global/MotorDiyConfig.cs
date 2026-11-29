using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class MotorDiyConfig : ConfigBase
{
	private static MotorDiyConfig? _Instance;

	public static MotorDiyConfig Instance => _Instance;

	public IReadOnlyList<MotorSkin> GetAllMotorSkinList()
	{
		IReadOnlyList<MotorSkin> configList = ConfigMotorSkinAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorSkin表无效All", default(ReadOnlySpan<(string, object)>));
			return new List<MotorSkin>();
		}
		return configList;
	}

	public Nullable GetMotorSkinConfig(int skinId)
	{
		return ConfigMotorSkinById.GetConfig(skinId, true);
	}

	public IReadOnlyList<MotorScene> GetAllMotorSceneList()
	{
		IReadOnlyList<MotorScene> configList = ConfigMotorSceneAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorScene表无效All", default(ReadOnlySpan<(string, object)>));
			return new List<MotorScene>();
		}
		return configList;
	}

	public Nullable GetMotorSceneConfig(int sceneId)
	{
		return ConfigMotorSceneById.GetConfig(sceneId, true);
	}

	public Nullable GetMotorStickerPartConfig(int id)
	{
		return ConfigMotorStickerPartById.GetConfig(id, true);
	}

	public Nullable GetMotorDecorationPartConfig(int id)
	{
		return ConfigMotorDecorationsPartById.GetConfig(id, true);
	}

	public Nullable GetMotorFramePartConfig()
	{
		return ConfigMotorFramePartById.GetConfig(1, true);
	}

	public Nullable GetMotorQualityConfig(int qualityId)
	{
		return ConfigMotorQualityByQualityId.GetConfig(qualityId, true);
	}

	public Nullable GetMotorStickerConfig(int id)
	{
		return ConfigMotorStickerById.GetConfig(id, true);
	}

	public Nullable GetMotorFrameConfig(int id)
	{
		return ConfigMotorFrameById.GetConfig(id, true);
	}

	public Nullable GetMotorDecorationConfig(int id)
	{
		return ConfigMotorDecorationsById.GetConfig(id, true);
	}

	public Nullable GetMotorComponentGroupConfig(int id)
	{
		return ConfigMotorComponentGroupById.GetConfig(id, true);
	}

	public IReadOnlyList<MotorLoadProject> GetAllMotorPresetList()
	{
		IReadOnlyList<MotorLoadProject> configList = ConfigMotorLoadProjectAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)311, (ELogAuthor)44, "MotorLoadProject表无效All", default(ReadOnlySpan<(string, object)>));
			return new List<MotorLoadProject>();
		}
		return configList;
	}

	public Nullable GetMotorPresetConfig(int id)
	{
		return ConfigMotorLoadProjectById.GetConfig(id, true);
	}

	public Nullable GetMotorGeneralPreviewConfig(int id)
	{
		return ConfigMotorGeneralPreviewById.GetConfig(id, true);
	}

	public static MotorDiyConfig GetOrCreateInstance()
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
		_Instance = new MotorDiyConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorDiyConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
