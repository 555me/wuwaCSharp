namespace CSharpScript.Game.Module.CiacconaGal;

public class BaseCiacconaGalPlayerState : StateBase<CiacconaGalPlayer, ECiacconaGalPlayerState>
{
	public BaseCiacconaGalPlayerState(CiacconaGalPlayer owner, ECiacconaGalPlayerState state, StateMachine<CiacconaGalPlayer, ECiacconaGalPlayerState>? stateMachine)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(ECiacconaGalPlayerState? lastState)
	{
		base.Owner.ClearStatePendingToSwitchByState(this);
		base.Owner.NotifyStateChange(base.State);
	}

	public virtual void OnClick(int? id = null)
	{
	}
}
