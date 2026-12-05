using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract.Point.Context;

public class ActorBinding
{
	public readonly AActor Actor;

	public ActorBinding(AActor Actor)
	{
		this.Actor = Actor;
	}

	public bool IsValid()
	{
		return ((UnrealObject)Actor).IsValid();
	}
}
