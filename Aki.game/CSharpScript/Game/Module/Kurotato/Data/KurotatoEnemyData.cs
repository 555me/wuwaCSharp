using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;

namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoEnemyData
{
	public int MonsterId { get; set; }

	public int CountNum { get; set; } = 1;

	public string Name { get; set; } = "";

	public string Desc { get; set; } = "";

	public string IconPath { get; set; } = "";

	public int RiskType { get; set; }

	public int BodyType { get; set; }

	public Nullable RiskTypeConfig { get; set; }

	public Nullable BodyTypeConfig { get; set; }

	public List<KurotatoEnemyBasePropertyData> BasePropertyDataList { get; set; } = new List<KurotatoEnemyBasePropertyData>();

	public List<KurotatoEnemyCharacteristicData> CharacteristicDataList { get; set; } = new List<KurotatoEnemyCharacteristicData>();

	public KurotatoEnemyData(int monsterId, int countNum = 1)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		MonsterId = monsterId;
		CountNum = countNum;
		Nullable monsterConfigById = KurotatoConfig.Instance.GetMonsterConfigById(monsterId);
		Nullable monsterTypeById = KurotatoConfig.Instance.GetMonsterTypeById(monsterId);
		if (!monsterConfigById.HasValue || !monsterTypeById.HasValue)
		{
			return;
		}
		KurotatoMonster value = monsterConfigById.Value;
		Name = value.Name;
		value = monsterConfigById.Value;
		Desc = value.Desc;
		KurotatoMonsterType value2 = monsterTypeById.Value;
		IconPath = value2.Icon;
		value2 = monsterTypeById.Value;
		RiskType = value2.RiskType;
		value2 = monsterTypeById.Value;
		BodyType = value2.BodyType;
		RiskTypeConfig = KurotatoConfig.Instance.GetMonsterRiskConfig(RiskType);
		BodyTypeConfig = KurotatoConfig.Instance.GetBodyTypeConfig(BodyType);
		KurotatoConfig instance = KurotatoConfig.Instance;
		value = monsterConfigById.Value;
		Nullable baseProperty = instance.GetBaseProperty(value.BasicProperty);
		if (baseProperty.HasValue)
		{
			KSCBaseProperty value3 = baseProperty.Value;
			int lifeMax = value3.LifeMax;
			value3 = baseProperty.Value;
			int moveSpeed = value3.MoveSpeed;
			value3 = baseProperty.Value;
			int atk = value3.Atk;
			if (lifeMax > 0)
			{
				BasePropertyDataList.Add(new KurotatoEnemyBasePropertyData(EKurotatoEnemyAttrType.LifeMax, lifeMax));
			}
			if (moveSpeed > 0)
			{
				BasePropertyDataList.Add(new KurotatoEnemyBasePropertyData(EKurotatoEnemyAttrType.MoveSpeed, moveSpeed));
			}
			if (atk > 0)
			{
				BasePropertyDataList.Add(new KurotatoEnemyBasePropertyData(EKurotatoEnemyAttrType.Attack, atk));
			}
		}
		value = monsterConfigById.Value;
		int tagLength = value.TagLength;
		for (int i = 0; i < tagLength; i++)
		{
			value = monsterConfigById.Value;
			int id = value.Tag(i);
			CharacteristicDataList.Add(new KurotatoEnemyCharacteristicData(id));
		}
	}

	public string GetQualityPathGrid()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		KurotatoMonsterRisk value = RiskTypeConfig.Value;
		return value.GridQualityPath;
	}

	public List<string> GetGridTagPathList()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Nullable monsterConfigById = KurotatoConfig.Instance.GetMonsterConfigById(MonsterId);
		if (!monsterConfigById.HasValue)
		{
			return new List<string>();
		}
		KurotatoMonster value = monsterConfigById.Value;
		int tagLength = value.TagLength;
		List<string> list = new List<string>();
		for (int i = 0; i < tagLength; i++)
		{
			value = monsterConfigById.Value;
			int tagId = value.Tag(i);
			Nullable monsterTagById = KurotatoConfig.Instance.GetMonsterTagById(tagId);
			object obj;
			if (!monsterTagById.HasValue)
			{
				obj = null;
			}
			else
			{
				KurotatoMonsterTag valueOrDefault = monsterTagById.GetValueOrDefault();
				obj = valueOrDefault.Icon;
			}
			if (obj == null)
			{
				obj = "";
			}
			string text = (string)obj;
			if (text != "")
			{
				list.Add(text);
			}
		}
		if (list.Count == 0)
		{
			string item = UiResourceConfig.Instance?.GetResourcePath(ETrapDefenseResKey.MonsterTagUnStateIcon.ToString()) ?? "";
			return new List<string> { item };
		}
		return list;
	}

	public string GetRiskTypeText()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!RiskTypeConfig.HasValue)
		{
			return "";
		}
		KurotatoMonsterRisk value = RiskTypeConfig.Value;
		return value.Name;
	}

	public string GetBodyTypeText()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!BodyTypeConfig.HasValue)
		{
			return "";
		}
		KurotatoMonsterBody value = BodyTypeConfig.Value;
		return value.Name;
	}
}
