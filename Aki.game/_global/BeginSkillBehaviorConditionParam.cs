public class BeginSkillBehaviorConditionParam : IBeginSkillBehaviorConditionParam
{
	public Entity Entity { get; set; }

	public BaseSkillComponent? SkillComponent { get; set; }

	public Skill? Skill { get; set; }
}
