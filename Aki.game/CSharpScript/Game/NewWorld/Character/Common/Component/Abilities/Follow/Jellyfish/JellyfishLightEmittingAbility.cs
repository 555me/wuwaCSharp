using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.LevelGamePlay.Jellyfish.FollowShooter;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Processor;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Jellyfish;

public class JellyfishLightEmittingAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : LevelEntityAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private List<long> CueHandleIdList = new List<long>();

	public override bool NeedTickInternal => true;

	public override void OnActivated(Entity entity)
	{
		Log.Instance.Info((ELogModule)48, (ELogAuthor)10, "水母发光能力激活", default(ReadOnlySpan<(string, object)>));
		float radius = 500f;
		List<long> cueIdList = new List<long>();
		if (entity.GetComponent<FollowShooterComponent>()?.GetFollowProcessor() is JellyfishFollowShooterProcessor jellyfishFollowShooterProcessor)
		{
			radius = jellyfishFollowShooterProcessor.GetShineRadius();
			cueIdList = jellyfishFollowShooterProcessor.GetCueIdList();
		}
		JellyfishFollowShooterController.Instance.ActivateLight(entity, radius);
		AddLightEmiitingCue(cueIdList, entity);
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

	private void AddLightEmiitingCue(List<long> cueIdList, Entity entity)
	{
		if (cueIdList.Count <= 0)
		{
			return;
		}
		CharacterGameplayCueComponent component = entity.GetComponent<CharacterGameplayCueComponent>();
		if (component == null)
		{
			return;
		}
		foreach (long cueId in cueIdList)
		{
			if (cueId > 0)
			{
				CueHandleIdList.Add(component.AddCue(cueId));
			}
		}
	}

	private void RemoveLightEmiitingCue(Entity entity)
	{
		CharacterGameplayCueComponent component = entity.GetComponent<CharacterGameplayCueComponent>();
		if (component == null)
		{
			return;
		}
		foreach (long cueHandleId in CueHandleIdList)
		{
			component.RemoveCueByHandle(cueHandleId);
		}
		CueHandleIdList = new List<long>();
	}
}
