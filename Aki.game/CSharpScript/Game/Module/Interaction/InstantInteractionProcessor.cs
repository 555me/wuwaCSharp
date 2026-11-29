namespace CSharpScript.Game.Module.Interaction;

public class InstantInteractionProcessor : InteractionProcessor
{
	public InstantInteractionProcessor(Entity? entity, int index)
		: base(entity, index, EInteractionType.Instant)
	{
	}

	public override void OnPress()
	{
	}

	public override void OnRelease()
	{
		TriggerComplete();
	}

	public override void OnReset()
	{
	}
}
