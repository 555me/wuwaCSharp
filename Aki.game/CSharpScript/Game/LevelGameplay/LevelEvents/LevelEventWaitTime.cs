using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventWaitTime : LevelEventBase
{
	private float TotalTime;

	private bool DisableInput;

	public LevelEventWaitTime(int id)
		: base(id)
	{
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		Wait val = (Wait)(object)((inParams is Wait) ? inParams : null);
		TotalTime = val.Time * 1000f;
		if (val.BanInput == true)
		{
			DisableInput = true;
			GeneralLogicTreeModel.Instance.DisableInput = true;
			InputDistributeController.Instance.RefreshInputTag();
		}
		EventSystem.Instance.Emit(EEventName.ForceReleaseInput, "LevelEventWait");
		if (TotalTime <= 0f)
		{
			if (DisableInput)
			{
				GeneralLogicTreeModel.Instance.DisableInput = false;
				InputDistributeController.Instance.RefreshInputTag();
				DisableInput = false;
			}
			FinishExecute(value: false);
		}
	}

	protected override void OnTick(float deltaTime)
	{
		float num = ((BaseContext != null) ? (deltaTime * (LevelGamePlayUtils.GetCustomTimeDilationByContext(BaseContext) ?? 1f)) : deltaTime);
		TotalTime -= num;
		if (TotalTime < 0f)
		{
			if (DisableInput)
			{
				GeneralLogicTreeModel.Instance.DisableInput = false;
				InputDistributeController.Instance.RefreshInputTag();
				DisableInput = false;
			}
			FinishExecute(value: true);
		}
	}

	protected override void OnReset()
	{
		DisableInput = false;
		TotalTime = 0f;
	}
}
