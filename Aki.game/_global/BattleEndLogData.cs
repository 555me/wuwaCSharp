using System.Collections.Generic;

public class BattleEndLogData : PlayerCommonLogData
{
	public int i_area_id;

	public double f_x;

	public double f_y;

	public double f_z;

	public string s_battle_id = "";

	public List<int> s_team_character = new List<int>();

	public List<int> s_team_hp_per = new List<int>();

	public List<MonsterInfoLogData> s_monster_hate = new List<MonsterInfoLogData>();

	public List<MonsterInfoLogData> s_death_monster = new List<MonsterInfoLogData>();

	public List<MonsterInfoLogData> s_run_monster = new List<MonsterInfoLogData>();

	public int i_result;

	public int i_death_role_count;

	public int i_revive_times;

	public int i_change_character_times;

	public int i_qte_times;

	public long l_acc_damage;

	public long l_acc_shield_damage;

	public long l_acc_self_damage;

	public long l_acc_skill_heal;

	public long l_acc_item_heal;

	public int i_stop_times;

	public int i_damage_max;

	public int i_acc_dodge_times;

	public int i_dodge_succ_times;

	public int i_non_character_damage;

	public int i_non_character_shield_damage;

	public int i_cost_time;

	public int i_counter_attack_times;

	public int i_bullet_rebound_times;

	public double i_move_duration;

	public double i_swim_duration;

	public double i_glide_duration;

	public double i_climb_duration;

	public double i_behit_duration;

	public double i_skill_duration;

	public double i_dash_duration;

	public double i_other_duration;

	public override string event_id { get; set; } = "102705";
}
