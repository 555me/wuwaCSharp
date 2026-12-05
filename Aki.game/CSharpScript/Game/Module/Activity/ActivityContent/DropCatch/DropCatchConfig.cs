using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

[Config(0)]
public class DropCatchConfig : ConfigBase
{
	private static DropCatchConfig? _Instance;

	public static DropCatchConfig Instance => _Instance;

	public IReadOnlyList<DropCatchGameplay>? GetDropCatchGameplayByActivityId(int activityId)
	{
		return ConfigDropCatchGameplayByActivityId.GetConfigList(activityId, true);
	}

	public IReadOnlyList<DropCatchRole>? GetAllDropCatchRole()
	{
		return ConfigDropCatchRoleAll.GetConfigList(true);
	}

	public Nullable GetDropCatchGameplayById(int id)
	{
		return ConfigDropCatchGameplayById.GetConfig(id, true);
	}

	public Nullable GetDropCatchRoleById(int id)
	{
		return ConfigDropCatchRoleById.GetConfig(id, true);
	}

	public Nullable GetDropCatchDropItemById(int id)
	{
		return ConfigDropCatchDropItemById.GetConfig(id, true);
	}

	public IReadOnlyList<DropCatchDropItem>? GetAllDropItemConfig()
	{
		return ConfigDropCatchDropItemAll.GetConfigList(true);
	}

	public Nullable GetDropCatchDropPoolById(int id)
	{
		return ConfigDropCatchDropPoolById.GetConfig(id, true);
	}

	public Nullable GetDropCatchRewardById(int id)
	{
		return ConfigDropCatchRewardById.GetConfig(id, true);
	}

	public Nullable GetTargetRoleLevelInfo(int activityId, int roleId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DropCatchGameplay> dropCatchGameplayByActivityId = GetDropCatchGameplayByActivityId(activityId);
		if (dropCatchGameplayByActivityId != null)
		{
			foreach (DropCatchGameplay item in dropCatchGameplayByActivityId)
			{
				DropCatchGameplay current = item;
				if (current.RoleId == roleId && current.ActivityId > 0)
				{
					return current;
				}
			}
		}
		return null;
	}

	public IReadOnlyList<DropCatchRoleBook>? GetDropCatchRoleBookAll()
	{
		return ConfigDropCatchRoleBookAll.GetConfigList(true);
	}

	public Nullable GetDropCatchRoleBookById(int id)
	{
		return ConfigDropCatchRoleBookById.GetConfig(id, true);
	}

	public static DropCatchConfig GetOrCreateInstance()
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
		_Instance = new DropCatchConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DropCatchConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
