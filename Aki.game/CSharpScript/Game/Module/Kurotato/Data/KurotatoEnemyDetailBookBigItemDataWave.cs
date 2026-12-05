using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoEnemyDetailBookBigItemDataWave : KurotatoEnemyDetailBookBigItemData
{
	public int ThisWave { get; set; }

	public EKurotatoWaveStatus WaveStatus { get; set; } = EKurotatoWaveStatus.NotCompleted;

	public bool IsHighDiff { get; set; }

	public KurotatoEnemyDetailBookBigItemDataWave(int targetLevel, int thisWave, int curWave = 0)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		TabAllOrWave = EKurotatoEnemyDetailBookTabAllOrWave.Wave;
		TargetLevel = targetLevel;
		ThisWave = thisWave;
		if (thisWave == curWave)
		{
			WaveStatus = EKurotatoWaveStatus.Current;
		}
		else if (thisWave < curWave)
		{
			WaveStatus = EKurotatoWaveStatus.Completed;
		}
		else
		{
			WaveStatus = EKurotatoWaveStatus.NotCompleted;
		}
		Nullable monsterByLevelIdAndWaveId = KurotatoConfig.Instance.GetMonsterByLevelIdAndWaveId(targetLevel, thisWave);
		if (monsterByLevelIdAndWaveId.HasValue)
		{
			KurotatoWave value = monsterByLevelIdAndWaveId.Value;
			int monsterSpawnGroupLength = value.MonsterSpawnGroupLength;
			for (int i = 0; i < monsterSpawnGroupLength; i++)
			{
				int spawnId = value.MonsterSpawnGroup(i);
				Nullable spawnById = KurotatoConfig.Instance.GetSpawnById(spawnId);
				if (!spawnById.HasValue)
				{
					continue;
				}
				KurotatoSpawn value2 = spawnById.Value;
				int monsterIdsLength = value2.MonsterIdsLength;
				for (int j = 0; j < monsterIdsLength; j++)
				{
					value2 = spawnById.Value;
					int num = value2.MonsterIds(j);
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
					if (WaveMonsterIdToNum.ContainsKey(num))
					{
						WaveMonsterIdToNum[num] += 1;
					}
					else
					{
						WaveMonsterIdToNum[num] = 1;
					}
				}
			}
			foreach (int key in WaveMonsterIdToNum.Keys)
			{
				Nullable monsterConfigById = KurotatoConfig.Instance.GetMonsterConfigById(key);
				if (monsterConfigById.HasValue)
				{
					KurotatoMonster value3 = monsterConfigById.Value;
					if (!value3.IsHideInBook)
					{
						MonsterGridItemDataList.Add(new KurotatoEnemyData(key));
					}
				}
			}
		}
		MonsterGridItemDataList.Sort((KurotatoEnemyData a, KurotatoEnemyData b) => b.RiskType - a.RiskType);
	}
}
