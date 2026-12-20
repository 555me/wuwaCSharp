public interface IBeginSkillBehaviorActionParam : ISkillBehaviorTransformParam
{
	new Entity Entity { get; set; }

	new BaseSkillComponent SkillComponent { get; set; }

	new Skill Skill { get; set; }
}
