using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

public abstract class PlayerManifestAbilityBase : LevelEntityAbilityBase
{
	protected ConsciousnessManifestComponent? Component;

	protected PlayerManifestAbilityBase(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override bool OnAddAbility(Entity entity)
	{
		Component = entity.GetComponent<ConsciousnessManifestComponent>();
		return Component != null;
	}

	public override void OnDestroy(Entity entity)
	{
		Component = null;
	}
}
