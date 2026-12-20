public interface ISkillBehaviorTransformParam
{
	Entity Entity { get; }

	BaseSkillComponent SkillComponent { get; }

	Skill? Skill { get; }
}
