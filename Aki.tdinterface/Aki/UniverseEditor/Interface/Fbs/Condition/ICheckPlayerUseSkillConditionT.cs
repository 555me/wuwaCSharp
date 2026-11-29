using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerUseSkillConditionT
{
	public ECondition Type { get; set; }

	public ECommonMatchType CheckType { get; set; }

	public List<ISkillUseTypeRoleSkillT> CheckSkills { get; set; }

	public ICheckPlayerUseSkillConditionT()
	{
		Type = ECondition.CompareVar;
		CheckType = ECommonMatchType.MatchAll;
		CheckSkills = null;
	}
}
