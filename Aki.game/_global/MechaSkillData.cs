using System.Collections.Generic;

public class MechaSkillData
{
	private readonly Dictionary<int, int> SkillLevelMap = new Dictionary<int, int>();

	public int GetSkillLevel(int skillId)
	{
		if (!SkillLevelMap.TryGetValue(skillId, out var value))
		{
			return 1;
		}
		return value;
	}

	public void SetSkillLevel(int skillId, int level)
	{
		SkillLevelMap[skillId] = level;
	}

	public Dictionary<int, int> GetSkillLevelMap()
	{
		return SkillLevelMap;
	}

	public void RefreshSkillLevels(IDictionary<int, int>? skillLevels)
	{
		SkillLevelMap.Clear();
		if (skillLevels == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> skillLevel in skillLevels)
		{
			SkillLevelMap[skillLevel.Key] = skillLevel.Value;
		}
	}
}
