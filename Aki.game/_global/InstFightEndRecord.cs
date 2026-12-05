public class InstFightEndRecord : PlayerCommonLogData
{
	public int i_inst_id;

	public string s_fight_roles = "";

	public string s_fight_id = "";

	public int i_result;

	public int i_reason;

	public int i_inst_use_time;

	public int i_fight_use_time;

	public long l_acc_damage;

	public long l_acc_shield_damage;

	public long l_acc_self_damage;

	public long l_acc_skill_heal;

	public long l_acc_item_heal;

	public int i_stop_times;

	public int i_damage_max;

	public int i_acc_dodge_times;

	public int i_dodge_succ_times;

	public int i_death_role_count;

	public int i_revive_times;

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

	public int i_area_index;

	public override string event_id { get; set; } = "102801";

	public InstFightEndRecord()
	{
		i_inst_id = 0;
		s_fight_roles = "";
		s_fight_id = "";
		i_result = 0;
		i_reason = 0;
		i_inst_use_time = 0;
		i_fight_use_time = 0;
		l_acc_self_damage = 0L;
		l_acc_damage = 0L;
		l_acc_shield_damage = 0L;
		l_acc_skill_heal = 0L;
		l_acc_item_heal = 0L;
		i_acc_dodge_times = 0;
		i_dodge_succ_times = 0;
		i_stop_times = 0;
		i_damage_max = 0;
		i_death_role_count = 0;
		i_revive_times = 0;
		i_counter_attack_times = 0;
		i_bullet_rebound_times = 0;
	}

	public void Clear()
	{
		i_inst_id = 0;
		s_fight_roles = "";
		s_fight_id = "";
		i_result = 0;
		i_reason = 0;
		i_inst_use_time = 0;
		i_fight_use_time = 0;
		l_acc_self_damage = 0L;
		l_acc_damage = 0L;
		l_acc_shield_damage = 0L;
		l_acc_skill_heal = 0L;
		l_acc_item_heal = 0L;
		i_acc_dodge_times = 0;
		i_dodge_succ_times = 0;
		i_stop_times = 0;
		i_damage_max = 0;
		i_death_role_count = 0;
		i_revive_times = 0;
		i_counter_attack_times = 0;
		i_bullet_rebound_times = 0;
		i_move_duration = 0.0;
		i_swim_duration = 0.0;
		i_glide_duration = 0.0;
		i_climb_duration = 0.0;
		i_behit_duration = 0.0;
		i_skill_duration = 0.0;
		i_dash_duration = 0.0;
		i_other_duration = 0.0;
		i_area_index = 0;
	}
}
