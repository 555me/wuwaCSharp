using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestStatisticsUseSkillT
{
	public EStatisticsEventType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public int SkillId { get; set; }

	public bool IsWaitFinish { get; set; }

	public byte NullMask { get; set; }

	public IQuestStatisticsUseSkillT()
	{
		Type = EStatisticsEventType.Collect;
		Var = null;
		SkillId = 0;
		IsWaitFinish = false;
		NullMask = 0;
	}
}
