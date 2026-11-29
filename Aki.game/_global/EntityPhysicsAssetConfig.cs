using System;
using Aki.Config;

public class EntityPhysicsAssetConfig : ConfigBase
{
	private const string DEFAULT_DB_ID = "0";

	private static EntityPhysicsAssetConfig? _Instance;

	public static EntityPhysicsAssetConfig Instance => _Instance;

	public Nullable GetPhysicsAssetConfigByRoleBody(string height)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhysicsAssetConfigByIdWithDefaultId.GetConfig("0", height, height, height, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)58, "该角色未在角色物理资产配置表中默认值配置 /Config/j.角色物理资产", new ReadOnlySpan<(string, object)>(("默认值Id", (object)"0")));
			return null;
		}
		PhysicsAssetConfig value = config.Value;
		if (value.Id != height)
		{
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)58, "该角色未在角色物理资产配置表中配置 /Config/j.角色物理资产", new ReadOnlySpan<(string, object)>(("默认值Id", (object)"0")));
		}
		return config;
	}

	public static EntityPhysicsAssetConfig GetOrCreateInstance()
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
		_Instance = new EntityPhysicsAssetConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static EntityPhysicsAssetConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
