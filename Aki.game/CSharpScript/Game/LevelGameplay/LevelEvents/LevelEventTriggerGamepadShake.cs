using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Module.Gamepad;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventTriggerGamepadShake(int id) : LevelEventBase(id)
{
	private readonly StopGamepadShakeImpl StopGamepadShake = new StopGamepadShakeImpl();

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		TriggerGamepadShake val = (TriggerGamepadShake)(object)((inParams is TriggerGamepadShake) ? inParams : null);
		if (val == null || StringUtils.IsBlank(val.KuroForceFeedbackEffect))
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "执行行为LevelEventTriggerGamepadShake失败，参数错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GamepadController.Instance.TriggerGamepadShakeEvent(new IGamepadShakeOptions
		{
			KuroForceFeedbackEffect = val.KuroForceFeedbackEffect,
			GamepadShakeConfig = val.GamepadShakeConfig
		}, StopGamepadShake);
	}

	protected override void OnUpdateGuarantee()
	{
		GuaranteeActionInfo p = new GuaranteeActionInfo
		{
			Name = EGuaranteeAction.StopGamepadShake,
			Params = (ActionParams?)(object)StopGamepadShake
		};
		EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.AddGuaranteeAction, Type, BaseContext, p, null);
	}
}
