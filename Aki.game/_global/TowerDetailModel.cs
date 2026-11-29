using System;
using System.Collections.Generic;

[Model(0)]
public class TowerDetailModel : ModelBase
{
	public int CurrentSelectDetailId;

	public string TowerTitle = string.Empty;

	public int SwitchButtonIndex;

	public List<TowerSwitchData> SwitchData = new List<TowerSwitchData>();

	private Dictionary<TowerSwitchData, List<TowerDetailBuffData>> BuffMap = new Dictionary<TowerSwitchData, List<TowerDetailBuffData>>();

	private Dictionary<TowerSwitchData, List<TowerDetailMonsterData>> MonsterMap = new Dictionary<TowerSwitchData, List<TowerDetailMonsterData>>();

	private static TowerDetailModel? _Instance;

	public static TowerDetailModel Instance => _Instance;

	public void AddSwitchData(int index, string name)
	{
		TowerSwitchData towerSwitchData = new TowerSwitchData();
		towerSwitchData.Index = index;
		towerSwitchData.Name = name;
		BuffMap[towerSwitchData] = new List<TowerDetailBuffData>();
		MonsterMap[towerSwitchData] = new List<TowerDetailMonsterData>();
		SwitchData.Add(towerSwitchData);
	}

	public void AddBuff(int index, List<TowerDetailBuff> buffs, string title, int priority)
	{
		TowerDetailBuffData towerDetailBuffData = new TowerDetailBuffData();
		towerDetailBuffData.Buffs = buffs;
		towerDetailBuffData.Title = title;
		towerDetailBuffData.Priority = priority;
		for (int i = 0; i < SwitchData.Count; i++)
		{
			TowerSwitchData towerSwitchData = SwitchData[i];
			if (towerSwitchData.Index == index && BuffMap.TryGetValue(towerSwitchData, out List<TowerDetailBuffData> value))
			{
				value.Add(towerDetailBuffData);
			}
		}
	}

	public List<TowerDetailBuffData>? GetBuffs(TowerSwitchData switchData)
	{
		if (BuffMap.TryGetValue(switchData, out List<TowerDetailBuffData> value))
		{
			return value;
		}
		return null;
	}

	public void AddMonster(int index, List<TowerDetailMonster> towerDetailMonster, string title, int priority)
	{
		TowerDetailMonsterData towerDetailMonsterData = new TowerDetailMonsterData();
		towerDetailMonsterData.Title = title;
		towerDetailMonsterData.MonsterInfos = towerDetailMonster;
		towerDetailMonsterData.Priority = priority;
		for (int i = 0; i < SwitchData.Count; i++)
		{
			TowerSwitchData towerSwitchData = SwitchData[i];
			if (towerSwitchData.Index == index && MonsterMap.TryGetValue(towerSwitchData, out List<TowerDetailMonsterData> value))
			{
				value.Add(towerDetailMonsterData);
			}
		}
	}

	public List<TowerDetailMonsterData>? GetMonsters(TowerSwitchData switchData)
	{
		if (MonsterMap.TryGetValue(switchData, out List<TowerDetailMonsterData> value))
		{
			return value;
		}
		return null;
	}

	public void Reset()
	{
		BuffMap = new Dictionary<TowerSwitchData, List<TowerDetailBuffData>>();
		MonsterMap = new Dictionary<TowerSwitchData, List<TowerDetailMonsterData>>();
		SwitchData = new List<TowerSwitchData>();
	}

	public static TowerDetailModel GetOrCreateInstance()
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
		_Instance = new TowerDetailModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TowerDetailModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
