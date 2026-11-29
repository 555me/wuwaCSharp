using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionChangeInteractOptionText : FlowActionBase
{
	protected override void OnExecute()
	{
		int? currentInteractEntityId = InteractionModel.Instance.CurrentInteractEntityId;
		if (!currentInteractEntityId.HasValue)
		{
			return;
		}
		Entity val = EntitySystem.Instance.Get(currentInteractEntityId.Value);
		if (val == null)
		{
			return;
		}
		PawnInteractNewComponent component = val.GetComponent<PawnInteractNewComponent>();
		if (component == null)
		{
			return;
		}
		PawnInteractController interactController = component.GetInteractController();
		if (interactController != null)
		{
			CommonInteractOption currentInteractOption = interactController.CurrentInteractOption;
			if (currentInteractOption != null)
			{
				ActionParams val2 = ActionInfo.Params;
				ChangeInteractOptionText val3 = (ChangeInteractOptionText)(object)((val2 is ChangeInteractOptionText) ? val2 : null);
				((IInteractOption)currentInteractOption).TidContent = ((val3 != null) ? val3.TidContent : null);
			}
		}
	}
}
