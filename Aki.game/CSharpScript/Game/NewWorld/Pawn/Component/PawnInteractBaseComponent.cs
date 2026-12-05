using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Pawn.Component;

public class PawnInteractBaseComponent : EntityComponent
{
	public virtual AActor? OwnerActor => null;

	public virtual bool InteractPawn(int optionInstanceId = -1, CommonInteractOption? autoOption = null)
	{
		return true;
	}

	public virtual void CloseInteract(string? reason = null)
	{
	}

	public virtual void ForceUpdate()
	{
	}

	public virtual bool IsPawnInteractive()
	{
		return false;
	}
}
