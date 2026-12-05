using System;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraNormalMode : UiCameraModeBase
{
	private EUiCameraInputBlockReason InputBlockReasons;

	private bool CameraActive;

	private UiCameraHandleData? ActiveHandle;

	private UiCameraHandleData? PendingHandle;

	private int OperationId;

	private bool PlayingBlendInCameraSequence;

	private bool CameraDetachedForSequence;

	public EUiCameraNormalState State { get; private set; }

	public bool IsInputBlocked => InputBlockReasons != EUiCameraInputBlockReason.None;

	public bool IsBlending => GetComponent<UiCameraBlendComponent>().IsBlending;

	public bool IsPlayingSequence => GetComponent<UiCameraSequenceComponent>().IsPlaying;

	public bool IsPlayingBlendInSequence => PlayingBlendInCameraSequence;

	public bool IsCameraOutputTakenOverBySequence()
	{
		return CameraDetachedForSequence;
	}

	public void SetWorldLocation(FVectorDouble location)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		GetComponent<UiCameraLogicComponent>().SetLocation(location);
		GetComponent<UiCameraBlendComponent>().SnapToDesired();
	}

	public void SetWorldRotation(FRotator rotation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		GetComponent<UiCameraLogicComponent>().SetRotation(rotation);
		GetComponent<UiCameraBlendComponent>().SnapToDesired();
	}

	protected override void RegisterComponents()
	{
		RegisterComponent(new UiCameraInputComponent());
		RegisterComponent(new UiCameraLogicComponent());
		RegisterComponent(new UiCameraBlendComponent());
		RegisterComponent(new UiCameraDisplayComponent());
		RegisterComponent(new UiCameraSequenceComponent());
		RegisterComponent(new UiCameraLoadingEffectComponent());
		RegisterComponent(new UiCameraActorDisplayComponent());
	}

	internal bool RefreshHandleForActivation(UiCameraHandleData handleData)
	{
		if (handleData is UiCameraSequenceHandleData uiCameraSequenceHandleData && uiCameraSequenceHandleData.GetSequenceCameraData() == null)
		{
			SUiCameraAnimationSettings uiCameraAnimationConfig = UiCameraConfig.Instance.GetUiCameraAnimationConfig(handleData.GetHandleName());
			if ((UnrealScriptStructProxy)(object)uiCameraAnimationConfig != (UnrealScriptStructProxy)null && IsValidSequence(uiCameraAnimationConfig.BlendInCameraSequence))
			{
				if (!PlayingBlendInCameraSequence || PendingHandle != handleData)
				{
					uiCameraSequenceHandleData.ClearSequenceCameraData();
				}
				return uiCameraSequenceHandleData.RefreshConfigData(Owner.Model);
			}
		}
		return handleData.Refresh(Owner.Model);
	}

	public bool PushCameraHandle(UiCameraHandleData handleData, UiCameraHandleData? fromHandle = null, bool blend = true, bool playSequence = true, string? blendName = null, Action<UiCameraDefine.IFinishData>? animationFinished = null)
	{
		int operationId = ++OperationId;
		StopSequence();
		GetComponent<UiCameraBlendComponent>().CancelBlend();
		GetComponent<UiCameraLoadingEffectComponent>().Stop();
		PendingHandle = null;
		if (!Owner.RefreshCameraActor())
		{
			Log.Instance.Error((ELogModule)67, (ELogAuthor)59, "激活镜头状态失败，UiCamera的CameraActor无效", new ReadOnlySpan<(string, object)>(("HandleData", (object)handleData.ToString())));
			return false;
		}
		GetComponent<UiCameraLogicComponent>().ResetForNewHandle();
		if (handleData.ShouldSkipApply())
		{
			CommitActiveHandle(handleData);
			EventSystem.Instance.Emit(EEventName.OnActivateUiCameraAnimationHandle, handleData);
			return true;
		}
		SetActive(active: true);
		PendingHandle = handleData;
		SUiCameraAnimationSettings uiCameraAnimationConfig = handleData.GetUiCameraAnimationConfig();
		bool flag = handleData is UiCameraSequenceHandleData uiCameraSequenceHandleData && uiCameraSequenceHandleData.GetSequenceCameraData() == null && (UnrealScriptStructProxy)(object)uiCameraAnimationConfig != (UnrealScriptStructProxy)null && IsValidSequence(uiCameraAnimationConfig.BlendInCameraSequence);
		if (flag)
		{
			AActor? targetActor = handleData.GetTargetActor();
			if (targetActor == null || !((UnrealObject)targetActor).IsValid())
			{
				Log.Instance.Warn((ELogModule)67, (ELogAuthor)59, "播放BlendIn相机Sequence失败，TargetActor无效", new ReadOnlySpan<(string, object)>(("HandleData", (object)handleData.ToString())));
				PendingHandle = null;
				SetActive(active: false);
				return false;
			}
		}
		bool flag2 = false;
		if (flag)
		{
			flag2 = PlaySequence(uiCameraAnimationConfig.BlendInCameraSequence, uiCameraAnimationConfig.BlendInCameraSequencePlayRate, uiCameraAnimationConfig.bRevertBlendInCameraSequence, handleData.GetTargetActor(), operationId, blendInCameraSequence: true, takeOverCamera: true, (bool completed) =>
			{
				if (!handleData.Refresh(Owner.Model))
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("HandleData", handleData.ToString());
					buffer2[1] = ("Completed", completed);
					buffer2[2] = ("OperationId", operationId);
					instance2.Warn((ELogModule)67, (ELogAuthor)59, "BlendIn相机Sequence结束后镜头状态刷新失败，等待重新激活", (ReadOnlySpan<(string, object)>)buffer2);
					SuspendCameraHandle(handleData);
					EventSystem.Instance.Emit(EEventName.OnActivateUiCameraAnimationHandleFail, handleData);
				}
				else
				{
					ActivateHandle(handleData, null, blend, playSequence: false, null, null, operationId, emitActivatedEvent: false);
					if (completed)
					{
						EventSystem.Instance.Emit(EEventName.OnUiBlendInCameraSequenceFinished, handleData);
					}
				}
			}, () =>
			{
				EnterCameraForSequence(handleData, blend, operationId);
			});
		}
		if (flag2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("HandleData", handleData.ToString());
			buffer[1] = ("OperationId", operationId);
			instance.Info((ELogModule)67, (ELogAuthor)59, "镜头状态数据------播放BlendIn相机Sequence", (ReadOnlySpan<(string, object)>)buffer);
			EventSystem.Instance.Emit(EEventName.OnActivateUiCameraAnimationHandle, handleData);
			return true;
		}
		if (flag && !handleData.Refresh(Owner.Model))
		{
			PendingHandle = null;
			SetActive(active: false);
			return false;
		}
		ActivateHandle(handleData, fromHandle, blend, playSequence, blendName, animationFinished, operationId);
		return true;
	}

	public void PopCameraHandle(UiCameraHandleData fromHandle, UiCameraHandleData? toHandle, bool blend, string? blendName = null, Action? onFinished = null)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		int operationId = ++OperationId;
		StopSequence();
		GetComponent<UiCameraBlendComponent>().CancelBlend();
		GetComponent<UiCameraLoadingEffectComponent>().Stop();
		PendingHandle = toHandle;
		if (toHandle != null)
		{
			PushCameraHandle(toHandle, fromHandle, blend, blend, blendName, (UiCameraDefine.IFinishData _) =>
			{
				onFinished?.Invoke();
			});
			return;
		}
		SUiCameraAnimationSettings uiCameraAnimationConfig = fromHandle.GetUiCameraAnimationConfig();
		if (!blend)
		{
			Owner.Exit(0f, (EViewTargetBlendFunction)0);
			FinishExit(operationId, exitCamera: false, onFinished);
			return;
		}
		bool flag = false;
		if ((UnrealScriptStructProxy)(object)uiCameraAnimationConfig != (UnrealScriptStructProxy)null)
		{
			flag = PlaySequence(uiCameraAnimationConfig.BlendOutCameraSequence, uiCameraAnimationConfig.BlendOutCameraSequencePlayRate, uiCameraAnimationConfig.bRevertBlendOutCameraSequence, fromHandle.GetTargetActor(), operationId, blendInCameraSequence: false, takeOverCamera: true, (bool _) =>
			{
				FinishExit(operationId, exitCamera: true, onFinished);
			});
		}
		if (flag)
		{
			return;
		}
		if (uiCameraAnimationConfig != null && uiCameraAnimationConfig.bResetCameraTransform)
		{
			Owner.Model.ResetFightCameraRotation();
		}
		Owner.Exit(uiCameraAnimationConfig?.BlendOutTime ?? 0f, TEnumAsByte<EViewTargetBlendFunction>.op_Implicit(uiCameraAnimationConfig?.BlendOutFunction ?? TEnumAsByte<EViewTargetBlendFunction>.op_Implicit((EViewTargetBlendFunction)0)), uiCameraAnimationConfig?.BlendOutExp ?? 0f);
		if (uiCameraAnimationConfig != null && uiCameraAnimationConfig.bResetCameraTransform)
		{
			CameraModel.Instance.MainModel.FightCamera?.LogicComponent?.ForceTickOutSide();
		}
		bool flag2 = false;
		if ((UnrealScriptStructProxy)(object)uiCameraAnimationConfig != (UnrealScriptStructProxy)null)
		{
			flag2 = PlaySequence(uiCameraAnimationConfig.BlendOutSequence, uiCameraAnimationConfig.BlendOutPlayRate, uiCameraAnimationConfig.bBlendOutSequenceReverse, fromHandle.GetTargetActor(), operationId, blendInCameraSequence: false, takeOverCamera: false, (bool _) =>
			{
				FinishExit(operationId, exitCamera: false, onFinished);
			});
		}
		if (!flag2)
		{
			FinishExit(operationId, exitCamera: false, onFinished);
		}
	}

	internal bool RestoreCameraHandle(UiCameraHandleData handleData)
	{
		if (!CameraActive || (ActiveHandle != handleData && PendingHandle != handleData))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("HandleData", handleData.ToString());
			buffer[1] = ("ActiveHandleData", ActiveHandle?.ToString());
			buffer[2] = ("PendingHandleData", PendingHandle?.ToString());
			instance.Warn((ELogModule)67, (ELogAuthor)59, "恢复Ui镜头失败，栈顶Handle没有可恢复的表现状态", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!Owner.RefreshCameraActor())
		{
			Log.Instance.Warn((ELogModule)67, (ELogAuthor)59, "恢复Ui镜头失败，CameraActor无效", new ReadOnlySpan<(string, object)>(("HandleData", (object)handleData.ToString())));
			return false;
		}
		if (!CameraDetachedForSequence && !GetComponent<UiCameraDisplayComponent>().RestoreCameraState())
		{
			Log.Instance.Warn((ELogModule)67, (ELogAuthor)59, "恢复Ui镜头失败，没有有效的相机输出", new ReadOnlySpan<(string, object)>(("HandleData", (object)handleData.ToString())));
			return false;
		}
		if (!Owner.IsEntered)
		{
			Owner.Enter(0f, (EViewTargetBlendFunction)0);
		}
		return true;
	}

	internal UiCameraHandleData? GetReactivationHandle(UiCameraHandleData? stackTopHandle)
	{
		if (PlayingBlendInCameraSequence)
		{
			return PendingHandle ?? stackTopHandle;
		}
		if (IsBlending || IsPlayingSequence)
		{
			return ActiveHandle ?? PendingHandle ?? stackTopHandle;
		}
		if (PendingHandle != null)
		{
			return PendingHandle;
		}
		if (ActiveHandle != stackTopHandle)
		{
			return stackTopHandle;
		}
		return ActiveHandle;
	}

	internal bool TryReactivateHandleDuringTransition(UiCameraHandleData handleData)
	{
		if (IsBlending)
		{
			if (ActiveHandle == handleData)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("ActiveHandleData", handleData.ToString());
				buffer[1] = ("PendingHandleData", PendingHandle?.ToString());
				buffer[2] = ("OperationId", OperationId);
				instance.Info((ELogModule)67, (ELogAuthor)59, "Handle混合期间刷新当前表现数据，保留混合目标", (ReadOnlySpan<(string, object)>)buffer);
				return true;
			}
			if (PendingHandle != handleData)
			{
				return false;
			}
			GetComponent<UiCameraLogicComponent>().Apply(handleData);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("ActiveHandleData", ActiveHandle?.ToString());
			buffer2[1] = ("PendingHandleData", handleData.ToString());
			buffer2[2] = ("OperationId", OperationId);
			instance2.Info((ELogModule)67, (ELogAuthor)59, "Handle混合期间刷新混合目标数据，保留当前混合", (ReadOnlySpan<(string, object)>)buffer2);
			return true;
		}
		if (!IsPlayingSequence)
		{
			return false;
		}
		if (ActiveHandle != handleData && PendingHandle != handleData)
		{
			return false;
		}
		if (!PlayingBlendInCameraSequence && ActiveHandle == handleData)
		{
			GetComponent<UiCameraLogicComponent>().Apply(handleData);
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
		buffer3[0] = ("ActiveHandleData", ActiveHandle?.ToString());
		buffer3[1] = ("PendingHandleData", PendingHandle?.ToString());
		buffer3[2] = ("RefreshHandleData", handleData.ToString());
		buffer3[3] = ("OperationId", OperationId);
		instance3.Info((ELogModule)67, (ELogAuthor)59, "Sequence播放期间刷新镜头数据，保留当前Sequence", (ReadOnlySpan<(string, object)>)buffer3);
		return true;
	}

	internal void SuspendCameraHandle(UiCameraHandleData pendingHandle)
	{
		OperationId++;
		StopSequence();
		GetComponent<UiCameraBlendComponent>().CancelBlend();
		GetComponent<UiCameraLoadingEffectComponent>().Stop();
		PendingHandle = pendingHandle;
		SetActive(active: false);
	}

	internal void SetInputBlocked(EUiCameraInputBlockReason reason, bool blocked)
	{
		if (blocked)
		{
			InputBlockReasons |= reason;
		}
		else
		{
			InputBlockReasons &= ~reason;
		}
		RefreshState();
	}

	internal void SetActive(bool active)
	{
		CameraActive = active;
		if (!active)
		{
			InputBlockReasons = EUiCameraInputBlockReason.None;
		}
		RefreshState();
	}

	protected override void OnEnter()
	{
		RefreshState();
	}

	protected override void OnExit()
	{
		StopSequence(notifyInterrupted: false);
		GetComponent<UiCameraBlendComponent>().CancelBlend();
		GetComponent<UiCameraLoadingEffectComponent>().Stop();
		PendingHandle = null;
		ActiveHandle = null;
		SetActive(active: false);
	}

	private void ActivateHandle(UiCameraHandleData handleData, UiCameraHandleData? fromHandle, bool blend, bool playSequence, string? blendName, Action<UiCameraDefine.IFinishData>? animationFinished, int operationId, bool emitActivatedEvent = true)
	{
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		SUiCameraAnimationBlendSettings blendSettings = GetBlendSettings(fromHandle, blend, blendName);
		int num;
		if (blendSettings != null && blendSettings.Time > 0f)
		{
			num = ((fromHandle != null) ? 1 : 0);
			if (num != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("LastHandleData", fromHandle.ToString());
				buffer[1] = ("PushHandleData", handleData.ToString());
				buffer[2] = ("BlendName", blendName);
				buffer[3] = ("BlendTime", blendSettings.Time);
				instance.Info((ELogModule)67, (ELogAuthor)59, "镜头状态数据------开始Handle混合", (ReadOnlySpan<(string, object)>)buffer);
				EventSystem.Instance.Emit(EEventName.OnPlayCameraAnimationStart, fromHandle, handleData, blendName ?? string.Empty);
				GetComponent<UiCameraBlendComponent>().BeginHandleBlend(blendSettings, (bool completed) =>
				{
					OnBlendFinished(operationId, fromHandle, handleData, completed, animationFinished);
				});
				PlaySequence(blendSettings.LevelSequence, blendSettings.PlayRate, blendSettings.bReverse, handleData.GetTargetActor(), operationId, blendInCameraSequence: false, takeOverCamera: false, (bool _) =>
				{
					TryPlayLoadingEffectAfterTransition(handleData);
				});
			}
		}
		else
		{
			num = 0;
		}
		Apply(handleData);
		if (num != 0)
		{
			PendingHandle = handleData;
		}
		else
		{
			CommitActiveHandle(handleData);
		}
		if (!Owner.IsEntered)
		{
			float num2 = ((!blend) ? 0f : (handleData.GetUiCameraAnimationConfig()?.BlendInTime ?? 0f));
			if (num2 > 0f)
			{
				SetInputBlocked(EUiCameraInputBlockReason.Blend, blocked: true);
			}
			Owner.Enter(num2, TEnumAsByte<EViewTargetBlendFunction>.op_Implicit(handleData.GetUiCameraAnimationConfig()?.BlendInFunction ?? TEnumAsByte<EViewTargetBlendFunction>.op_Implicit((EViewTargetBlendFunction)0)), handleData.GetUiCameraAnimationConfig()?.BlendInExp ?? 0f, () =>
			{
				if (operationId == OperationId && ActiveHandle == handleData)
				{
					SetInputBlocked(EUiCameraInputBlockReason.Blend, blocked: false);
					EventSystem.Instance.Emit(EEventName.OnUiBlendInTimeCameraFinished, handleData);
				}
			});
		}
		if (emitActivatedEvent)
		{
			SUiCameraAnimationSettings? uiCameraAnimationConfig = handleData.GetUiCameraAnimationConfig();
			if (uiCameraAnimationConfig != null && uiCameraAnimationConfig.bResetCameraTransform)
			{
				Owner.Model.ResetFightCameraRotation();
			}
		}
		if (num == 0)
		{
			bool playSequence2 = playSequence && fromHandle == null;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("LastHandleData", fromHandle?.ToString());
			buffer2[1] = ("PushHandleData", handleData.ToString());
			buffer2[2] = ("Blend", blend);
			buffer2[3] = ("BlendName", blendName);
			instance2.Info((ELogModule)67, (ELogAuthor)59, "没有有效的Handle混合配置，直接激活镜头状态", (ReadOnlySpan<(string, object)>)buffer2);
			if (!PlayBlendInSequence(handleData, playSequence2, operationId))
			{
				TryPlayLoadingEffect(handleData);
			}
		}
		if ((num == 0) & emitActivatedEvent)
		{
			EventSystem.Instance.Emit(EEventName.OnActivateUiCameraAnimationHandle, handleData);
		}
	}

	private bool PlayBlendInSequence(UiCameraHandleData handleData, bool playSequence, int operationId)
	{
		SUiCameraAnimationSettings uiCameraAnimationConfig = handleData.GetUiCameraAnimationConfig();
		if (!playSequence || (UnrealScriptStructProxy)(object)uiCameraAnimationConfig == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		return PlaySequence(uiCameraAnimationConfig.BlendInSequence, uiCameraAnimationConfig.BlendInPlayRate, uiCameraAnimationConfig.bBlendInSequenceReverse, handleData.GetTargetActor(), operationId, blendInCameraSequence: false, takeOverCamera: false, (bool _) =>
		{
			TryPlayLoadingEffectAfterTransition(handleData);
		});
	}

	private void TryPlayLoadingEffect(UiCameraHandleData handleData)
	{
		string viewName = handleData.GetViewName();
		if (!string.IsNullOrEmpty(viewName))
		{
			if (!UiCameraConfig.Instance.ShouldPlayLoadingCameraAnimation(viewName) || !UiManager.Instance.IsViewCreating((EUiViewName)viewName))
			{
				GetComponent<UiCameraLoadingEffectComponent>().Stop();
				return;
			}
			UiCameraConfig instance = UiCameraConfig.Instance;
			GetComponent<UiCameraLoadingEffectComponent>().Play(instance.GetLoadingCameraAnimationLength(), instance.GetLoadingCameraFocalDistance(), instance.GetLoadingCameraAperture());
		}
	}

	private void TryPlayLoadingEffectAfterTransition(UiCameraHandleData handleData)
	{
		if (!IsBlending && !IsPlayingSequence)
		{
			TryPlayLoadingEffect(handleData);
		}
	}

	private void OnBlendFinished(int operationId, UiCameraHandleData fromHandle, UiCameraHandleData toHandle, bool completed, Action<UiCameraDefine.IFinishData>? animationFinished)
	{
		UiCameraDefine.FinishData finishData = new UiCameraDefine.FinishData
		{
			FinishType = ((!completed) ? ECameraAnimationFinishType.Stop : ECameraAnimationFinishType.Finished),
			FromHandleData = fromHandle,
			ToHandleData = toHandle
		};
		animationFinished?.Invoke(finishData);
		EventSystem.Instance.Emit(EEventName.OnPlayCameraAnimationFinish, (UiCameraDefine.IFinishData)finishData);
		Log instance = Log.Instance;
		string text = (completed ? "镜头状态数据------Handle混合结束" : "镜头状态数据------Handle混合被停止");
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("LastHandleData", fromHandle.ToString());
		buffer[1] = ("PushHandleData", toHandle.ToString());
		buffer[2] = ("OperationId", operationId);
		instance.Info((ELogModule)67, (ELogAuthor)59, text, (ReadOnlySpan<(string, object)>)buffer);
		if (operationId == OperationId && completed)
		{
			CommitActiveHandle(toHandle);
			TryPlayLoadingEffectAfterTransition(toHandle);
			EventSystem.Instance.Emit(EEventName.OnActivateUiCameraAnimationHandle, toHandle);
		}
	}

	private SUiCameraAnimationBlendSettings? GetBlendSettings(UiCameraHandleData? fromHandle, bool blend, string? blendName)
	{
		if (!blend || fromHandle == null || string.IsNullOrEmpty(blendName))
		{
			return null;
		}
		return UiCameraConfig.Instance.GetUiCameraAnimationBlendData(blendName);
	}

	private void FinishExit(int operationId, bool exitCamera = true, Action? onFinished = null)
	{
		if (operationId == OperationId)
		{
			OperationId++;
			PendingHandle = null;
			ActiveHandle = null;
			StopSequence(notifyInterrupted: false);
			if (exitCamera)
			{
				Owner.Exit(0f, (EViewTargetBlendFunction)0);
			}
			SetActive(active: false);
			onFinished?.Invoke();
		}
	}

	private bool PlaySequence(TSoftObjectPtr<ULevelSequence> sequence, float playRate, bool reverse, AActor? originActor, int operationId, bool blendInCameraSequence, bool takeOverCamera, Action<bool>? onFinished = null, Action? onStarted = null)
	{
		if (!IsValidSequence(sequence))
		{
			return false;
		}
		PlayingBlendInCameraSequence = blendInCameraSequence;
		SetInputBlocked(EUiCameraInputBlockReason.Sequence, blocked: true);
		if (takeOverCamera)
		{
			GetComponent<UiCameraDisplayComponent>().DetachCameraForSequence();
			CameraDetachedForSequence = true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("Sequence", ((FSoftObjectPtr)sequence).ToAssetPathName());
		buffer[1] = ("OperationId", operationId);
		buffer[2] = ("TakeOverCamera", takeOverCamera);
		buffer[3] = ("CameraDetached", CameraDetachedForSequence);
		buffer[4] = ("HandleData", (PendingHandle ?? ActiveHandle)?.ToString());
		instance.Info((ELogModule)67, (ELogAuthor)59, "开始播放Ui相机Sequence", (ReadOnlySpan<(string, object)>)buffer);
		if (GetComponent<UiCameraSequenceComponent>().PlaySequence(sequence, playRate, reverse, originActor, (bool completed) =>
		{
			if (operationId == OperationId)
			{
				FinishSequence();
				onFinished?.Invoke(completed);
			}
		}, onStarted))
		{
			return true;
		}
		FinishSequence();
		return false;
	}

	private void EnterCameraForSequence(UiCameraHandleData handleData, bool blend, int operationId)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (operationId == OperationId && PendingHandle == handleData && !Owner.IsEntered)
		{
			SUiCameraAnimationSettings uiCameraAnimationConfig = handleData.GetUiCameraAnimationConfig();
			Owner.Enter((!blend) ? 0f : (uiCameraAnimationConfig?.BlendInTime ?? 0f), TEnumAsByte<EViewTargetBlendFunction>.op_Implicit(uiCameraAnimationConfig?.BlendInFunction ?? TEnumAsByte<EViewTargetBlendFunction>.op_Implicit((EViewTargetBlendFunction)0)), uiCameraAnimationConfig?.BlendInExp ?? 0f);
		}
	}

	private void StopSequence(bool notifyInterrupted = true)
	{
		GetComponent<UiCameraSequenceComponent>().StopSequence(notifyInterrupted);
		FinishSequence();
	}

	internal void RefreshBlendInCameraSequenceOutput()
	{
		if (PlayingBlendInCameraSequence && CameraDetachedForSequence && PendingHandle is UiCameraSequenceHandleData uiCameraSequenceHandleData)
		{
			if (!uiCameraSequenceHandleData.RefreshCameraSequenceData((ACameraActor?)(object)Owner.CameraActor, Owner.CineCameraComponent))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("HandleData", PendingHandle.ToString());
				buffer[1] = ("OperationId", OperationId);
				instance.Warn((ELogModule)67, (ELogAuthor)59, "保存BlendIn相机Sequence输出失败，CameraActor无效", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (!uiCameraSequenceHandleData.Refresh(Owner.Model))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("HandleData", uiCameraSequenceHandleData.ToString());
				buffer2[1] = ("OperationId", OperationId);
				instance2.Warn((ELogModule)67, (ELogAuthor)59, "BlendIn相机Sequence输出解析失败", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				GetComponent<UiCameraLogicComponent>().Apply(uiCameraSequenceHandleData);
				GetComponent<UiCameraBlendComponent>().SnapToDesired();
			}
		}
	}

	private void FinishSequence()
	{
		bool cameraDetachedForSequence = CameraDetachedForSequence;
		PlayingBlendInCameraSequence = false;
		if (CameraDetachedForSequence)
		{
			CameraDetachedForSequence = false;
			GetComponent<UiCameraDisplayComponent>().AttachCameraAfterSequence();
		}
		SetInputBlocked(EUiCameraInputBlockReason.Sequence, blocked: false);
		if (cameraDetachedForSequence)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("OperationId", OperationId);
			buffer[1] = ("HandleData", PendingHandle?.ToString());
			instance.Info((ELogModule)67, (ELogAuthor)59, "结束Ui相机Sequence并恢复普通相机挂接", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private static bool IsValidSequence(TSoftObjectPtr<ULevelSequence> sequence)
	{
		TSoftObjectPtr<UObject> val = new TSoftObjectPtr<UObject>((FSoftObjectPtr)(object)sequence);
		return UKismetSystemLibrary.IsValidSoftObjectReference(ref val);
	}

	private void CommitActiveHandle(UiCameraHandleData handleData)
	{
		ActiveHandle = handleData;
		PendingHandle = null;
	}

	private void RefreshState()
	{
		if (!CameraActive)
		{
			State = EUiCameraNormalState.Inactive;
		}
		else if ((InputBlockReasons & EUiCameraInputBlockReason.Sequence) != 0)
		{
			State = EUiCameraNormalState.PlayingCameraSequence;
		}
		else if ((InputBlockReasons & EUiCameraInputBlockReason.Blend) != 0)
		{
			State = EUiCameraNormalState.Blending;
		}
		else
		{
			State = EUiCameraNormalState.Active;
		}
		GetComponent<UiCameraInputComponent>().SetModeBlocked(!CameraActive || IsInputBlocked);
	}
}
