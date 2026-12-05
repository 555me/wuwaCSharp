namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.ExtraEffect;

public class AbnormalFire : BuffEffect
{
	public AbnormalFire(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	public override object? OnExecute(params object[] args)
	{
		return null;
	}

	public override void OnPeriodCallback()
	{
	}
}
