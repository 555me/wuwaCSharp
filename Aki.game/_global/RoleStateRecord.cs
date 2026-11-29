using System.Collections.Generic;

public class RoleStateRecord : PlayerCommonLogData
{
	public string s_battle_id = "";

	public int i_role_id;

	public int i_role_type;

	public int i_role_level;

	public int i_role_quality;

	public int i_role_reson;

	public int i_vision_skill_id;

	public int i_vision_skill_level;

	public int i_weapon_id;

	public int i_weapon_type;

	public int i_weapon_quality;

	public int i_weapon_level;

	public double i_hp_max;

	public double i_begin_hp;

	public double i_end_hp;

	public int i_death_times;

	public int i_revive_times;

	public long l_acc_damage;

	public long l_acc_shield_damage;

	public int TotalGetDamage;

	public int TotalGetDamageTimes;

	public long l_acc_heal_self;

	public long l_acc_heal_other;

	public long l_acc_item_heal;

	public int i_acc_dodge_times;

	public int i_dodge_succ_times;

	public int i_enter_times;

	public int i_leave_times;

	public double LastGoToBattleTimePoint;

	public double i_acc_time;

	public int i_use_item_count;

	public int i_counter_attack_times;

	public int i_bullet_rebound_times;

	public int i_full_element_times;

	public float l_acc_element;

	public int i_full_energy_times;

	public float l_acc_energy;

	public int i_team_position;

	public long i_enter_battle_score;

	public Dictionary<string, int> s_role_skill;

	public List<List<int>> s_phantom_battle_data;

	public List<int> s_phantom_fetter_list;

	public int i_main_page;

	public int i_sub_page;

	public override string event_id { get; set; } = "102700";

	public RoleStateRecord(int roleId)
	{
		i_role_id = roleId;
	}
}
