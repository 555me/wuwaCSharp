using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;

namespace CSharpScript.Game.Module.CiacconaGal;

internal class CiacconaGalPlayerChoosingState : BaseCiacconaGalPlayerState
{
	public CiacconaGalPlayerChoosingState(CiacconaGalPlayer owner, ECiacconaGalPlayerState state, StateMachine<CiacconaGalPlayer, ECiacconaGalPlayerState>? stateMachine)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(ECiacconaGalPlayerState? lastState)
	{
		base.OnEnter(lastState);
		CiacconaGalModel.Instance.IsCurStepDataListDirty = true;
	}

	public override void OnClick(int? choiceId = null)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (!choiceId.HasValue)
		{
			return;
		}
		CiacconaGalChoiceData choiceDataById = CiacconaGalModel.Instance.GetChoiceDataById(choiceId.Value);
		if (choiceDataById == null)
		{
			return;
		}
		CiacconaGalStepData stepDataById = CiacconaGalModel.Instance.GetStepDataById(((StateBase<CiacconaGalPlayer, ECiacconaGalPlayerState>)(object)this).Owner.CurHandlingStepId);
		int toStepId = ((choiceDataById.ToStepId == 0) ? stepDataById.NextStepId : choiceDataById.ToStepId);
		int id = CiacconaGalModel.Instance.ActivityData.Id;
		int curHandlingChapterId = ((StateBase<CiacconaGalPlayer, ECiacconaGalPlayerState>)(object)this).Owner.CurHandlingChapterId;
		int inspirationCount = CiacconaGalModel.Instance.ActivityData.InspirationCount;
		int requiredInspiration = choiceDataById.RequiredInspiration;
		switch (choiceDataById.State)
		{
		case ECiacconaGalStepState.Normal:
			stepDataById.ChosenId = choiceId.Value;
			((StateBase<CiacconaGalPlayer, ECiacconaGalPlayerState>)(object)this).Owner.TryContinue(toStepId);
			break;
		case ECiacconaGalStepState.LockingByInspiration:
			if (inspirationCount >= requiredInspiration)
			{
				CiacconaGalController.Instance.RequestUnlockChoice(id, curHandlingChapterId, choiceId.Value);
			}
			else
			{
				GenericPromptController.Instance.ShowPromptByCode("InspirationNotEnough");
			}
			break;
		case ECiacconaGalStepState.LockingByCondition:
			GenericPromptController.Instance.ShowPromptByCode("RequireConditionToUnlock");
			break;
		case ECiacconaGalStepState.Chosen:
			EventSystem.Instance.Emit(EEventName.OnCiacconaAvgReChoose, stepDataById, choiceDataById);
			break;
		}
	}
}
