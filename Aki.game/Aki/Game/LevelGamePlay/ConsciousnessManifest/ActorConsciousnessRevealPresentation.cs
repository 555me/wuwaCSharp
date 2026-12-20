using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public sealed class ActorConsciousnessRevealPresentation(AActor? actor, bool controlCollision) : IConsciousnessRevealPresentation
{
	private bool InitialHidden;

	private bool InitialCollision;

	public void CaptureInitialState()
	{
		AActor? val = actor;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			InitialHidden = actor.bHidden;
			InitialCollision = actor.GetActorEnableCollision();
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
				actor.SetActorEnableCollision(visible && InitialCollision);
			}
		}
	}

	public bool RestoreInitialState()
	{
		AActor? val = actor;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return !InitialHidden;
		}
		actor.SetActorHiddenInGame(InitialHidden);
		actor.SetActorEnableCollision(InitialCollision);
		return !InitialHidden;
	}
}
