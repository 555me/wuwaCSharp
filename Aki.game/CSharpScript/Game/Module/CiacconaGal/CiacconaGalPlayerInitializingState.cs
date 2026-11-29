namespace CSharpScript.Game.Module.CiacconaGal;

internal class CiacconaGalPlayerInitializingState : BaseCiacconaGalPlayerState
{
	public CiacconaGalPlayerInitializingState(CiacconaGalPlayer owner, ECiacconaGalPlayerState state, StateMachine<CiacconaGalPlayer, ECiacconaGalPlayerState>? stateMachine)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(ECiacconaGalPlayerState? lastState)
	{
		base.OnEnter(lastState);
		((StateBase<CiacconaGalPlayer, ECiacconaGalPlayerState>)(object)this).Owner.AnimHandler?.Stop();
	}
}
