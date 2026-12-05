using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;

[Config(0)]
public class RhythmShipConfig : ConfigBase
{
	private static RhythmShipConfig? _Instance;

	public static RhythmShipConfig Instance => _Instance;

	public Nullable GetRhythmShipPlanetById(int id)
	{
		return ConfigRhythmShipPlanetById.GetConfig(id, true);
	}

	public List<int> GetRhythmShipPlanetIdListByType(int type, int activityId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (RhythmShipPlanet item in ConfigRhythmShipPlanetByType.GetConfigList(type, true) ?? new List<RhythmShipPlanet>())
		{
			RhythmShipPlanet current = item;
			if (type == 2 || current.ActivityId == activityId)
			{
				list.Add(current.Id);
			}
		}
		return list;
	}

	public Nullable GetRhythmShipLevelById(int id)
	{
		return ConfigRhythmShipLevelById.GetConfig(id, true);
	}

	public Nullable GetRhythmShipSubLevelById(int id)
	{
		return ConfigRhythmSubLevelById.GetConfig(id, true);
	}

	public IReadOnlyList<RhythmSubLevel>? GetRhythmShipSubLevelByLevelId(int id)
	{
		return ConfigRhythmSubLevelByLevelId.GetConfigList(id, true);
	}

	public List<int> GetRhythmShipSubLevelIdByLevelId(int id)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (RhythmSubLevel item in ConfigRhythmSubLevelByLevelId.GetConfigList(id, true) ?? new List<RhythmSubLevel>())
		{
			RhythmSubLevel current = item;
			list.Add(current.Id);
		}
		return list;
	}

	public List<int> GetRhythmShipLevelIdListByPlanet(int planet)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (RhythmShipLevel item in ConfigRhythmShipLevelByPlanet.GetConfigList(planet, true) ?? new List<RhythmShipLevel>())
		{
			RhythmShipLevel current = item;
			list.Add(current.Id);
		}
		return list;
	}

	public Nullable GetRhythmRoleById(int id)
	{
		return ConfigRhythmRoleById.GetConfig(id, true);
	}

	public Nullable GetRhythmRoleEffectById(int id)
	{
		Nullable config = ConfigRhythmEffectById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)59, "RhythmEffect not found", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public List<int> GetRhythmRoleAll()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (RhythmRole item in ConfigRhythmRoleAll.GetConfigList(true) ?? new List<RhythmRole>())
		{
			RhythmRole current = item;
			list.Add(current.Id);
		}
		return list;
	}

	public Nullable GetRhythmShipTaskById(int id)
	{
		return ConfigRhythmTaskById.GetConfig(id, true);
	}

	public List<int> GetRhythmShipTaskIdByTypeAndActivityId(int type, int activityData)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (RhythmTask item in ConfigRhythmTaskByActivityIdAndTaskType.GetConfigList(activityData, type, true) ?? new List<RhythmTask>())
		{
			RhythmTask current = item;
			list.Add(current.Id);
		}
		return list;
	}

	public Nullable GetRhythmShipTaskTabById(int id)
	{
		return ConfigRhythmTaskTabById.GetConfig(id, true);
	}

	public List<int> GetRhythmShipTaskTabByTabIdAndActivityId(int tab, int activityData)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (RhythmTask item in ConfigRhythmTaskByActivityIdAndTaskTab.GetConfigList(activityData, tab, true) ?? new List<RhythmTask>())
		{
			RhythmTask current = item;
			list.Add(current.Id);
		}
		return list;
	}

	public Nullable GetRhythmShipBgById(int id)
	{
		return ConfigRhythmBgById.GetConfig(id, true);
	}

	public List<int> GetRhythmShipActionAll()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (RhythmShipAction item in ConfigRhythmShipActionAll.GetConfigList(true) ?? new List<RhythmShipAction>())
		{
			RhythmShipAction current = item;
			list.Add(current.Id);
		}
		return list;
	}

	public Nullable GetRhythmShipActionById(int id)
	{
		return ConfigRhythmShipActionById.GetConfig(id, true);
	}

	public Nullable GetRhythmShipActivity(int id)
	{
		return ConfigRhythmActivityByActivityId.GetConfig(id, true);
	}

	public static RhythmShipConfig GetOrCreateInstance()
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
		_Instance = new RhythmShipConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RhythmShipConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
