using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowDeadEyeMode : LevelFlowActionBase
{
	private DeadEyeModeParams? Params;

	public LevelFlowDeadEyeMode Init(DeadEyeModeParams params_)
	{
		Params = params_;
		return this;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnDeadEyeModeFinish, (System.Action)OnDeadEyeModeFinish);
	}

	protected override void OnExecute()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (Params == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "执行行为LevelFlowDeadEyeMode失败，参数错误", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
		}
		else
		{
			DeadEyeModeController.Instance.EnterDeadEyeModeWithoutEntity(Params);
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnDeadEyeModeFinish, (System.Action)OnDeadEyeModeFinish);
	}

	private void OnDeadEyeModeFinish()
	{
		FinishExecute(isSuccess: true);
	}
}
