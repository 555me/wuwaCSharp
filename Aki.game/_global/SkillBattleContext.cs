using System.Collections.Generic;

public class SkillBattleContext : ISkillBattleContext
{
	public int VisionId { get; set; }

	public List<string> BattleFlags { get; set; } = new List<string>();
}
