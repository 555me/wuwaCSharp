using System.Collections.Generic;

public interface ISkillBattleContext
{
	int VisionId { get; set; }

	List<string> BattleFlags { get; set; }
}
