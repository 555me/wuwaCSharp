using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Data.QuickTimeAction;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using CSharpScript.Core.Common;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.Gamepad;
using CSharpScript.Game.Module.QuickTimeAction.Context;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickTimeAction;

public class QtaPromptPlayer
{
	private QtaContextBase? Context;

	private BaseGameplayCueComponent? EntityCueComp;

	private EffectScreenPlayData_C? ScreenEffectInst;

	private int ScreenEffectHandle = -1;

	private TimerHandle? ScreenEffectTimer;

	private UMatineeCameraShake? CameraShakeInst;

	private TimerHandle? CameraShakeTimer;

	private bool IsHideAllBattleUi;

	private List<EBattleUiChild> HideBattleUiChildren = new List<EBattleUiChild>();

	private int LastAudioHandle;

	private readonly List<int> CueHandleIds = new List<int>();

	private int LastGamepadShakePromptType;

	public void SetQtaContext(QtaContextBase context)
	{
		Context = context;
		if (context.ExtraParams?.EntityHandle != null)
		{
			WorldEntity? entity = context.ExtraParams.EntityHandle.Entity;
			EntityCueComp = ((entity != null) ? ((Entity)entity).GetComponent<BaseGameplayCueComponent>() : null);
		}
	}

	public void StartUiEffect(SQtaBase config)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Info.Instance.OperationType == 1)
		{
			if (config.HideAllBattleUiInMobile)
			{
				IsHideAllBattleUi = true;
				BattleUiModel.Instance.ChildViewData.HideBattleView(EBattleUiVisibleReason.PanelQta, new List<EBattleUiChild> { EBattleUiChild.PanelQta });
				return;
			}
		}
		else if (config.HideAllBattleUi)
		{
			IsHideAllBattleUi = true;
			BattleUiModel.Instance.ChildViewData.HideBattleView(EBattleUiVisibleReason.PanelQta, new List<EBattleUiChild> { EBattleUiChild.PanelQta });
			return;
		}
		IsHideAllBattleUi = false;
		int num = config.HideUiElement.Num();
		if (num > 0)
		{
			List<EBattleUiChild> list = new List<EBattleUiChild>();
			for (int i = 0; i < num; i++)
			{
				list.Add((EBattleUiChild)TEnumAsByte<EBattleUIChild>.op_Implicit(config.HideUiElement.Get(i)));
			}
			BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.PanelQta, list, bVisible: false);
			HideBattleUiChildren = list;
		}
		else
		{
			HideBattleUiChildren.Clear();
		}
	}

	public void RemoveUiEffect()
	{
		if (IsHideAllBattleUi)
		{
			BattleUiModel.Instance.ChildViewData.ShowBattleView(EBattleUiVisibleReason.PanelQta);
			IsHideAllBattleUi = false;
		}
		else
		{
			BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.PanelQta, HideBattleUiChildren, bVisible: true);
			HideBattleUiChildren.Clear();
		}
	}

	public void PlayEffectByResult(EQtaResult resultType, int qtaHandle)
	{
		if (resultType == EQtaResult.Success)
		{
			PlayEffect(EQtaPromptType.结果成功提示, qtaHandle);
		}
		else
		{
			PlayEffect(EQtaPromptType.结果失败提示, qtaHandle);
		}
	}

	public void PlayEffect(EQtaPromptType promptType, int qtaHandle)
	{
		if (Context != null && qtaHandle == Context.HandleId && Context.GetPromptResource(promptType) != null)
		{
			StopEffect(qtaHandle);
			PlayCue(promptType);
			PlayScreenEffect(promptType);
			PlayCameraShake(promptType);
			PlayGamepadShake(promptType);
			StopQtaAudio(LastAudioHandle);
			LastAudioHandle = PlayQtaAudio(promptType);
		}
	}

	public void StopEffect(int qtaHandle)
	{
		if (Context != null && qtaHandle == Context.HandleId)
		{
			StopEffectInner();
		}
	}

	private void StopEffectInner()
	{
		RemoveCueHandle();
		RemoveScreenEffect();
		RemoveCameraShake(immediately: false);
		StopGamepadShake();
		StopQtaAudio(LastAudioHandle);
		LastAudioHandle = 0;
	}

	public void RemoveEffect()
	{
		RemoveUiEffect();
		StopEffectInner();
	}

	private void PlayCue(EQtaPromptType promptType)
	{
		if (EntityCueComp == null)
		{
			return;
		}
		RemoveCueHandle();
		List<long> list = Context.GetPromptResource(promptType)?.CueIds;
		if (list == null || list.Count <= 0)
		{
			return;
		}
		foreach (long item2 in list)
		{
			int item = EntityCueComp.AddCue(item2);
			CueHandleIds.Add(item);
		}
	}

	private void RemoveCueHandle()
	{
		if (EntityCueComp == null || CueHandleIds.Count <= 0)
		{
			return;
		}
		foreach (int cueHandleId in CueHandleIds)
		{
			EntityCueComp.RemoveCueByHandle(cueHandleId);
		}
		CueHandleIds.Clear();
	}

	private void PlayScreenEffect(EQtaPromptType promptType)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		if (Context == null || IsPlayingScreenEffect())
		{
			return;
		}
		EffectScreenPlayData_C screenEffect = Context.GetPromptResource(promptType)?.ScreenEffect1;
		if (screenEffect != null)
		{
			ScreenEffectInst = screenEffect;
			ScreenEffectSystem.GetInstance().PlayScreenEffect(screenEffect);
			if (screenEffect.Loop == 0f)
			{
				float num = (screenEffect.Start + screenEffect.End) * (float)TimeUtil.Instance.InverseMillisecond;
				ScreenEffectTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					ScreenEffectSystem.GetInstance().EndScreenEffect(screenEffect);
					ScreenEffectInst = null;
					ScreenEffectTimer = null;
				}), MathUtils.Instance.Clamp(num, 20f, 180000f), (Stat)null, (string)null, true, 1f);
			}
		}
		EffectModelPostProcess effectModelPostProcess = Context.GetPromptResource(promptType)?.ScreenEffect2;
		if (effectModelPostProcess == null)
		{
			return;
		}
		string text = Context.GetPromptResource(promptType)?.ScreenEffect2Path;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		ScreenEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(Transform.Create().ToUeTransform()), text, "[QtaController.PlayScreenEffect]");
		if (((UEffectModelBase)effectModelPostProcess).LoopTime == 0f)
		{
			float num2 = (((UEffectModelBase)effectModelPostProcess).StartTime + ((UEffectModelBase)effectModelPostProcess).EndTime) * (float)TimeUtil.Instance.InverseMillisecond;
			ScreenEffectTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				EffectSystem.Instance.StopEffectById(ScreenEffectHandle, "[QtaController.ScreenEffectTimer]", immediately: true);
				ScreenEffectHandle = -1;
				ScreenEffectTimer = null;
			}), MathUtils.Instance.Clamp(num2, 20f, 180000f), (Stat)null, (string)null, true, 1f);
		}
	}

	private void RemoveScreenEffect()
	{
		if (ScreenEffectTimer != null)
		{
			TimerSystem.Instance.Remove(ScreenEffectTimer);
			ScreenEffectTimer = null;
		}
		if (ScreenEffectInst != null)
		{
			ScreenEffectSystem.GetInstance().EndScreenEffect(ScreenEffectInst);
			ScreenEffectInst = null;
		}
		if (ScreenEffectHandle != -1)
		{
			EffectSystem.Instance.StopEffectById(ScreenEffectHandle, "[QtaController.RemoveScreenEffect]", immediately: true);
			ScreenEffectHandle = -1;
		}
	}

	private bool IsPlayingScreenEffect()
	{
		if (ScreenEffectInst == null)
		{
			return ScreenEffectHandle != -1;
		}
		return true;
	}

	private void PlayCameraShake(EQtaPromptType promptType)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		if (Context == null || CameraShakeInst != null)
		{
			return;
		}
		UClass val = Context.GetPromptResource(promptType)?.CameraShake;
		if (val == null)
		{
			return;
		}
		CameraShakeInst = Global.CharacterCameraManager.StartMatineeCameraShake(TSubclassOf<UMatineeCameraShake>.op_Implicit(val), 1f, (ECameraShakePlaySpace)0, default(FRotator), 1f);
		if (CameraShakeInst != null)
		{
			float num = CameraShakeInst.OscillatorTimeRemaining * (float)TimeUtil.Instance.InverseMillisecond;
			CameraShakeTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				Global.CharacterCameraManager.StopCameraShake((UCameraShakeBase)(object)CameraShakeInst, false);
				CameraShakeInst = null;
				CameraShakeTimer = null;
			}), MathUtils.Instance.Clamp(num, 20f, 180000f), (Stat)null, (string)null, true, 1f);
		}
	}

	private void RemoveCameraShake(bool immediately = true)
	{
		if (CameraShakeTimer != null)
		{
			TimerSystem.Instance.Remove(CameraShakeTimer);
			CameraShakeTimer = null;
		}
		if (CameraShakeInst != null)
		{
			Global.CharacterCameraManager.StopCameraShake((UCameraShakeBase)(object)CameraShakeInst, immediately);
			CameraShakeInst = null;
		}
	}

	private void PlayGamepadShake(EQtaPromptType promptType)
	{
		if (Context != null)
		{
			UKuroForceFeedbackEffect val = Context.GetPromptResource(promptType)?.GamepadShake;
			if (val != null && Context.Type.HasValue)
			{
				LastGamepadShakePromptType = (int)promptType;
				GamepadController.Instance.TriggerGamepadShakeByQte((ECommonQteContextType)Context.Type.Value, val);
			}
		}
	}

	private void StopGamepadShake()
	{
		if (Context != null)
		{
			UKuroForceFeedbackEffect val = Context.GetPromptResource((EQtaPromptType)LastGamepadShakePromptType)?.GamepadShake;
			LastGamepadShakePromptType = 0;
			if (val != null && Context.Type.HasValue)
			{
				GamepadController.Instance.StopQteGamepadShake((ECommonQteContextType)Context.Type.Value, val);
			}
		}
	}

	public int PlayQtaAudio(EQtaPromptType promptType, AActor? actor = null)
	{
		return PlayQtaAudioWithPath(Context?.GetPromptResource(promptType)?.Audio, actor);
	}

	private int PlayQtaAudioWithPath(string? audioEvent, AActor? actor = null)
	{
		if (string.IsNullOrEmpty(audioEvent))
		{
			return 0;
		}
		string text = AudioSystem.Instance.parseAudioEventPath(audioEvent);
		if (!string.IsNullOrEmpty(text))
		{
			if (actor != null)
			{
				return AudioSystem.Instance.PostEvent(text, actor, (Nullable)null);
			}
			return AudioSystem.Instance.PostEvent(text);
		}
		QtaContextBase? context = Context;
		(string, object) reference = ("", audioEvent ?? string.Empty);
		QtaLog.Info(context, "PlayQtaAudioWithPath 缺少有效路径", new ReadOnlySpan<(string, object)>(in reference));
		return 0;
	}

	public void SeekQtaAudio(int position, string audioEvent, AActor? actor = null, int? handle = null)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(audioEvent))
		{
			string text = AudioSystem.Instance.parseAudioEventPath(audioEvent);
			if (!string.IsNullOrEmpty(text))
			{
				AudioSystem.Instance.SeekOnEvent(text, position, (Nullable)new SeekOnEventArgs
				{
					Actor = actor,
					Handle = handle
				});
			}
		}
	}

	public void StopQtaAudio(int handle, int? blendOutTime = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (handle != 0)
		{
			AudioSystem.Instance.ExecuteAction(handle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = blendOutTime.GetValueOrDefault()
			});
		}
	}
}
