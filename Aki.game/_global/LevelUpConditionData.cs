using System.Collections.Generic;

public class LevelUpConditionData
{
	public bool HasHighQuality;

	public bool HasBeStrength;

	public bool HasResonance;

	public bool CheckAllCondition()
	{
		if (HasHighQuality && HasBeStrength)
		{
			return HasResonance;
		}
		return false;
	}

	public string[] GetConditionTextList()
	{
		List<string> list = new List<string>();
		if (HasHighQuality)
		{
			string textById = TextConfig.Instance.GetTextById("WeaponHighQuality");
			list.Add(textById);
		}
		if (HasBeStrength)
		{
			string textById2 = TextConfig.Instance.GetTextById("WeaponHasLevelUp");
			list.Add(textById2);
		}
		if (HasResonance)
		{
			string textById3 = TextConfig.Instance.GetTextById("WeaponHasResonance");
			list.Add(textById3);
		}
		return list.ToArray();
	}
}
