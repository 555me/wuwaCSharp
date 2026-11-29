using System;
using AkiClient.Game.Aki.Data.Qte;
using UnrealEngine;

public class CommonQteDragContext : CommonQteContextBase
{
	private float Length;

	private float Angle;

	private float Direction;

	private float ToleranceAngle;

	private float CacheProgress;

	private bool IsHuntBulbsResponseMatched;

	public bool? PreResult;

	public bool IsCheckByRealInput;

	public double LerpSpeedInProgress = -1.0;

	private const float DEGREE_90_RAD = (float)Math.PI / 2f;

	private const float DEGREE_270_RAD = -(float)Math.PI / 2f;

	private const float SUISUI_LEFT_PROGRESS = 0f;

	private const float SUISUI_CENTER_PROGRESS = 0.5f;

	private const float SUISUI_RIGHT_PROGRESS = 1f;

	public int ProgressAudioHandle;

	public int RegressAudioHandle;

	public CommonQteDragContext()
	{
		Type = ECommonQteContextType.SingleButtonDrag;
	}

	protected override void OnSetConfig(SCommonQte config)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte_Drag dragConfig = config.BaseConfig.DragConfig;
		IsCheckByRealInput = config.BaseConfig.DragConfig.CheckByRealTimeInput;
		Direction = (float)dragConfig.Direction * ((float)Math.PI / 180f);
		ToleranceAngle = dragConfig.ToleranceAngle * ((float)Math.PI / 180f) + 1E-08f;
		float num = 0f;
		CacheProgress = 0f;
		IsHuntBulbsResponseMatched = false;
		if (dragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.右半屏拖动界面))
		{
			num = dragConfig.DragLength;
		}
		else if (IsSlideLengthViewType(TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(dragConfig.ViewType)))
		{
			num = dragConfig.SlideLength;
		}
		else if (dragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗左右滑界面))
		{
			Length = 0.5f;
			CacheProgress = 0.5f;
			num = (dragConfig.IsLeftSuccess ? dragConfig.LeftSlideLength : dragConfig.RightSlideLength);
		}
		if (num > 0f && dragConfig.LerpSpeed > 0f)
		{
			float num2 = ((dragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗左右滑界面)) ? 0.5f : 1f);
			LerpSpeedInProgress = dragConfig.LerpSpeed * num2 / num / 1000f;
		}
		else
		{
			LerpSpeedInProgress = -1.0;
		}
	}

	private bool IsSlideLengthViewType(ECommonQteViewType_Drag viewType)
	{
		if (viewType != ECommonQteViewType_Drag.全屏上拉界面 && viewType != ECommonQteViewType_Drag.全屏下拉界面 && viewType != ECommonQteViewType_Drag.穗穗右滑界面 && viewType != ECommonQteViewType_Drag.穗穗下滑界面 && viewType != ECommonQteViewType_Drag.莉莉左滑界面 && viewType != ECommonQteViewType_Drag.沙盘滑动界面)
		{
			return viewType == ECommonQteViewType_Drag.HuntBulbs缩圈方向滑动;
		}
		return true;
	}

	protected override string? OnGetAction(int? index = null)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		if (Config.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.滑动通用界面))
		{
			return "Ui右摇杆";
		}
		SCommonQteButton uIConfig = Config.BaseConfig.DragConfig.UIConfig;
		return CommonQteContextBase.GetQteActionNameByActionId((uIConfig.ActionId > 0) ? uIConfig.ActionId : TEnumAsByte<ECommonQteInputAction>.op_Implicit(uIConfig.Action), QteId);
	}

	protected override SCommonQte_Drag? OnGetUiConfig()
	{
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return Config.BaseConfig.DragConfig;
	}

	protected override SCommonQteButton? GetUiButtonConfig()
	{
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return Config.BaseConfig.DragConfig.UIConfig;
	}

	protected override void OnResponse()
	{
		if (!((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null) && IsPending())
		{
			CommonQteController.Instance.PlayExtraEffect(HandleId);
			if (AudioHandle != 0)
			{
				CommonQteController.Instance.StopQteAudio(AudioHandle);
				AudioHandle = 0;
			}
			AudioHandle = CommonQteController.Instance.PlayQteAudio(Config.AudioConfig.AudioEventResponse, UiActor);
		}
	}

	protected override void OnResponseEnd()
	{
		if (!((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null))
		{
			CommonQteController.Instance.StopExtraEffect(HandleId);
			if (AudioHandle != 0)
			{
				CommonQteController.Instance.StopQteAudio(AudioHandle);
				AudioHandle = 0;
			}
			if (IsPending())
			{
				AudioHandle = CommonQteController.Instance.PlayQteAudio(Config.AudioConfig.AudioEventResponseEnd, UiActor);
			}
		}
	}

	protected override void OnUpdateTime(float delta)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)200, (ELogAuthor)68, "Context中获取不到Config", new ReadOnlySpan<(string, object)>(("QteId", (object)QteId)));
			CommonQteController.Instance.StopCurrentQte();
			return;
		}
		PassTime += delta;
		if (Config.BaseConfig.DragConfig.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.HuntBulbs缩圈方向滑动) && IsHuntBulbsResponseMatched && CheckQteConditionAndDoSuccess())
		{
			return;
		}
		float progress = GetProgress();
		if (IsPending())
		{
			AudioSystem.Instance.SetRtpcValue("perform_qte_progress_default", GetProgress(), (Nullable)new SetRtpcValueArgs
			{
				Actor = UiActor
			});
			if (progress > CacheProgress)
			{
				if (RegressAudioHandle != 0)
				{
					CommonQteController.Instance.StopQteAudio(RegressAudioHandle);
					RegressAudioHandle = 0;
				}
				if (ProgressAudioHandle == 0 && Config.AudioConfig.AudioEventProgress != (TSoftObjectPtr<UAkAudioEvent>)null)
				{
					ProgressAudioHandle = CommonQteController.Instance.PlayQteAudio(Config.AudioConfig.AudioEventProgress, UiActor);
					CommonQteController.Instance.SeekAudio(Number.op_Implicit(progress), Config.AudioConfig.AudioEventProgress, UiActor, ProgressAudioHandle);
				}
			}
			else if (progress < CacheProgress)
			{
				if (ProgressAudioHandle != 0)
				{
					CommonQteController.Instance.StopQteAudio(ProgressAudioHandle);
					ProgressAudioHandle = 0;
				}
				if (RegressAudioHandle == 0 && Config.AudioConfig.AudioEventRegress != (TSoftObjectPtr<UAkAudioEvent>)null)
				{
					RegressAudioHandle = CommonQteController.Instance.PlayQteAudio(Config.AudioConfig.AudioEventRegress, UiActor);
					CommonQteController.Instance.SeekAudio(Number.op_Implicit(progress), Config.AudioConfig.AudioEventRegress, UiActor, RegressAudioHandle);
				}
				if (progress == 0f)
				{
					CommonQteController.Instance.PlayQteAudio(Config.AudioConfig.AudioEventReset, UiActor);
				}
			}
		}
		CacheProgress = progress;
		if (!IsPermanent && PassTime > Duration)
		{
			QteFail();
		}
	}

	public override bool CheckQteConditionMatch()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Config?.BaseConfig.DragConfig.ViewType;
		TEnumAsByte<ECommonQteViewType_Drag> val2 = TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.HuntBulbs缩圈方向滑动);
		if (val.HasValue && val.GetValueOrDefault() == val2)
		{
			return IsHuntBulbsResponseMatched;
		}
		if (PreResult != true)
		{
			return CheckDragComplete(Length, Angle);
		}
		return true;
	}

	private bool IsHuntBulbsResponseInWindow()
	{
		SCommonQte_Drag dragConfig = Config.BaseConfig.DragConfig;
		if (Duration <= 0f)
		{
			return true;
		}
		return 1f - PassTime / Duration > dragConfig.FailRange;
	}

	public void SetPreResult(bool isSuccess)
	{
		PreResult = isSuccess;
	}

	protected override void OnQteSuccess()
	{
		StopQteAudio();
	}

	protected override void OnQteFail()
	{
		StopQteAudio();
	}

	public void StopMoveAudioAndSyncProgress()
	{
		StopQteAudio();
		CacheProgress = GetProgress();
	}

	protected void StopQteAudio()
	{
		if (ProgressAudioHandle != 0)
		{
			CommonQteController.Instance.StopQteAudio(ProgressAudioHandle, Config.AudioConfig.AudioEventProgressFadeOutTime);
			ProgressAudioHandle = 0;
		}
		if (RegressAudioHandle != 0)
		{
			CommonQteController.Instance.StopQteAudio(RegressAudioHandle, Config.AudioConfig.AudioEventRegressFadeOutTime);
			RegressAudioHandle = 0;
		}
	}

	public bool CheckDragComplete(float length, float angle)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte_Drag sCommonQte_Drag = Config?.BaseConfig.DragConfig;
		if ((UnrealScriptStructProxy)(object)sCommonQte_Drag == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.HuntBulbs缩圈方向滑动))
		{
			if (length >= sCommonQte_Drag.SlideLength)
			{
				return true;
			}
		}
		else if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.沙盘滑动界面))
		{
			if (length >= sCommonQte_Drag.SlideLength)
			{
				return true;
			}
		}
		else if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.滑动通用界面))
		{
			if (length >= sCommonQte_Drag.SlideLength && GetAngleDifference(angle, Direction) <= ToleranceAngle)
			{
				return true;
			}
		}
		else if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.全屏上拉界面))
		{
			if (length >= sCommonQte_Drag.SlideLength && Math.Abs(angle - (float)Math.PI / 2f) <= ToleranceAngle)
			{
				return true;
			}
		}
		else if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.全屏下拉界面) || sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗下滑界面))
		{
			if (length >= sCommonQte_Drag.SlideLength && Math.Abs(angle - -(float)Math.PI / 2f) <= ToleranceAngle)
			{
				return true;
			}
		}
		else if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗右滑界面))
		{
			if (length >= sCommonQte_Drag.SlideLength && Math.Abs(angle) <= ToleranceAngle)
			{
				return true;
			}
		}
		else if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.莉莉左滑界面))
		{
			if (length >= sCommonQte_Drag.SlideLength && GetAngleDifference(angle, (float)Math.PI) <= ToleranceAngle)
			{
				return true;
			}
		}
		else if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.罗盘旋转界面))
		{
			if (Math.Abs(angle - (float)Math.PI / 2f) <= ToleranceAngle)
			{
				return true;
			}
		}
		else if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.右半屏拖动界面))
		{
			if (length >= 1f)
			{
				return true;
			}
		}
		else if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗左右滑界面))
		{
			if (sCommonQte_Drag.IsLeftSuccess)
			{
				if (sCommonQte_Drag.LeftSlideLength > 0f)
				{
					return length <= 0f;
				}
				return false;
			}
			if (sCommonQte_Drag.RightSlideLength > 0f)
			{
				return length >= 1f;
			}
			return false;
		}
		return false;
	}

	private static float GetAngleDifference(float angleA, float angleB)
	{
		float num = angleA - angleB;
		return Math.Abs((float)Math.Atan2(Math.Sin(num), Math.Cos(num)));
	}

	public bool CheckDragFail(float progress)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte_Drag sCommonQte_Drag = Config?.BaseConfig.DragConfig;
		if ((UnrealScriptStructProxy)(object)sCommonQte_Drag == (UnrealScriptStructProxy)null || sCommonQte_Drag.ViewType != TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗左右滑界面))
		{
			return false;
		}
		if (sCommonQte_Drag.IsLeftSuccess)
		{
			if (sCommonQte_Drag.RightSlideLength > 0f)
			{
				return progress >= 1f;
			}
			return false;
		}
		if (sCommonQte_Drag.LeftSlideLength > 0f)
		{
			return progress <= 0f;
		}
		return false;
	}

	public float GetSequenceResultProgress(bool isSuccess)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte_Drag sCommonQte_Drag = Config?.BaseConfig.DragConfig;
		if ((UnrealScriptStructProxy)(object)sCommonQte_Drag != (UnrealScriptStructProxy)null && sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗左右滑界面))
		{
			if (!(isSuccess ? sCommonQte_Drag.IsLeftSuccess : (!sCommonQte_Drag.IsLeftSuccess)))
			{
				return 1f;
			}
			return 0f;
		}
		return 1f;
	}

	public double GetSequenceResultLerpSpeedInProgress(bool isSuccess)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte_Drag sCommonQte_Drag = Config?.BaseConfig.DragConfig;
		if ((UnrealScriptStructProxy)(object)sCommonQte_Drag == (UnrealScriptStructProxy)null || sCommonQte_Drag.ViewType != TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗左右滑界面))
		{
			return LerpSpeedInProgress;
		}
		float num = ((isSuccess ? sCommonQte_Drag.IsLeftSuccess : (!sCommonQte_Drag.IsLeftSuccess)) ? sCommonQte_Drag.LeftSlideLength : sCommonQte_Drag.RightSlideLength);
		if (num > 0f && sCommonQte_Drag.LerpSpeed > 0f)
		{
			return sCommonQte_Drag.LerpSpeed * 0.5f / num / 1000f;
		}
		return -1.0;
	}

	public override float GetProgress()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte_Drag sCommonQte_Drag = Config?.BaseConfig.DragConfig;
		if ((UnrealScriptStructProxy)(object)sCommonQte_Drag == (UnrealScriptStructProxy)null)
		{
			return 0f;
		}
		if (IsSlideLengthViewType(TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(sCommonQte_Drag.ViewType)))
		{
			return Length / sCommonQte_Drag.SlideLength;
		}
		if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.罗盘旋转界面))
		{
			return Angle / ((float)Math.PI / 2f);
		}
		if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.右半屏拖动界面))
		{
			return Length;
		}
		if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗左右滑界面))
		{
			return Length;
		}
		return 0f;
	}

	public void SetDraggingInfo(float length, float angle)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Length = length;
		Angle = angle;
		Nullable val = Config?.BaseConfig.DragConfig.ViewType;
		TEnumAsByte<ECommonQteViewType_Drag> val2 = TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.HuntBulbs缩圈方向滑动);
		if (val.HasValue && val.GetValueOrDefault() == val2)
		{
			if (!IsResponsible())
			{
				return;
			}
			if (!IsHuntBulbsResponseMatched && (PreResult == true || CheckDragComplete(length, angle)))
			{
				if (!IsHuntBulbsResponseInWindow())
				{
					QteFail();
					return;
				}
				IsHuntBulbsResponseMatched = true;
			}
		}
		CheckQteConditionAndDoSuccess();
	}

	public override bool IsAttachToActor()
	{
		return Config?.BaseConfig.DragConfig.IsAttachToActor ?? false;
	}

	public override SCommonQte_Attach? GetAttachConfig()
	{
		return Config?.BaseConfig.DragConfig.AttachConfig;
	}
}
