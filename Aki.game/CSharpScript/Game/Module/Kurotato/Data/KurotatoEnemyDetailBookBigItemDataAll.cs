using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoEnemyDetailBookBigItemDataAll : KurotatoEnemyDetailBookBigItemData
{
	public int RiskType { get; set; }

	public KurotatoEnemyDetailBookBigItemDataAll(int targetLevel, int riskType)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		TabAllOrWave = EKurotatoEnemyDetailBookTabAllOrWave.All;
		TargetLevel = targetLevel;
		RiskType = riskType;
		List<KurotatoWave> waveByLevelId = KurotatoConfig.Instance.GetWaveByLevelId(targetLevel);
		if (waveByLevelId == null || waveByLevelId.Count == 0)
		{
			return;
		}
		foreach (KurotatoWave item in waveByLevelId)
		{
			KurotatoWave current = item;
			if (current.WaveType == 1)
			{
				continue;
			}
			int monsterSpawnGroupLength = current.MonsterSpawnGroupLength;
			for (int i = 0; i < monsterSpawnGroupLength; i++)
			{
				int spawnId = current.MonsterSpawnGroup(i);
				Nullable spawnById = KurotatoConfig.Instance.GetSpawnById(spawnId);
				if (!spawnById.HasValue)
				{
					continue;
				}
				KurotatoSpawn value = spawnById.Value;
				int monsterIdsLength = value.MonsterIdsLength;
				for (int j = 0; j < monsterIdsLength; j++)
				{
					value = spawnById.Value;
					int num = value.MonsterIds(j);
					if (WaveMonsterIdToNum.ContainsKey(num))
					{
						continue;
					}
					Nullable monsterTypeById = KurotatoConfig.Instance.GetMonsterTypeById(num);
					KurotatoMonsterType valueOrDefault;
					if (monsterTypeById.HasValue)
					{
						valueOrDefault = monsterTypeById.GetValueOrDefault();
						if (valueOrDefault.RiskType == 4)
						{
							continue;
						}
					}
					if (monsterTypeById.HasValue)
					{
						valueOrDefault = monsterTypeById.GetValueOrDefault();
						if (valueOrDefault.RiskType == 5)
						{
							continue;
						}
					}
					int? num2;
					if (!monsterTypeById.HasValue)
					{
						num2 = null;
					}
					else
					{
						valueOrDefault = monsterTypeById.GetValueOrDefault();
						num2 = valueOrDefault.RiskType;
					}
					if (num2 != RiskType)
					{
						continue;
					}
					Nullable monsterConfigById = KurotatoConfig.Instance.GetMonsterConfigById(num);
					if (monsterConfigById.HasValue)
					{
						KurotatoMonster value2 = monsterConfigById.Value;
						if (!value2.IsHideInBook)
						{
							WaveMonsterIdToNum[num] = 1;
							MonsterGridItemDataList.Add(new KurotatoEnemyData(num));
						}
					}
				}
			}
		}
		MonsterGridItemDataList.Sort((KurotatoEnemyData a, KurotatoEnemyData b) => b.RiskType - a.RiskType);
	}
}
