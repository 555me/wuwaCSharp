using System.Collections.Generic;

public class BattleStartLogData : PlayerCommonLogData
{
	public int i_area_id;

	public double f_x;

	public double f_y;

	public double f_z;

	public string s_battle_id = "";

	public List<int> s_team_character;

	public List<int> s_team_hp_per;

	public override string event_id => "102704";
}
