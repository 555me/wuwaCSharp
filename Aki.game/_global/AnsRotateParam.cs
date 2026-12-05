internal class AnsRotateParam
{
	public EAnsRotateDetectionTypeLocal RotateDetectionType;

	public SkillRotateTarget SkillRotateTarget = new SkillRotateTarget();

	public float NowTime;

	public float TotalDurationReciprocal;

	public AnsRotateParam(float total)
	{
		NowTime = 0f;
		TotalDurationReciprocal = 1f / total;
	}

	public void Update(float now, float total)
	{
		NowTime = now;
		TotalDurationReciprocal = 1f / total;
	}

	public void SetRotateTarget(Vector? target, ESkillRotateType type)
	{
		SkillRotateTarget.TargetVector = target;
		SkillRotateTarget.TargetString = null;
		SkillRotateTarget.Type = type;
	}

	public void SetRotateTarget(string? target, ESkillRotateType type)
	{
		SkillRotateTarget.TargetString = target;
		SkillRotateTarget.TargetVector = null;
		SkillRotateTarget.Type = type;
	}
}
