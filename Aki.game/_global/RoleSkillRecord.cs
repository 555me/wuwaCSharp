using System;

public class RoleSkillRecord
{
	public long skill_id;

	public int use_count;

	public int hit_count;

	public int real_hit_count;

	public int damage;

	public int[] skill_type = Array.Empty<int>();

	public int acc_energy;

	public RoleSkillRecord(int skillId)
	{
		skill_id = skillId;
	}
}
