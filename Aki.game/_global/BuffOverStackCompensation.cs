public class BuffOverStackCompensation : BuffEffect
{
	public BuffOverStackCompensation(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}
}
