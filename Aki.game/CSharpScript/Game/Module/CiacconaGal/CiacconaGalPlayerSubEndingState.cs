namespace CSharpScript.Game.Module.CiacconaGal;

internal class CiacconaGalPlayerSubEndingState : BaseCiacconaGalPlayerState
{
	public CiacconaGalPlayerSubEndingState(CiacconaGalPlayer owner, ECiacconaGalPlayerState state, StateMachine<CiacconaGalPlayer, ECiacconaGalPlayerState>? stateMachine)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(ECiacconaGalPlayerState? lastState)
	{
		base.OnEnter(lastState);
		CiacconaGalModel.Instance.IsCurStepDataListDirty = true;
	}
}
