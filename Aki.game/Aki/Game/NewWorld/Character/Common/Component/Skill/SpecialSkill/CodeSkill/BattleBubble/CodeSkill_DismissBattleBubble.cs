namespace Aki.Game.NewWorld.Character.Common.Component.Skill.SpecialSkill.CodeSkill.BattleBubble;

public class CodeSkill_DismissBattleBubble : CodeSkill_BattleBubbleBase
{
	public CodeSkill_DismissBattleBubble(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(global::Skill skill)
	{
		Entity bubbleEntity = GetBubbleEntity(skill);
		if (bubbleEntity != null)
		{
			SetBubbleEntityEnable(bubbleEntity, enable: false);
		}
		EndSelf(skill);
	}
}
