using System;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowQteAction : LevelFlowActionBase
{
	private int QteId;

	private bool IsQteFinished;

	private bool IsQteSuccess;

	private CommonQteContextBase? ActiveQteContext;

	private LevelFlowActionBase? SuccessSequenceAction;

	private LevelFlowActionBase? FailSequenceAction;

	public LevelFlowQteAction Init(int qteId, LevelFlowActionBase? successSequenceAction, LevelFlowActionBase? failSequenceAction)
	{
		QteId = qteId;
		SuccessSequenceAction = successSequenceAction;
		FailSequenceAction = failSequenceAction;
		return this;
	}

	protected override void OnExecute()
	{
		CommonQteContextBase? activeQteContext = ActiveQteContext;
		if (activeQteContext != null && activeQteContext.IsActive())
		{
			CommonQteController.Instance.StopQte(ActiveQteContext.HandleId);
		}
		IsQteFinished = false;
		IsQteSuccess = false;
		ActiveQteContext = CommonQteController.Instance.StartQte(QteId, OnQteSuccess, OnQteFailed, EQteSource.Level);
	}

	protected override void OnTick(float deltaTime)
	{
		if (!IsQteFinished)
		{
			return;
		}
		if (IsQteSuccess)
		{
			if (SuccessSequenceAction != null)
			{
				SuccessSequenceAction.Tick(deltaTime);
			}
		}
		else if (FailSequenceAction != null)
		{
			FailSequenceAction.Tick(deltaTime);
		}
	}

	protected override void OnComplete(bool isSuccess)
	{
		IsQteFinished = false;
		IsQteSuccess = false;
		ActiveQteContext = null;
	}

	private void OnQteSuccess(CommonQteContextBase? context)
	{
		Log.Instance.Info((ELogModule)275, (ELogAuthor)59, "Qte成功", default(ReadOnlySpan<(string, object)>));
		IsQteFinished = true;
		IsQteSuccess = true;
		ActiveQteContext = null;
		if (SuccessSequenceAction != null)
		{
			SuccessSequenceAction.BindCompleteCallBack(OnSuccessActionComplete);
			SuccessSequenceAction.Execute();
		}
		else
		{
			FinishExecute(isSuccess: true);
		}
	}

	private void OnQteFailed(CommonQteContextBase? context)
	{
		Log.Instance.Info((ELogModule)275, (ELogAuthor)59, "Qte失败", default(ReadOnlySpan<(string, object)>));
		IsQteFinished = true;
		IsQteSuccess = false;
		ActiveQteContext = null;
		if (FailSequenceAction != null)
		{
			FailSequenceAction.BindCompleteCallBack(OnFailActionComplete);
			FailSequenceAction.Execute();
		}
		else
		{
			FinishExecute(isSuccess: true);
		}
	}

	protected override void OnReset()
	{
		SuccessSequenceAction?.Reset();
		FailSequenceAction?.Reset();
	}

	private void OnSuccessActionComplete(LevelFlowActionBase section, bool isSuccess)
	{
		FinishExecute(isSuccess);
	}

	private void OnFailActionComplete(LevelFlowActionBase section, bool isSuccess)
	{
		FinishExecute(isSuccess);
	}
}
