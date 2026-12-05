public class MonsterStateRecord : PlayerCommonLogData
{
	public string s_battle_id = "";

	public int i_monster_id;

	public int i_monster_level;

	public int i_kill_role_times;

	public long l_acc_damage;

	public long l_acc_shield_damage;

	public long l_acc_heal_other;

	public long l_acc_heal_self;

	public int i_monster_result = 1;

	public float f_pos_x;

	public float f_pos_y;

	public float f_pos_z;

	public double InitTime;

	public int i_acc_time;

	public int i_counter_attack_times;

	public int i_monster_score;

	public long l_acc_hardness;

	public float l_acc_rage;

	public long l_acc_rage_normal;

	public float l_acc_rage_counter;

	public long l_acc_rage_vision;

	public long l_acc_rage_other;

	public string s_pb_model_config_id = "";

	public int i_paralysis_times;

	public int i_bullet_rebound_times;

	public long l_acc_be_damaged;

	public long l_acc_part_destroy;

	public long l_acc_weakness;

	public int i_from_quest;

	public int i_from_play;

	public override string event_id { get; set; } = "102701";

	public MonsterStateRecord(int monsterId, string pbModelConfigId)
	{
		i_monster_id = monsterId;
		s_pb_model_config_id = pbModelConfigId;
	}
}
