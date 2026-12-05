public class BeginSkillBehaviorActionParam : IBeginSkillBehaviorActionParam
{
	public Entity Entity { get; set; }

	public BaseSkillComponent SkillComponent { get; set; }

	public Skill Skill { get; set; }
}
