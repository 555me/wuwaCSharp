using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseMonsterTypeData
{
	public int Id;

	public TrapDefenseMonsterRisk Config;

	private List<TrapDefenseMonsterData> MonsterDataList = new List<TrapDefenseMonsterData>();

	public static TrapDefenseMonsterTypeData Create(TrapDefenseMonsterRisk config)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseMonsterTypeData trapDefenseMonsterTypeData = new TrapDefenseMonsterTypeData(config.Id);
		trapDefenseMonsterTypeData.Config = config;
		trapDefenseMonsterTypeData.Init();
		return trapDefenseMonsterTypeData;
	}

	private TrapDefenseMonsterTypeData(int id)
	{
		Id = id;
	}

	private void Init()
	{
	}

	public List<TrapDefenseMonsterData> GetMonsterDataList(bool showInInstance = true)
	{
		if (MonsterDataList.Count <= 0)
		{
			foreach (TrapDefenseMonsterData value in TrapDefenseModel.Instance.ViewModelMonster.GetMonsterMap().Values)
			{
				if (value.ConfigType.RiskType == Id)
				{
					MonsterDataList.Add(value);
				}
			}
			List<TrapDefenseMonsterData> list = new List<TrapDefenseMonsterData>(MonsterDataList);
			Dictionary<TrapDefenseMonsterData, int> orderIndexMap = new Dictionary<TrapDefenseMonsterData, int>();
			for (int i = 0; i < list.Count; i++)
			{
				orderIndexMap[list[i]] = i;
			}
			list.Sort((TrapDefenseMonsterData a, TrapDefenseMonsterData b) => (a.SortId != b.SortId) ? (a.SortId - b.SortId) : (orderIndexMap[a] - orderIndexMap[b]));
			MonsterDataList = list;
		}
		if (showInInstance)
		{
			List<TrapDefenseMonsterData> list2 = new List<TrapDefenseMonsterData>();
			{
				foreach (TrapDefenseMonsterData monsterData in MonsterDataList)
				{
					if (monsterData.InTheInstance)
					{
						list2.Add(monsterData);
					}
				}
				return list2;
			}
		}
		return MonsterDataList;
	}
}
