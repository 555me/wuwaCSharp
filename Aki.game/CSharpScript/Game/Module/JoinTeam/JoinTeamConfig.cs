using System;
using Aki.Config;

namespace CSharpScript.Game.Module.JoinTeam;

[Config(0)]
public class JoinTeamConfig : ConfigBase
{
	private static JoinTeamConfig? _Instance;

	public static JoinTeamConfig Instance => _Instance;

	public Nullable GetRoleDescriptionConfig(int roleDescriptionId)
	{
		return ConfigRoleDescriptionById.GetConfig(roleDescriptionId, true);
	}

	public Nullable GetRoleConfig(int roleConfigId)
	{
		return ConfigRoleInfoById.GetConfig(roleConfigId, true);
	}

	public string? GetRoleNameId(int roleDescriptionId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleDescriptionConfig = GetRoleDescriptionConfig(roleDescriptionId);
		if (!roleDescriptionConfig.HasValue)
		{
			return null;
		}
		RoleDescription value = roleDescriptionConfig.Value;
		int roleId = value.RoleId;
		Nullable roleConfig = GetRoleConfig(roleId);
		if (!roleConfig.HasValue)
		{
			return null;
		}
		RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
		return valueOrDefault.Name;
	}

	public string? GetRoleTexturePath(int roleDescriptionId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleDescriptionConfig = GetRoleDescriptionConfig(roleDescriptionId);
		if (!roleDescriptionConfig.HasValue)
		{
			return null;
		}
		RoleDescription value = roleDescriptionConfig.Value;
		return value.Texture;
	}

	public string? GetRoleDescriptionId(int roleDescriptionId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleDescriptionConfig = GetRoleDescriptionConfig(roleDescriptionId);
		if (!roleDescriptionConfig.HasValue)
		{
			return null;
		}
		RoleDescription value = roleDescriptionConfig.Value;
		return value.Description;
	}

	public int? GetRoleElementId(int roleDescriptionId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleDescriptionConfig = GetRoleDescriptionConfig(roleDescriptionId);
		if (!roleDescriptionConfig.HasValue)
		{
			return null;
		}
		RoleDescription value = roleDescriptionConfig.Value;
		int roleId = value.RoleId;
		Nullable roleConfig = GetRoleConfig(roleId);
		if (!roleConfig.HasValue)
		{
			return null;
		}
		RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
		return valueOrDefault.ElementId;
	}

	public int? GetRoleConfigId(int roleDescriptionId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleDescriptionConfig = GetRoleDescriptionConfig(roleDescriptionId);
		if (!roleDescriptionConfig.HasValue)
		{
			return null;
		}
		RoleDescription value = roleDescriptionConfig.Value;
		return value.RoleId;
	}

	public static JoinTeamConfig GetOrCreateInstance()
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
		_Instance = new JoinTeamConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static JoinTeamConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
