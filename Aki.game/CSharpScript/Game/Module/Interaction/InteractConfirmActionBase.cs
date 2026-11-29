using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Module.Interaction;

public abstract class InteractConfirmActionBase
{
	protected InteractSecondConfirmContext? Context;

	public bool Execute(InteractSecondConfirmContext context)
	{
		Context = context;
		return OnExecute(context);
	}

	public void Cancel()
	{
		OnCancel();
		Clear();
	}

	public void Clear()
	{
		Context = null;
		OnClear();
	}

	protected virtual bool OnExecute(InteractSecondConfirmContext context)
	{
		return true;
	}

	protected virtual void OnCancel()
	{
	}

	protected virtual void OnClear()
	{
	}

	protected void ExecuteFinish(bool confirmResult)
	{
		if (Context != null)
		{
			if (Context.ConfirmCallback != null)
			{
				Context.ConfirmCallback(Context.Handle, confirmResult, Context.Option);
			}
			Clear();
		}
	}
}
