using System.Collections.Generic;

public class RedNameMonsterEnterBattleLogData : PlayerCommonLogData
{
	public int i_monster_id;

	public List<int> o_team_character = new List<int>();

	public override string event_id { get; set; } = "2116";
}
