using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolBonusData : SolarSchoolRecordBase
{
	private readonly Dictionary<ESolarSchoolBonusType, int> bonusValues = new Dictionary<ESolarSchoolBonusType, int>();

	public int GetBonus(ESolarSchoolBonusType type)
	{
		return bonusValues.GetValueOrDefault(type, 0);
	}

	public int AddBonus(ESolarSchoolBonusType type, int delta)
	{
		int num = GetBonus(type) + delta;
		if (num == 0)
		{
			bonusValues.Remove(type);
		}
		else
		{
			bonusValues[type] = num;
		}
		return num;
	}

	public override void Serialize(SolarSchoolSaveGamePb gameData)
	{
	}

	public override void Deserialize(SolarSchoolSaveGamePb gameData)
	{
		bonusValues.Clear();
	}
}
