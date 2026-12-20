using Aki.Game.NewWorld.Character.Common.Component.Skill.SpecialSkill.CodeAnimNotify.Mecha;

namespace Aki.Game.NewWorld.Character.Common.Component.Skill.SpecialSkill;

public class SpecialSkillMecha : SpecialSkillBase
{
	public SpecialSkillMecha(CharacterSpecialSkillComponent specialSkillComponent)
		: base(specialSkillComponent)
	{
	}

	public override void OnStart()
	{
		base.OnStart();
		RegisterCodeAnimNotify("MechaGoDown", new CodeAnimNotifyMechaGoDown(this));
	}
}
