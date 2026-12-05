using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Module.Interaction;

public abstract class InteractConfirmBoxActionBase : InteractConfirmActionBase
{
	protected override bool OnExecute(InteractSecondConfirmContext context)
	{
		CommonInteractOption? option = context.Option;
		if (((option != null) ? ((IInteractOption)option).ConfirmBox : null) == null)
		{
			return false;
		}
		ConfirmBoxDataNew confirmBoxDataNew = ConfigConfirmBoxData();
		if (confirmBoxDataNew != null)
		{
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return true;
		}
		return false;
	}

	protected override void OnCancel()
	{
		if (ConfirmBoxController.Instance.CheckIsConfirmBoxOpen())
		{
			ConfirmBoxController.Instance.CloseConfirmBoxView();
		}
		ExecuteFinish(confirmResult: false);
	}

	protected abstract ConfirmBoxDataNew? ConfigConfirmBoxData();
}
