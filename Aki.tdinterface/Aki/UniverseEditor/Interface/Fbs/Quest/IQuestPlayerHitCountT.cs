using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestPlayerHitCountT
{
	public EPlayerHitStatisticsType Type { get; set; }

	public float Cd { get; set; }

	public List<int> EntityIds { get; set; }

	public List<int> SkillIds { get; set; }

	public byte NullMask { get; set; }

	public IQuestPlayerHitCountT()
	{
		Type = EPlayerHitStatisticsType.HitCount;
		Cd = 0f;
		EntityIds = null;
		SkillIds = null;
		NullMask = 0;
	}
}
