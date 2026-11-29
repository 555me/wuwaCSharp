using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Utils;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventRestorePlayerCameraAdjustment : LevelEventBase
{
	private RestorePlayerCameraAdjustment? Params;

	public LevelEventRestorePlayerCameraAdjustment(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		RestorePlayerCameraAdjustment val = (RestorePlayerCameraAdjustment)(object)((inParams is RestorePlayerCameraAdjustment) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		Params = val;
		string text = val.SubScreenKey ?? "";
		string text2 = (StringUtils.IsNothing(text) ? "MainCamera" : text);
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(text2);
		if (separateCameraModel == null)
		{
			Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "离开相机调整失败，因为非法的副屏相机", new ReadOnlySpan<(string, object)>(("subScreenKey", (object)text2)));
			FinishExecute(value: false);
			return;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null && ((val != null) ? val.ResetFocus : null) != null)
		{
			float fadeInTime = val.ResetFocus.FadeInTime;
			CurveBase curve = ConfigCurveUtils.CreateCurveByBaseCurve(val.ResetFocus.FadeInCurve);
			baseCharacter.GetEntityNoBlueprint().GetComponent<CharacterLockOnComponent>().ResetPitch(fadeInTime, curve, canBreakByInput: true, 0f, text2);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("subScreenParam", text);
		buffer[1] = ("subScreenKey", text2);
		instance.Info((ELogModule)10, (ELogAuthor)58, "离开相机调整", (ReadOnlySpan<(string, object)>)buffer);
		FightCameraLogicComponent? logicComponent = separateCameraModel.FightCamera.LogicComponent;
		float? fadeInTime2;
		if (val == null)
		{
			fadeInTime2 = null;
		}
		else
		{
			IResetFocusConfig resetFocus = val.ResetFocus;
			fadeInTime2 = ((resetFocus != null) ? new float?(resetFocus.FadeInTime) : ((float?)null));
		}
		logicComponent.RestoreCameraFromAdjust(fadeInTime2);
	}

	protected override void OnUpdateGuarantee()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		RestorePlayerCameraAdjustment val = new RestorePlayerCameraAdjustment();
		RestorePlayerCameraAdjustment? val2 = Params;
		val.SubScreenKey = ((val2 != null) ? val2.SubScreenKey : null) ?? "";
		RestorePlayerCameraAdjustment val3 = val;
		GuaranteeActionInfo p = new GuaranteeActionInfo
		{
			Name = EGuaranteeAction.RestorePlayerCameraAdjustment,
			Params = (ActionParams?)(object)val3
		};
		EventSystem.Instance.Emit(EEventName.RemGuaranteeAction, Type, BaseContext, p, (bool?)true);
	}
}
