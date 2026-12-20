using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Utils;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowRestorePlayerCameraAdjustment : LevelFlowActionBase
{
	private RestorePlayerCameraAdjustment? Params;

	private TimerHandle? TimerHandle;

	public LevelFlowRestorePlayerCameraAdjustment Init(RestorePlayerCameraAdjustment param)
	{
		Params = param;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected Obj, but got Unknown
		if (Params == null)
		{
			FinishExecute(isSuccess: false);
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null)
		{
			RestorePlayerCameraAdjustment? val = Params;
			if (((val != null) ? val.ResetFocus : null) != null)
			{
				float fadeInTime = Params.ResetFocus.FadeInTime;
				CurveBase curve = ConfigCurveUtils.CreateCurveByBaseCurve(Params.ResetFocus.FadeInCurve);
				baseCharacter.GetEntityNoBlueprint().GetComponent<CharacterLockOnComponent>().ResetPitch(fadeInTime, curve);
			}
		}
		Log.Instance.Info((ELogModule)278, (ELogAuthor)39, "离开相机调整", default(ReadOnlySpan<(string, object)>));
		RestorePlayerCameraAdjustment? val2 = Params;
		float? num;
		if (val2 == null)
		{
			num = null;
		}
		else
		{
			IResetFocusConfig resetFocus = val2.ResetFocus;
			num = ((resetFocus != null) ? new float?(resetFocus.FadeInTime) : ((float?)null));
		}
		float? num2 = num;
		CameraController.Instance.MainModel.FightCamera.LogicComponent.RestoreCameraFromAdjust(num2);
		if (num2.HasValue && num2 > 0f)
		{
			TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				FinishExecute(isSuccess: true);
			}), (float)(int)(num2.Value * 1000f), (Stat)null, (string)null, true, 1f);
		}
		else
		{
			FinishExecute(isSuccess: true);
		}
	}

	protected override void OnComplete(bool isSuccess)
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}
}
