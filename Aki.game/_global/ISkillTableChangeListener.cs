using System.Collections.Generic;

public interface ISkillTableChangeListener
{
	void OnSkillIdsChanged(IReadOnlyList<int> candidateSkillIds);
}
