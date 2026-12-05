using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Teleport;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowWaitTeleportEnd : LevelFlowActionBase
{
	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
	}

	protected override void OnExecute()
	{
		if (LevelFlowModel.Instance.IsEnd)
		{
			FinishExecute(isSuccess: true);
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
	}

	private void OnTeleportComplete(TeleportContext? context)
	{
		FinishExecute(isSuccess: true);
	}
}
