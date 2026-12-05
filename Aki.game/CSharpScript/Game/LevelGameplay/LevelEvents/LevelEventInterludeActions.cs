using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventInterludeActions : LevelEventBase
{
	private InterludeActions? Param;

	private GeneralContext? Context;

	public LevelEventInterludeActions(int id)
		: base(id)
	{
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			FinishExecute(value: true);
			return;
		}
		Param = (InterludeActions?)(object)((inParams is InterludeActions) ? inParams : null);
		Context = context;
		if (Param.IsFadeIn)
		{
			OnStateIn();
		}
		else
		{
			OnStateStay();
		}
	}

	private void OnStateIn()
	{
	}

	private void OnStateStay()
	{
		InterludeActions? param = Param;
		if (((param != null) ? param.InterludeActionList : null) != null && Param.InterludeActionList.Count > 0)
		{
			LevelGeneralController.Instance.ExecuteActionsNew(Param.InterludeActionList, GeneralContext.Copy(Context), OnActionsDone);
		}
		else
		{
			OnStateOut();
		}
	}

	private void OnActionsDone(ELevelEventState _)
	{
		OnStateOut();
	}

	private void OnStateOut()
	{
		InterludeActions? param = Param;
		if (param == null || !param.IsFadeOut)
		{
			FinishExecute(value: true);
		}
	}
}
