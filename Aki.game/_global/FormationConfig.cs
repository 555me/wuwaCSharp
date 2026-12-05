using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class FormationConfig : ConfigBase
{
	private const int TrialRoleConfigIdMin = 100000;

	private static FormationConfig? _Instance;

	public static FormationConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public int GetMaxFormationId()
	{
		return ConfigCommonParamById.GetIntConfig("FormationNumLimit").Value;
	}

	public Nullable GetFightFormationConfig(int fightFormationId)
	{
		if (fightFormationId == 0)
		{
			return null;
		}
		return ConfigFightFormationById.GetConfig(fightFormationId, true);
	}

	public Nullable GetFormationMotionConfigByRoleIdAndPosition(int roleId, int position, int skinId = 0)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (roleId == 0 || position == 0)
		{
			return null;
		}
		IReadOnlyList<FormationMotion> configList = ConfigFormationMotionByRoleIdAndPosition.GetConfigList(roleId, position, true);
		if (configList == null || configList.Count == 0)
		{
			return null;
		}
		foreach (FormationMotion item in configList)
		{
			FormationMotion current = item;
			if (current.SkinId == skinId)
			{
				return current;
			}
		}
		foreach (FormationMotion item2 in configList)
		{
			FormationMotion current2 = item2;
			if (current2.SkinId == 0)
			{
				return current2;
			}
		}
		return configList[0];
	}

	public string GetSkillBranchIcon(int roleId, int index)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		int num = roleId;
		if (roleId > 100000)
		{
			Nullable config = ConfigTrialRoleInfoById.GetConfig(roleId, true);
			if (config.HasValue)
			{
				TrialRoleInfo value = config.Value;
				num = value.ParentId;
			}
		}
		Nullable config2 = ConfigRoleInfoById.GetConfig(num, true);
		if (config2.HasValue && index >= 0)
		{
			RoleInfo value2 = config2.Value;
			if (index < value2.SkillBranchIdsLength)
			{
				value2 = config2.Value;
				int num2 = value2.SkillBranchIds(index);
				if (num2 == 0)
				{
					return "";
				}
				Nullable config3 = ConfigSkillBranchById.GetConfig(num2, true);
				object obj;
				if (!config3.HasValue)
				{
					obj = null;
				}
				else
				{
					SkillBranch valueOrDefault = config3.GetValueOrDefault();
					obj = valueOrDefault.Icon;
				}
				if (obj == null)
				{
					obj = "";
				}
				return (string)obj;
			}
		}
		return "";
	}

	public static FormationConfig GetOrCreateInstance()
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
		_Instance = new FormationConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FormationConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
