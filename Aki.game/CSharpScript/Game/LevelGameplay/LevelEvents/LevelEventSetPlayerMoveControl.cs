using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay.Guarantee;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetPlayerMoveControl : LevelEventBase
{
	private bool AllEnabled;

	public LevelEventSetPlayerMoveControl(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams != null)
		{
			SetPlayerMoveControl val = (SetPlayerMoveControl)(object)((inParams is SetPlayerMoveControl) ? inParams : null);
			AllEnabled = val.Forward == 1 && val.Back == 1 && val.Left == 1 && val.Right == 1;
			InputController.Instance.SetMoveControlEnabled(val.Forward == 1, val.Back == 1, val.Left == 1, val.Right == 1);
		}
	}

	protected override void OnUpdateGuarantee()
	{
		GuaranteeActionInfo p = new GuaranteeActionInfo
		{
			Name = EGuaranteeAction.EnablePlayerMoveControl
		};
		if (AllEnabled)
		{
			EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.RemGuaranteeAction, Type, BaseContext, p, null);
		}
		else
		{
			EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.AddGuaranteeAction, Type, BaseContext, p, null);
		}
	}
}
