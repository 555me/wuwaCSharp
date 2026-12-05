public class MonsterSkillRecord
{
	public long skill_id;

	public int use_count;

	public int hit_count;

	public int real_hit_count;

	public int damage;

	public int counter_attack_times;

	public int bullet_rebound_times;

	public int dodge_succ_times;

	public MonsterSkillRecord(int skillId)
	{
		skill_id = skillId;
	}
}
