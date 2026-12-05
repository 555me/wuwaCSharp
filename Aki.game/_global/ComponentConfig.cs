using System;
using Aki.Config;

[Config(0)]
public class ComponentConfig : ConfigBase
{
	private static ComponentConfig? _Instance;

	public static ComponentConfig Instance => _Instance;

	public string? GetItemConfigParam(string tag)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigItemIconTagById.GetConfig(tag, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)165, (ELogAuthor)10, "[ComponentConfig.GetItemConfigParam]查找配置数据失败，数据为空", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
			return null;
		}
		ItemIconTag value = config.Value;
		return value.ConfigParam;
	}

	public string? GetQualityConfigParam(string tag)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigQualityIconTagById.GetConfig(tag, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)165, (ELogAuthor)10, "[ComponentConfig.GetQualityConfigParam]查找配置数据失败，数据为空", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
			return null;
		}
		QualityIconTag value = config.Value;
		return value.ConfigParam;
	}

	public string? GetRoleConfigParam(string tag)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleIconTagById.GetConfig(tag, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)165, (ELogAuthor)10, "[ComponentConfig.GetRoleConfigParam]查找配置数据失败，数据为空", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
			return null;
		}
		RoleIconTag value = config.Value;
		return value.ConfigParam;
	}

	public string? GetRoleSkinConfigParam(string tag)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleIconTagById.GetConfig(tag, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)165, (ELogAuthor)10, "[ComponentConfig.GetRoleConfigParam]查找配置数据失败，数据为空", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
			return null;
		}
		RoleIconTag value = config.Value;
		return value.ConfigParam;
	}

	public string? GetElementConfigParam(string tag)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigElementIconTagById.GetConfig(tag, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)165, (ELogAuthor)10, "[ComponentConfig.GetElementIconTag]查找配置数据失败，数据为空", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
			return null;
		}
		ElementIconTag value = config.Value;
		return value.ConfigParam;
	}

	public string? GetMonsterConfigParam(string tag)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigMonsterIconTagById.GetConfig(tag, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)165, (ELogAuthor)10, "[ComponentConfig.GetMonsterConfigParam]查找配置数据失败，数据为空", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
			return null;
		}
		MonsterIconTag value = config.Value;
		return value.ConfigParam;
	}

	public string? GetDungeonEntranceConfigParam(string tag)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigEntranceIconTagById.GetConfig(tag, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)165, (ELogAuthor)10, "[ComponentConfig.GetDungeonConfigParam]查找配置数据失败，数据为空", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
			return null;
		}
		EntranceIconTag value = config.Value;
		return value.ConfigParam;
	}

	public static ComponentConfig GetOrCreateInstance()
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
		_Instance = new ComponentConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ComponentConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
