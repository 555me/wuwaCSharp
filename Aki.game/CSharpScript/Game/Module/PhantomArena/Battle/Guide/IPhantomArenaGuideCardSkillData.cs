using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Guide;

public interface IPhantomArenaGuideCardSkillData
{
	int CardId { get; set; }

	int? SkillId { get; set; }

	EPhantomArenaBuffEffectType? BuffType { get; set; }
}
