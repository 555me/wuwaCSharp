using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestStatisticsUseSkillNewT
{
	public EStatisticsEventType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public TUseSkillCheckUnion SkillCheck { get; set; }

	public bool IsWaitFinish { get; set; }

	public byte NullMask { get; set; }

	public IQuestStatisticsUseSkillNewT()
	{
		Type = EStatisticsEventType.Collect;
		Var = null;
		SkillCheck = null;
		IsWaitFinish = false;
		NullMask = 0;
	}
}
