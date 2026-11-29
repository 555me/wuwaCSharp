using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class IQuestPlayerHitCount_SetValue
{
	public EPlayerHitStatisticsType Type;

	public float? Cd;

	public List<int> EntityIds;

	public List<int> SkillIds;
}
