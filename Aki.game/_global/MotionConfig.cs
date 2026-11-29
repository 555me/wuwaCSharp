using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class MotionConfig : ConfigBase
{
	private static MotionConfig? _Instance;

	public static MotionConfig Instance => _Instance;

	public Nullable GetMotionConfig(int id)
	{
		return ConfigMotionById.GetConfig(id, true);
	}

	public IReadOnlyList<Motion>? GetMotionConfigsByRoleId(int roleId)
	{
		return ConfigMotionByRoleId.GetConfigList(roleId, true);
	}

	public IReadOnlyList<Motion>? GetRoleMotionByRoleSkinId(int roleSkinId)
	{
		return ConfigMotionBySkinId.GetConfigList(roleSkinId, true);
	}

	public IReadOnlyList<Motion>? GetRoleMotionByType(int roleId, int type)
	{
		return ConfigMotionByRoleIdAndType.GetConfigList(roleId, type, true);
	}

	public Nullable GetPerformanceMotionConfigByPosition(int skinId, int position)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<Motion> configList = ConfigMotionBySkinIdAndType.GetConfigList(skinId, 2, true);
		if (configList == null)
		{
			return null;
		}
		foreach (Motion item in configList)
		{
			Motion current = item;
			if (current.Sort == position)
			{
				return current;
			}
		}
		return null;
	}

	public string? GetMotionTitle(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable motionConfig = GetMotionConfig(id);
		if (!motionConfig.HasValue)
		{
			return null;
		}
		Motion value = motionConfig.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null);
	}

	public string? GetMotionContent(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable motionConfig = GetMotionConfig(id);
		if (!motionConfig.HasValue)
		{
			return null;
		}
		Motion value = motionConfig.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Content, (string)null);
	}

	public int? GetMotionUnLockConditionGroup(int id)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable motionConfig = GetMotionConfig(id);
		if (!motionConfig.HasValue)
		{
			return null;
		}
		Motion value = motionConfig.Value;
		return value.CondGroupId;
	}

	public int? GetMotionRoleId(int id)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable motionConfig = GetMotionConfig(id);
		if (!motionConfig.HasValue)
		{
			return null;
		}
		Motion value = motionConfig.Value;
		return value.RoleId;
	}

	public int? GetMotionType(int id)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable motionConfig = GetMotionConfig(id);
		if (!motionConfig.HasValue)
		{
			return null;
		}
		Motion value = motionConfig.Value;
		return value.Type;
	}

	public int? GetMotionSort(int id)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable motionConfig = GetMotionConfig(id);
		if (!motionConfig.HasValue)
		{
			return null;
		}
		Motion value = motionConfig.Value;
		return value.Sort;
	}

	public string? GetMotionImg(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable motionConfig = GetMotionConfig(id);
		if (!motionConfig.HasValue)
		{
			return null;
		}
		Motion value = motionConfig.Value;
		return value.MotionImg;
	}

	public string? GetMotionAnimation(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable motionConfig = GetMotionConfig(id);
		if (!motionConfig.HasValue)
		{
			return null;
		}
		Motion value = motionConfig.Value;
		return value.AniMontage;
	}

	public static MotionConfig GetOrCreateInstance()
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
		_Instance = new MotionConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotionConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
