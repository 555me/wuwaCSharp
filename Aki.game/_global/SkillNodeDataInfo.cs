public class SkillNodeDataInfo
{
	public int SkillNodeId { get; set; }

	public bool IsActive { get; set; }

	public int SkillId { get; set; }

	public SkillNodeDataInfo(int skillNodeId, bool isActive, int skillId)
	{
		SkillNodeId = skillNodeId;
		IsActive = isActive;
		SkillId = skillId;
	}
}
