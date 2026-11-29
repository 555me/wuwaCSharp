namespace CSharpScript.Game.Module.CiacconaGal;

internal class CiacconaGalPlayerPlayingState : BaseCiacconaGalPlayerState
{
	public CiacconaGalPlayerPlayingState(CiacconaGalPlayer owner, ECiacconaGalPlayerState state, StateMachine<CiacconaGalPlayer, ECiacconaGalPlayerState>? stateMachine)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(ECiacconaGalPlayerState? lastState)
	{
		base.OnEnter(lastState);
	}

	public override void OnClick(int? id = null)
	{
		((StateBase<CiacconaGalPlayer, ECiacconaGalPlayerState>)(object)this).Owner.TrySwitchToState(ECiacconaGalPlayerState.Skipping);
	}
}
