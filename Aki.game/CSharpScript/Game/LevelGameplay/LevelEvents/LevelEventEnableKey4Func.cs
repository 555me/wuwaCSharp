using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Module.BattleUi;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventEnableKey4Func : LevelEventBase
{
	private bool Enable;

	public LevelEventEnableKey4Func(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		EnableKey4Func val = (EnableKey4Func)(object)((inParams is EnableKey4Func) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Enable", val.IsEnable);
		buffer[1] = ("FuncKey", val.FuncKey);
		instance.Info((ELogModule)295, (ELogAuthor)58, "[LevelEventEnableKey4Func]", (ReadOnlySpan<(string, object)>)buffer);
		Enable = val.IsEnable;
		if ((int)val.FuncKey == 0)
		{
			BattleUiModel.Instance.SetTimeDilationSkillButtonEnable(val.IsEnable);
		}
		FinishExecute(value: true);
	}

	protected override void OnUpdateGuarantee()
	{
		GuaranteeActionInfo p = new GuaranteeActionInfo
		{
			Name = EGuaranteeAction.DisableKey4Func
		};
		if (Enable)
		{
			EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.AddGuaranteeAction, Type, BaseContext, p, null);
		}
		else
		{
			EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.RemGuaranteeAction, Type, BaseContext, p, null);
		}
	}
}
