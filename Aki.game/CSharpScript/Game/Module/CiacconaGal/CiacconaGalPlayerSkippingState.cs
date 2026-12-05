namespace CSharpScript.Game.Module.CiacconaGal;

internal class CiacconaGalPlayerSkippingState : BaseCiacconaGalPlayerState
{
	public CiacconaGalPlayerSkippingState(CiacconaGalPlayer owner, ECiacconaGalPlayerState state, StateMachine<CiacconaGalPlayer, ECiacconaGalPlayerState>? stateMachine)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(ECiacconaGalPlayerState? lastState)
	{
		base.OnEnter(lastState);
		((StateBase<CiacconaGalPlayer, ECiacconaGalPlayerState>)(object)this).Owner.AnimHandler.Skip();
	}

	public override void OnClick(int? id = null)
	{
	}
}
