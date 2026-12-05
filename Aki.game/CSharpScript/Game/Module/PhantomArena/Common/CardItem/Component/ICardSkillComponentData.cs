namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public interface ICardSkillComponentData
{
	int SkillCd { get; set; }

	bool InSelect { get; set; }

	bool InFight { get; set; }
}
