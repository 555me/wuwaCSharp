using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Guide;

public class PhantomArenaGuideCardSkillData : IPhantomArenaGuideCardSkillData
{
	public int CardId { get; set; }

	public int? SkillId { get; set; }

	public EPhantomArenaBuffEffectType? BuffType { get; set; }
}
