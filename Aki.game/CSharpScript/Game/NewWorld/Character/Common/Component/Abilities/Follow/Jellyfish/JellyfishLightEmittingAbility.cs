using System;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.LevelGamePlay.Jellyfish.FollowShooter;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Processor;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Jellyfish;

public class JellyfishLightEmittingAbility : LevelEntityAbilityBase
{
	private long CueHandleId;

	public override bool NeedTickInternal => true;

	public JellyfishLightEmittingAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override void OnActivated(Entity entity)
	{
		Log.Instance.Info((ELogModule)48, (ELogAuthor)10, "水母发光能力激活", default(ReadOnlySpan<(string, object)>));
		float radius = 500f;
		long cueId = 0L;
		if (entity.GetComponent<FollowShooterComponent>()?.GetFollowProcessor() is JellyfishFollowShooterProcessor jellyfishFollowShooterProcessor)
		{
			radius = jellyfishFollowShooterProcessor.GetShineRadius();
			cueId = jellyfishFollowShooterProcessor.GetCueId();
		}
		JellyfishFollowShooterController.Instance.ActivateLight(entity, radius);
		AddLightEmiitingCue(cueId, entity);
	}

	public override void OnDeactivated(Entity entity)
	{
		Log.Instance.Info((ELogModule)48, (ELogAuthor)10, "水母发光能力失活", default(ReadOnlySpan<(string, object)>));
		JellyfishFollowShooterController.Instance.DeactivateLight(entity);
		RemoveLightEmiitingCue(entity);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		JellyfishFollowShooterController.Instance.UpdateLightLocation(entity);
	}

	public override void OnDestroy(Entity entity)
	{
		JellyfishFollowShooterController.Instance.DeactivateLight(entity);
		RemoveLightEmiitingCue(entity);
	}

	private void AddLightEmiitingCue(long cueId, Entity entity)
	{
		if (cueId > 0)
		{
			CharacterGameplayCueComponent component = entity.GetComponent<CharacterGameplayCueComponent>();
			if (component != null)
			{
				CueHandleId = component.AddCue(cueId);
			}
		}
	}

	private void RemoveLightEmiitingCue(Entity entity)
	{
		CharacterGameplayCueComponent component = entity.GetComponent<CharacterGameplayCueComponent>();
		if (component != null && CueHandleId != 0L)
		{
			component.RemoveCueByHandle(CueHandleId);
			CueHandleId = 0L;
		}
	}
}
