public interface IBeginSkillBehaviorActionParam
{
	Entity Entity { get; set; }

	BaseSkillComponent SkillComponent { get; set; }

	Skill Skill { get; set; }
}
