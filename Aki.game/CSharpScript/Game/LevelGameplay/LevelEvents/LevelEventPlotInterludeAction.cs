using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventPlotInterludeAction : LevelEventBase
{
	private ActionPlotInterludeAction? Param;

	private GeneralContext? Context;

	private Nullable Color;

	private APlayerCameraManager? CameraManager;

	public LevelEventPlotInterludeAction(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		if (inParams == null)
		{
			FinishExecute(value: false);
			return;
		}
		Param = inParams as ActionPlotInterludeAction;
		Context = context;
		Color = new FLinearColor(0f, 0f, 0f, 1f);
		CameraManager = Global.CharacterCameraManager;
		if (!ObjectUtils.IsValid((UObject)(object)CameraManager))
		{
			FinishExecute(value: false);
			return;
		}
		CameraManager.StartCameraFade(0f, 1f, Param.FadeInTime, Color.Value, false, true, (ECameraFadeMode)0);
		TimerSystem.Instance.Delay((TTimerAction)OnFadeInEnded, Param.FadeInTime * 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void OnFadeInEnded(float _)
	{
		LevelGeneralController.Instance.ExecuteActionsNew(Param.ActionList, GeneralContext.Copy(Context), (ELevelEventState eLevelEventState) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected Obj, but got Unknown
			TimerSystem.Instance.Delay((TTimerAction)OnActionDone, 2000f, (Stat)null, (string)null, true, 1f);
		});
	}

	private void OnActionDone(float _)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		if (!ObjectUtils.IsValid((UObject)(object)CameraManager))
		{
			FinishExecute(value: false);
			return;
		}
		CameraManager.StartCameraFade(1f, 0f, Param.FadeOutTime, Color.Value, false, false, (ECameraFadeMode)0);
		TimerSystem.Instance.Delay((TTimerAction)OnInterludeEnded, Param.FadeOutTime, (Stat)null, (string)null, true, 1f);
	}

	private void OnInterludeEnded(float _)
	{
		FinishExecute(value: true);
	}

	protected override void OnReset()
	{
		Param = null;
		Context = null;
		Color = null;
		CameraManager = null;
	}
}
