using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionStopGamepadShake : GuaranteeActionBase
{
	protected override void OnExecute(ActionParams? @params)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (!(@params is IStopGamepadShake stopGamepadShake))
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)19, "执行保底行为GuaranteeActionStopGamepadShake失败，参数错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		((ABasePlayerController)Global.CharacterController).StopKuroForceFeedback(stopGamepadShake.GamepadShakeAsset, stopGamepadShake.Tag);
		UForceFeedbackComponent feedbackComponent = stopGamepadShake.FeedbackComponent;
		if (feedbackComponent != null && ((UnrealObject)feedbackComponent).IsValid())
		{
			stopGamepadShake.FeedbackComponent.Stop();
		}
		Log.Instance.Info((ELogModule)119, (ELogAuthor)88, "保底终止", default(ReadOnlySpan<(string, object)>));
	}
}
