using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.KuroSimpleCombat;
using UnrealEngine;

public class MotorcycleArrowEffectManager
{
	public Dictionary<int, int> PlayerLevelBuff = new Dictionary<int, int>();

	public Dictionary<int, int> PlayerWaveGroupBuff = new Dictionary<int, int>();

	public MotorcycleArrowSubController Controller;

	public HashSet<int> MonsterBuff = new HashSet<int>();

	public Dictionary<int, int> MonsterLevelBuff = new Dictionary<int, int>();

	public Dictionary<int, int> MonsterWaveGroupBuff = new Dictionary<int, int>();

	private int DamageAmplifyWaveGroupId;

	public static MotorcycleArrowEffectManager Create(MotorcycleArrowSubController controller)
	{
		return new MotorcycleArrowEffectManager
		{
			Controller = controller
		};
	}

	public void AddBuffEffect(int buffEffectId, int? fixValidCount, bool bPlayerBuff)
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		Nullable buffEffectById = MotorcycleArrowConfig.Instance.GetBuffEffectById(buffEffectId);
		if (!buffEffectById.HasValue || (fixValidCount.HasValue && fixValidCount.Value <= 0))
		{
			return;
		}
		MotorFightBuffEffect value;
		if (bPlayerBuff)
		{
			MotorcycleArrowSubModel motorcycleArrowSubModel = KuroSimpleCombatController.Instance.CurSubModel as MotorcycleArrowSubModel;
			KuroSimpleCombatController instance = KuroSimpleCombatController.Instance;
			int kscPlayerEntityId = motorcycleArrowSubModel.KscPlayerEntityId;
			value = buffEffectById.Value;
			instance.ModifyBuffAsync(kscPlayerEntityId, isAdd: true, value.BuffId);
			KuroSimpleCombatController instance2 = KuroSimpleCombatController.Instance;
			int motorcycleKscEntityId = motorcycleArrowSubModel.MotorcycleKscEntityId;
			value = buffEffectById.Value;
			instance2.ModifyBuffAsync(motorcycleKscEntityId, isAdd: true, value.BuffId);
			value = buffEffectById.Value;
			if (value.DurationType == 1)
			{
				Dictionary<int, int> playerLevelBuff = PlayerLevelBuff;
				value = buffEffectById.Value;
				int buffId = value.BuffId;
				int? num = fixValidCount;
				int value2;
				if (!num.HasValue)
				{
					value = buffEffectById.Value;
					value2 = value.Param1;
				}
				else
				{
					value2 = num.GetValueOrDefault();
				}
				playerLevelBuff[buffId] = value2;
				return;
			}
			value = buffEffectById.Value;
			if (value.DurationType == 2)
			{
				Dictionary<int, int> playerWaveGroupBuff = PlayerWaveGroupBuff;
				value = buffEffectById.Value;
				int buffId2 = value.BuffId;
				int? num = fixValidCount;
				int value3;
				if (!num.HasValue)
				{
					value = buffEffectById.Value;
					value3 = value.Param1;
				}
				else
				{
					value3 = num.GetValueOrDefault();
				}
				playerWaveGroupBuff[buffId2] = value3;
			}
			return;
		}
		value = buffEffectById.Value;
		if (value.DurationType == 1)
		{
			Dictionary<int, int> monsterLevelBuff = MonsterLevelBuff;
			value = buffEffectById.Value;
			int buffId3 = value.BuffId;
			int? num = fixValidCount;
			int value4;
			if (!num.HasValue)
			{
				value = buffEffectById.Value;
				value4 = value.Param1;
			}
			else
			{
				value4 = num.GetValueOrDefault();
			}
			monsterLevelBuff[buffId3] = value4;
		}
		else
		{
			value = buffEffectById.Value;
			if (value.DurationType == 2)
			{
				Dictionary<int, int> monsterWaveGroupBuff = MonsterWaveGroupBuff;
				value = buffEffectById.Value;
				int buffId4 = value.BuffId;
				int? num = fixValidCount;
				int value5;
				if (!num.HasValue)
				{
					value = buffEffectById.Value;
					value5 = value.Param1;
				}
				else
				{
					value5 = num.GetValueOrDefault();
				}
				monsterWaveGroupBuff[buffId4] = value5;
			}
		}
		HashSet<int> monsterBuff = MonsterBuff;
		value = buffEffectById.Value;
		monsterBuff.Add(value.BuffId);
	}

	public void OnEnterNextWaveGroup()
	{
		OnEnterNextCount(PlayerWaveGroupBuff, bPlayerBuff: true);
		OnEnterNextCount(MonsterWaveGroupBuff, bPlayerBuff: false);
	}

	public void OnEnterNextSubLevel()
	{
		OnEnterNextWaveGroup();
		OnEnterNextCount(PlayerLevelBuff, bPlayerBuff: true);
		OnEnterNextCount(MonsterLevelBuff, bPlayerBuff: false);
	}

	private void OnEnterNextCount(Dictionary<int, int> buffMap, bool bPlayerBuff)
	{
		List<int> list = new List<int>(buffMap.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			int num = list[i];
			int num2 = buffMap[num];
			if (num2 <= 1)
			{
				buffMap.Remove(num);
				if (bPlayerBuff)
				{
					RemovePlayerBuff(num);
				}
				else
				{
					MonsterBuff.Remove(num);
				}
			}
			else
			{
				buffMap[num] = num2 - 1;
			}
		}
	}

	public void RemovePlayerBuff(int buffId)
	{
		MotorcycleArrowSubModel motorcycleArrowSubModel = KuroSimpleCombatController.Instance.CurSubModel as MotorcycleArrowSubModel;
		KuroSimpleCombatController.Instance.ModifyBuffAsync(motorcycleArrowSubModel.KscPlayerEntityId, isAdd: false, buffId);
		KuroSimpleCombatController.Instance.ModifyBuffAsync(motorcycleArrowSubModel.MotorcycleKscEntityId, isAdd: false, buffId);
	}

	public void Clear()
	{
		PlayerLevelBuff.Clear();
		PlayerWaveGroupBuff.Clear();
		MonsterLevelBuff.Clear();
		MonsterWaveGroupBuff.Clear();
		MonsterBuff.Clear();
		DamageAmplifyWaveGroupId = 0;
	}

	public int? GetFixValidCount(MotorFightRoundBuffPb buffData)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		Nullable buffEffectById = MotorcycleArrowConfig.Instance.GetBuffEffectById(buffData.BuffId);
		if (!buffEffectById.HasValue)
		{
			return null;
		}
		MotorFightBuffEffect value = buffEffectById.Value;
		if (value.DurationType == 0)
		{
			return null;
		}
		value = buffEffectById.Value;
		if (value.DurationType == 1)
		{
			MotorcycleArrowSubModel motorcycleArrowSubModel = KuroSimpleCombatController.Instance.CurSubModel as MotorcycleArrowSubModel;
			value = buffEffectById.Value;
			return value.Param1 - (motorcycleArrowSubModel.SubLevelIndex - buffData.SubLevelIndex);
		}
		value = buffEffectById.Value;
		if (value.DurationType == 2)
		{
			MotorcycleArrowSubModel motorcycleArrowSubModel2 = KuroSimpleCombatController.Instance.CurSubModel as MotorcycleArrowSubModel;
			int num = motorcycleArrowSubModel2.WaveGroupCount[motorcycleArrowSubModel2.SubLevelIndex] - motorcycleArrowSubModel2.WaveGroupCount[buffData.SubLevelIndex] + buffData.WaveGroupIndex - motorcycleArrowSubModel2.CurrentGroupWaveIndex;
			value = buffEffectById.Value;
			return value.Param1 - num;
		}
		return null;
	}

	public void AddPlayerBornEffect(IList<MotorFightRoundBuffPb> buffs)
	{
		for (int i = 0; i < buffs.Count; i++)
		{
			MotorFightRoundBuffPb val = buffs[i];
			int? fixValidCount = GetFixValidCount(val);
			AddBuffEffect(val.BuffId, fixValidCount, bPlayerBuff: true);
		}
	}

	public void AddMonsterBornEffect(IList<MotorFightRoundBuffPb> buffs)
	{
		for (int i = 0; i < buffs.Count; i++)
		{
			MotorFightRoundBuffPb val = buffs[i];
			int? fixValidCount = GetFixValidCount(val);
			AddBuffEffect(val.BuffId, fixValidCount, bPlayerBuff: false);
		}
	}

	public void UpdateWaveDamageAmplify(int waveGroupId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (DamageAmplifyWaveGroupId == waveGroupId)
		{
			return;
		}
		DamageAmplifyWaveGroupId = waveGroupId;
		Nullable motorFightWaveGroupById = MotorcycleArrowConfig.Instance.GetMotorFightWaveGroupById(waveGroupId);
		if (!motorFightWaveGroupById.HasValue)
		{
			return;
		}
		MotorFightWaveGroup value = motorFightWaveGroupById.Value;
		int[] array = value.GetDamageIdsArray() ?? Array.Empty<int>();
		value = motorFightWaveGroupById.Value;
		float num = (float)value.Amplify * 0.0001f;
		if (array.Length == 0)
		{
			return;
		}
		Dictionary<int, FKSCDamage> dictionary = KuroSimpleCombatController.Instance.CurSubModel?.DamageIds;
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		UKSC_DamageId val = ((kscWorld != null) ? kscWorld.DamageData : null);
		if (dictionary == null || val == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]UpdateWaveDamageAmplify失败:未初始化", default(ReadOnlySpan<(string, object)>));
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = array[i];
			if (!dictionary.TryGetValue(num2, out var value2))
			{
				KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]UpdateWaveDamageAmplify失败:未找到伤害数据" + num2, default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				val.UpdateDamageAmplify(num2, value2.Amplify * num);
			}
		}
	}
}
