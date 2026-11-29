public interface IBeginSkillBehaviorConditionParam
{
	Entity Entity { get; set; }

	BaseSkillComponent? SkillComponent { get; set; }

	Skill? Skill { get; set; }
}
