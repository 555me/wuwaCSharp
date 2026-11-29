using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public class SkillRunner(EnergyPool energy, List<ISkill> skills)
{
	private readonly bool[] Released = new bool[skills.Count];

	public int FullNode { get; } = MaxNode(skills);

	private static int MaxNode(List<ISkill> skills)
	{
		int num = 0;
		foreach (ISkill skill in skills)
		{
			if (skill.EnergyNode > num)
			{
				num = skill.EnergyNode;
			}
		}
		return num;
	}

	public ISkill? TakeReleasable()
	{
		for (int i = 0; i < skills.Count; i++)
		{
			if (!Released[i] && energy.Reached(skills[i].EnergyNode))
			{
				Released[i] = true;
				return skills[i];
			}
		}
		return null;
	}

	public bool IsUltimate(ISkill skill)
	{
		if (FullNode > 0)
		{
			return skill.EnergyNode >= FullNode;
		}
		return false;
	}

	public void CompleteRelease(ISkill skill)
	{
		if (IsUltimate(skill))
		{
			energy.StartNewCycle(FullNode);
			for (int i = 0; i < Released.Length; i++)
			{
				Released[i] = false;
			}
		}
	}

	public void Reset()
	{
		for (int i = 0; i < Released.Length; i++)
		{
			Released[i] = false;
		}
	}

	public void CollectDisplays(List<SkillPointDisplayData> buffer, int displayEnergy)
	{
		buffer.Clear();
		for (int i = 0; i < skills.Count; i++)
		{
			ISkill skill = skills[i];
			buffer.Add(new SkillPointDisplayData(skill.EnergyNode, skill.Icon, displayEnergy >= skill.EnergyNode, Released[i]));
		}
		buffer.Sort((SkillPointDisplayData x, SkillPointDisplayData y) => x.EnergyNode.CompareTo(y.EnergyNode));
	}
}
