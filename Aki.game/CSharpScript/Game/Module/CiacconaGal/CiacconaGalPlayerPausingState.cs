namespace CSharpScript.Game.Module.CiacconaGal;

internal class CiacconaGalPlayerPausingState : BaseCiacconaGalPlayerState
{
	public CiacconaGalPlayerPausingState(CiacconaGalPlayer owner, ECiacconaGalPlayerState state, StateMachine<CiacconaGalPlayer, ECiacconaGalPlayerState>? stateMachine)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(ECiacconaGalPlayerState? lastState)
	{
		base.OnEnter(lastState);
	}

	public override void OnClick(int? id = null)
	{
		CiacconaGalStepData stepDataById = CiacconaGalModel.Instance.GetStepDataById(((StateBase<CiacconaGalPlayer, ECiacconaGalPlayerState>)(object)this).Owner.CurHandlingStepId);
		if (stepDataById != null && stepDataById.Type == ECiacconaGalStepType.Normal)
		{
			((StateBase<CiacconaGalPlayer, ECiacconaGalPlayerState>)(object)this).Owner.TryContinue(stepDataById.NextStepId);
		}
	}
}
