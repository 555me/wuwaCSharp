using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public sealed class ActorConsciousnessRevealPresentation(AActor? actor, bool controlCollision) : IConsciousnessRevealPresentation
{
	private bool _initialHidden;

	private bool _initialCollision;

	public void CaptureInitialState()
	{
		AActor? val = actor;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			_initialHidden = actor.bHidden;
			_initialCollision = actor.GetActorEnableCollision();
		}
	}

	public void SetVisible(bool visible)
	{
		AActor? val = actor;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			actor.SetActorHiddenInGame(!visible);
			if (controlCollision)
			{
				actor.SetActorEnableCollision(visible && _initialCollision);
			}
		}
	}

	public bool RestoreInitialState()
	{
		AActor? val = actor;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return !_initialHidden;
		}
		actor.SetActorHiddenInGame(_initialHidden);
		actor.SetActorEnableCollision(_initialCollision);
		return !_initialHidden;
	}
}
