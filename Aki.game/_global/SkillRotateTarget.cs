public class SkillRotateTarget
{
	public Vector? TargetVector;

	public string? TargetString;

	public ESkillRotateType Type;

	public void Reset()
	{
		TargetVector = null;
		TargetString = null;
		Type = ESkillRotateType.None;
	}
}
