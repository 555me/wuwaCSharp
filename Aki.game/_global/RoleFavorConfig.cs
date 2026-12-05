using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class RoleFavorConfig : ConfigBase
{
	private static RoleFavorConfig? _Instance;

	public static RoleFavorConfig Instance => _Instance;

	public Nullable GetFavorLevelConfig(int level)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigFavorLevelByLevel.GetConfig(level, true);
		if (!config.HasValue)
		{
			return null;
		}
		return config.Value;
	}

	public Nullable GetFavorRoleInfoConfig(int roleId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigFavorRoleInfoByRoleId.GetConfig(roleId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)44, "角色档案配置表获取配置失败,RoleId = ", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetFavorWordConfigById(int id)
	{
		return ConfigFavorWordById.GetConfig(id, true);
	}

	public IReadOnlyList<FavorGoods>? GetFavorGoodsConfig(int roleId)
	{
		IReadOnlyList<FavorGoods> configList = ConfigFavorGoodsByRoleId.GetConfigList(roleId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)44, "好感度物品配置表获取配置失败,RoleId = ", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return null;
		}
		return configList;
	}

	public IReadOnlyList<FavorStory>? GetFavorStoryConfig(int roleId)
	{
		IReadOnlyList<FavorStory> configList = ConfigFavorStoryByRoleId.GetConfigList(roleId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)44, "好感度故事配置表获取配置失败,RoleId =  Order By Sort", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return null;
		}
		return configList;
	}

	public IReadOnlyList<FavorWord>? GetFavorWordConfig(int roleId, int type)
	{
		IReadOnlyList<FavorWord> configList = ConfigFavorWordByRoleIdAndType.GetConfigList(roleId, type, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)44, $"好感度语音配置表获取配置失败,RoleId = {roleId} Type = {type}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return configList;
	}

	public Nullable GetFavorTabCameraConfig(EFavorTabType favorTabType)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigFavorTabCameraById.GetConfig((int)favorTabType, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)44, "好感度切页镜头配置获取失败,Id = ", new ReadOnlySpan<(string, object)>(("favorTabType", (object)favorTabType)));
			return null;
		}
		return config.Value;
	}

	public static RoleFavorConfig GetOrCreateInstance()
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
		_Instance = new RoleFavorConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleFavorConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
