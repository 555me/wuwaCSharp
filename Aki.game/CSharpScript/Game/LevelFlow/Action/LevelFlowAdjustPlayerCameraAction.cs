using System;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Render;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowAdjustPlayerCameraAction : LevelFlowActionBase
{
	private CameraConfig? HookConfig;

	private AdjustPlayerCamera? Param;

	private const float IMMEDIATELY_FADE_CAMERA_TIME = 0.1f;

	private static readonly int noAimGameplayTag = GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.禁止瞄准模式"];

	public LevelFlowAdjustPlayerCameraAction Init(AdjustPlayerCamera param)
	{
		Param = param;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected I4, but got Unknown
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		if (Param == null)
		{
			FinishExecute(isSuccess: false);
			return;
		}
		AdjustPlayerCamera params_ = Param;
		if (!UpdateCameraHookConfig(params_))
		{
			FinishExecute(isSuccess: false);
			return;
		}
		bool flag = false;
		EAdjustPlayerCamera type = params_.Option.Type;
		switch ((int)type)
		{
		case 1:
		{
			EnableHookConfig(params_, noAimGameplayTag);
			IAdjustPlayerCameraType option5 = params_.Option;
			IAdjustHorizontalCamera val4 = (IAdjustHorizontalCamera)(object)((option5 is IAdjustHorizontalCamera) ? option5 : null);
			CameraController.Instance.MainModel.FightCamera.LogicComponent.ApplyCameraSpline((val4 != null) ? val4.SplineEntityId : 0, (val4 != null) ? val4.YawAngle : 0f, (val4 != null) ? val4.PitchAngle : 0f, params_.Option.FadeInTime, false, 0f);
			if (((val4 != null) ? val4.DepthOfField : null) != null)
			{
				CameraController.Instance.MainModel.FightCamera.LogicComponent.ApplyDepthOfField(val4.DepthOfField.Fstop, val4.DepthOfField.Distance, val4.DepthOfField.BlurAmount, val4.DepthOfField.BlurRadius);
			}
			else
			{
				CameraController.Instance.MainModel.FightCamera.LogicComponent.ExitDepthOfField();
			}
			CameraController.Instance.MainModel.SequenceCamera.PlayerComponent.SetPlayCameraSequenceEnabled(enabled: false);
			RenderUtil.CloseVelocityScreenSizeCull();
			break;
		}
		case 2:
		{
			EnableHookConfig(params_, noAimGameplayTag);
			IAdjustPlayerCameraType option3 = params_.Option;
			IAdjustDialogCamera val2 = (IAdjustDialogCamera)(object)((option3 is IAdjustDialogCamera) ? option3 : null);
			float? num = ((val2 != null) ? new float?(val2.PitchAngle) : ((float?)null));
			if (num.HasValue)
			{
				num = 0f - num;
			}
			float? num2 = ((val2 != null) ? new float?(val2.YawAngle) : ((float?)null));
			if (num2.HasValue)
			{
				num2 += 180f;
			}
			float value = HookConfig.DefaultConfig[EFightCameraDefault.基础臂长];
			CameraController.Instance.MainModel.FightCamera.LogicComponent.AdjustDialogueCamera((val2 != null) ? val2.CenterPos : null, num.GetValueOrDefault(), num2.GetValueOrDefault(), value);
			break;
		}
		case 3:
		{
			EnableHookConfig(params_, noAimGameplayTag);
			IAdjustPlayerCameraType option6 = params_.Option;
			IAdjustFixedCamera val5 = (IAdjustFixedCamera)(object)((option6 is IAdjustFixedCamera) ? option6 : null);
			Vector val6 = Vector.Create();
			Rotator val7 = Rotator.Create();
			val6.Set((double)((val5 != null) ? val5.CenterPos.X : ((float?)null)).GetValueOrDefault(), (double)((val5 != null) ? val5.CenterPos.Y : ((float?)null)).GetValueOrDefault(), (double)((val5 != null) ? val5.CenterPos.Z : ((float?)null)).GetValueOrDefault());
			val7.Set(((val5 != null) ? val5.CenterRot.Y : ((float?)null)).GetValueOrDefault(), ((val5 != null) ? val5.CenterRot.Z : ((float?)null)).GetValueOrDefault(), ((val5 != null) ? val5.CenterRot.X : ((float?)null)).GetValueOrDefault());
			SceneCameraPlayerComponent? playerComponent = CameraController.Instance.MainModel.SceneCamera.PlayerComponent;
			float fov = params_.Option.Fov;
			float fadeInTime2 = params_.Option.FadeInTime;
			float fadeOutTime2 = params_.Option.FadeOutTime;
			Nullable val8;
			if (val5 == null)
			{
				val8 = null;
			}
			else
			{
				IBlendFunction blendIn = val5.BlendIn;
				val8 = ((blendIn != null) ? new Nullable(blendIn.Type) : ((Nullable)null));
			}
			Nullable val9 = val8;
			Nullable blendInFunc = (EViewTargetBlendFunction)val9.Value;
			IBlendFunction blendIn2 = val5.BlendIn;
			float? blendInExp = ((blendIn2 != null) ? new float?(blendIn2.BlendExp) : ((float?)null)).GetValueOrDefault();
			IBlendFunction blendOut = val5.BlendOut;
			Nullable blendOutFunc = (EViewTargetBlendFunction)((blendOut != null) ? new Nullable(blendOut.Type) : ((Nullable)null)).Value;
			IBlendFunction blendOut2 = val5.BlendOut;
			playerComponent.EnterFixSceneSubCamera(val6, val7, fov, fadeInTime2, fadeOutTime2, ESceneSubCameraType.Fix, null, blendInFunc, blendInExp, blendOutFunc, ((blendOut2 != null) ? new float?(blendOut2.BlendExp) : ((float?)null)).GetValueOrDefault(), false, null, false);
			if (val5 != null && val5.HidePlayer == true)
			{
				CameraController.Instance.MainModel.SetHidePlayer(v: true, useDither: true);
			}
			break;
		}
		case 0:
		{
			IAdjustPlayerCameraType option2 = params_.Option;
			IAdjustBasicCamera val = (IAdjustBasicCamera)(object)((option2 is IAdjustBasicCamera) ? option2 : null);
			if (val != null && val.IsSynchronous == true)
			{
				flag = true;
				EventSystem.Instance.Add(EEventName.AdjustCameraSync, (Delegate)new Action<string>(CameraMoveFinished));
			}
			EnableHookConfig(params_);
			if (!string.IsNullOrEmpty((val != null) ? val.SightUi : null))
			{
				EventSystem.Instance.Emit<bool, ECameraAimVisibleReason, string, string>(EEventName.SetCameraAimVisible, p1: true, ECameraAimVisibleReason.Default, val.SightUi, null);
			}
			break;
		}
		case 4:
		{
			IAdjustPlayerCameraType option4 = params_.Option;
			IAdjustAxisLockCamera val3 = (IAdjustAxisLockCamera)(object)((option4 is IAdjustAxisLockCamera) ? option4 : null);
			float valueOrDefault = ((val3 != null) ? val3.AxisRotate.Y : ((float?)null)).GetValueOrDefault();
			float valueOrDefault2 = ((val3 != null) ? val3.AxisRotate.Z : ((float?)null)).GetValueOrDefault();
			HookConfig.DefaultConfig[EFightCameraDefault.Pitch限制Min] = valueOrDefault;
			HookConfig.DefaultConfig[EFightCameraDefault.Pitch限制Max] = valueOrDefault;
			HookConfig.DefaultConfig[EFightCameraDefault.WorldYaw限制Min] = valueOrDefault2;
			HookConfig.DefaultConfig[EFightCameraDefault.WorldYaw限制Max] = valueOrDefault2;
			if (((val3 != null) ? val3.ScreenConfig : null) == null)
			{
				EnableHookConfig(params_, noAimGameplayTag);
				if (val3 != null && val3.HidePlayer == true)
				{
					CameraController.Instance.MainModel.SetHidePlayer(v: true, useDither: true);
				}
				break;
			}
			if (Math.Abs(CameraController.Instance.MainModel.CameraRotator.Pitch - valueOrDefault) <= val3.ScreenConfig.TriggerAngle && Math.Abs(CameraController.Instance.MainModel.CameraRotator.Yaw - valueOrDefault2) <= val3.ScreenConfig.TriggerAngle)
			{
				EnableHookConfig(params_, noAimGameplayTag);
				if (val3 != null && val3.HidePlayer == true)
				{
					CameraController.Instance.MainModel.SetHidePlayer(v: true, useDither: true);
				}
				break;
			}
			float fadeInTime = val3.ScreenConfig.FadeInTime;
			float fadeOutTime = val3.ScreenConfig.FadeOutTime;
			bool hidePlayer = val3.HidePlayer == true;
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "LevelFlowAdjustPlayerCameraAction_AxisLock", () =>
			{
				HookConfig.FadeInTime = 0.1f;
				EnableHookConfig(params_, noAimGameplayTag);
				if (hidePlayer)
				{
					CameraController.Instance.MainModel.SetHidePlayer(v: true, useDither: true);
				}
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "LevelFlowAdjustPlayerCameraAction_AxisLock", null, fadeOutTime);
			}, fadeInTime);
			break;
		}
		case 5:
		{
			IAdjustPlayerCameraType option = params_.Option;
			IAdjustPlayerCameraType obj = ((option is IAdjustFirstPersonCamera) ? option : null);
			EnableHookConfig(params_, noAimGameplayTag);
			CameraController.Instance.SetHideHeadEnable(enable: true, EHideHeadEnum.LevelEvent);
			if (obj != null && ((IAdjustFirstPersonCamera)obj).HidePlayer == true)
			{
				CameraController.Instance.MainModel.SetHidePlayer(v: true);
			}
			break;
		}
		}
		if (!flag)
		{
			CameraMoveFinished("MainCamera");
		}
	}

	private bool UpdateCameraHookConfig(AdjustPlayerCamera @params)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Invalid comparison between Unknown and I4
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Invalid comparison between Unknown and I4
		CameraConfigController cameraConfigController = CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraConfigController;
		if (cameraConfigController == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)39, "CameraConfigController不存在", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		EAdjustPlayerCamera type = @params.Option.Type;
		CameraConfig cameraConfigByTag = cameraConfigController.GetCameraConfigByTag(GameplayTagUtils.GetTagIdByName(EAdjustPlayerCameraExtensions.ToEnumString(type)));
		if (cameraConfigByTag == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)39, "没有找到对应Tag的镜头配置", new ReadOnlySpan<(string, object)>(("tag", (object)type)));
			return false;
		}
		HookConfig = cameraConfigByTag;
		cameraConfigByTag.Priority = @params.Option.Priority;
		cameraConfigByTag.FadeInTime = @params.Option.FadeInTime;
		cameraConfigByTag.FadeOutTime = @params.Option.FadeOutTime;
		if (@params.Option.FadeInCurve != null)
		{
			cameraConfigByTag.FadeInCurve = ConfigCurveUtils.CreateCurveByBaseCurve(@params.Option.FadeInCurve);
		}
		else
		{
			cameraConfigByTag.FadeInCurve = CurveUtils.CreateCurve(ECurveType.Linear);
		}
		if (@params.Option.FadeOutCurve != null)
		{
			cameraConfigByTag.FadeOutCurve = ConfigCurveUtils.CreateCurveByBaseCurve(@params.Option.FadeOutCurve);
		}
		else
		{
			cameraConfigByTag.FadeOutCurve = CurveUtils.CreateCurve(ECurveType.Linear);
		}
		IAdjustPlayerCameraType option = @params.Option;
		if (option != null)
		{
			_ = option.ArmLength;
			if (true && @params.Option.ArmLength != 0f)
			{
				cameraConfigByTag.DefaultConfig[EFightCameraDefault.基础臂长] = @params.Option.ArmLength;
				goto IL_0181;
			}
		}
		cameraConfigByTag.DefaultConfig.Remove(EFightCameraDefault.基础臂长);
		goto IL_0181;
		IL_0181:
		IAdjustPlayerCameraType option2 = @params.Option;
		if (option2 != null)
		{
			_ = option2.MinumArmLength;
			if (true && @params.Option.MinumArmLength != 0f)
			{
				cameraConfigByTag.DefaultConfig[EFightCameraDefault.最小臂长] = @params.Option.MinumArmLength;
				goto IL_01cf;
			}
		}
		cameraConfigByTag.DefaultConfig.Remove(EFightCameraDefault.最小臂长);
		goto IL_01cf;
		IL_03f7:
		IAdjustPlayerCameraType option3 = @params.Option;
		if (option3 == null || !option3.IsDisableResetFocus.HasValue)
		{
			cameraConfigByTag.DefaultConfig.Remove(EFightCameraDefault.禁用重置视角);
		}
		else
		{
			cameraConfigByTag.DefaultConfig[EFightCameraDefault.禁用重置视角] = (@params.Option.IsDisableResetFocus.Value ? 1 : 0);
		}
		IAdjustPlayerCameraType option4 = @params.Option;
		if (option4 == null || (int)option4.Type != 0)
		{
			IAdjustPlayerCameraType option5 = @params.Option;
			if (option5 == null || (int)option5.Type != 5)
			{
				goto IL_0599;
			}
		}
		if (@params.Option.YawLimitMax.HasValue)
		{
			cameraConfigByTag.DefaultConfig[EFightCameraDefault.Yaw限制Max] = @params.Option.YawLimitMax.Value;
		}
		else
		{
			cameraConfigByTag.DefaultConfig.Remove(EFightCameraDefault.Yaw限制Max);
		}
		if (@params.Option.YawLimitMin.HasValue)
		{
			cameraConfigByTag.DefaultConfig[EFightCameraDefault.Yaw限制Min] = @params.Option.YawLimitMin.Value;
		}
		else
		{
			cameraConfigByTag.DefaultConfig.Remove(EFightCameraDefault.Yaw限制Min);
		}
		if (@params.Option.PitchLimitMax.HasValue)
		{
			cameraConfigByTag.DefaultConfig[EFightCameraDefault.Pitch限制Max] = @params.Option.PitchLimitMax.Value;
		}
		else
		{
			cameraConfigByTag.DefaultConfig.Remove(EFightCameraDefault.Pitch限制Max);
		}
		if (@params.Option.PitchLimitMin.HasValue)
		{
			cameraConfigByTag.DefaultConfig[EFightCameraDefault.Pitch限制Min] = @params.Option.PitchLimitMin.Value;
		}
		else
		{
			cameraConfigByTag.DefaultConfig.Remove(EFightCameraDefault.Pitch限制Min);
		}
		goto IL_0599;
		IL_021d:
		IAdjustPlayerCameraType option6 = @params.Option;
		if (option6 != null && option6.Offset.X.HasValue && @params.Option.Offset.X != 0f)
		{
			cameraConfigByTag.DefaultConfig[EFightCameraDefault.相机臂偏移X] = @params.Option.Offset.X.Value;
		}
		else
		{
			cameraConfigByTag.DefaultConfig.Remove(EFightCameraDefault.相机臂偏移X);
		}
		IAdjustPlayerCameraType option7 = @params.Option;
		if (option7 != null && option7.Offset.Y.HasValue && @params.Option.Offset.Y != 0f)
		{
			cameraConfigByTag.DefaultConfig[EFightCameraDefault.相机臂偏移Y] = @params.Option.Offset.Y.Value;
		}
		else
		{
			cameraConfigByTag.DefaultConfig.Remove(EFightCameraDefault.相机臂偏移Y);
		}
		IAdjustPlayerCameraType option8 = @params.Option;
		if (option8 != null && option8.Offset.Z.HasValue && @params.Option.Offset.Z != 0f)
		{
			cameraConfigByTag.DefaultConfig[EFightCameraDefault.相机臂偏移Z] = @params.Option.Offset.Z.Value;
		}
		else
		{
			cameraConfigByTag.DefaultConfig.Remove(EFightCameraDefault.相机臂偏移Z);
		}
		IAdjustPlayerCameraType option9 = @params.Option;
		if (option9 != null)
		{
			_ = option9.Fov;
			if (true && @params.Option.Fov != 0f)
			{
				cameraConfigByTag.DefaultConfig[EFightCameraDefault.Fov] = @params.Option.Fov;
				goto IL_03f7;
			}
		}
		cameraConfigByTag.DefaultConfig.Remove(EFightCameraDefault.Fov);
		goto IL_03f7;
		IL_0599:
		return true;
		IL_01cf:
		IAdjustPlayerCameraType option10 = @params.Option;
		if (option10 != null)
		{
			_ = option10.MaxiumArmLength;
			if (true && @params.Option.MaxiumArmLength != 0f)
			{
				cameraConfigByTag.DefaultConfig[EFightCameraDefault.最大臂长] = @params.Option.MaxiumArmLength;
				goto IL_021d;
			}
		}
		cameraConfigByTag.DefaultConfig.Remove(EFightCameraDefault.最大臂长);
		goto IL_021d;
	}

	private void EnableHookConfig(AdjustPlayerCamera @params, int? extraTagId = null)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.MainModel.FightCamera.LogicComponent?.CameraConfigController.EnableHookConfig(@params.Option.Type, extraTagId);
		if (Global.BaseCharacter == null)
		{
			return;
		}
		EntityHandle? entityById = CreatureModel.Instance.GetEntityById(Global.BaseCharacter.EntityId);
		if (entityById != null)
		{
			WorldEntity? entity = entityById.Entity;
			if (entity != null)
			{
				((Entity)entity).GetComponent<CharacterInputComponent>()?.InterruptAutoMoving("进入相机调整AdjustPlayerCamera");
			}
		}
	}

	private void CameraMoveFinished(string cameraName)
	{
		if (!(cameraName != "MainCamera"))
		{
			FinishExecute(isSuccess: true);
			if (EventSystem.Instance.Has(EEventName.AdjustCameraSync, (Delegate)new Action<string>(CameraMoveFinished)))
			{
				EventSystem.Instance.Remove(EEventName.AdjustCameraSync, (Delegate)new Action<string>(CameraMoveFinished));
			}
		}
	}
}
