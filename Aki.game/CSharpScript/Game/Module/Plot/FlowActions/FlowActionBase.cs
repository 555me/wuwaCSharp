using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionBase
{
	public EAction Type;

	protected ActionInfo? ActionInfo;

	public Action<bool, bool>? Callback;

	public FlowActionRunner? Runner;

	public FlowAction? Owner;

	public FlowContext? Context;

	public virtual void Execute(ActionInfo actionInfo, FlowContext context, bool isAutoFinish)
	{
		Context = context;
		ActionInfo = actionInfo;
		if (context.IsBackground)
		{
			OnBackgroundExecute();
		}
		else
		{
			OnExecute();
		}
		if (isAutoFinish)
		{
			FinishExecute(isSuccess: true);
		}
	}

	protected virtual void OnExecute()
	{
	}

	protected virtual void OnBackgroundExecute()
	{
		FinishExecute(isSuccess: true);
	}

	public void InterruptExecute()
	{
		OnInterruptExecute();
	}

	protected virtual void OnInterruptExecute()
	{
	}

	protected void RecordAction(ActionRecord? actionRecord = null)
	{
		if (Context != null)
		{
			if (actionRecord == null)
			{
				Context.RollbackRecord.Add(new ActionRecord
				{
					ActionInfo = ActionInfo
				});
			}
			else
			{
				Context.RollbackRecord.Add(actionRecord);
			}
		}
	}

	public void Rollback(ActionRecord actionRecord, FlowContext context)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		ActionInfo actionInfo = actionRecord.ActionInfo;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("name", actionInfo.Name);
		buffer[1] = ("actionId", actionInfo.ActionId);
		instance.Info((ELogModule)112, (ELogAuthor)27, "剧情行为回退", (ReadOnlySpan<(string, object)>)buffer);
		OnRollback(actionRecord, context);
	}

	protected virtual void OnRollback(ActionRecord actionInfo, FlowContext context)
	{
	}

	protected void FinishExecute(bool isSuccess, bool isContinue = true)
	{
		if (ActionInfo != null && Runner != null)
		{
			ActionInfo = null;
			Runner = null;
			Context = null;
			if (Callback != null)
			{
				Action<bool, bool>? callback = Callback;
				Callback = null;
				callback(isSuccess, isContinue);
			}
		}
	}

	public void Recycle()
	{
		Owner?.RecycleAction(this);
	}
}
