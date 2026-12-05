using System;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Sequence;
using UnrealEngine;

public class GuessJokerDialogLogic
{
	private IGuessJokerDialogData? Data;

	private ITalkItemDialog? TalkData;

	private int PlotPlayEventResult;

	private int MouthAnimLoadingId = -1;

	private Action? FinishCallback;

	private int DialogVersion;

	public void InitData(IGuessJokerDialogData data)
	{
		Data = data;
	}

	public void PlayDialog(ITalkItemDialog talkData, Action? finishCallback = null)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJokerDialogLogic未初始化", default(ReadOnlySpan<(string, object)>));
			finishCallback?.Invoke();
			return;
		}
		int currentVersion = ++DialogVersion;
		TalkData = talkData;
		FinishCallback = finishCallback;
		EGuessJokerPlayerType playerType = GetPlayerType();
		string tidTalk = ((ITalkItem)talkData).TidTalk;
		if (Data.GetDialogText != null)
		{
			UUIText val = Data.GetDialogText(playerType);
			if (val != null)
			{
				val.ShowTextNew(tidTalk);
			}
		}
		bool isStartOrVoiceFinish = false;
		if (Data.OnDialogStart != null)
		{
			Data.OnDialogStart(playerType, tidTalk, OnAnimComplete);
		}
		else if (Data.GetDialogItem != null)
		{
			UUIItem val2 = Data.GetDialogItem(playerType);
			if (val2 != null)
			{
				val2.SetUIActive(true);
				isStartOrVoiceFinish = true;
			}
		}
		if (((ITalkItem)talkData).WhoId != 750088 && ((ITalkItem)talkData).WhoId != 701052)
		{
			PlayMouthAnim(talkData);
		}
		Nullable config = ConfigPlotAudioById.GetConfig(((ITalkItem)talkData).TidTalk, true);
		if (!config.HasValue)
		{
			OnDialogEnd();
			return;
		}
		string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(config.Value);
		PlotPlayEventResult = AudioSystem.Instance.PostEvent("play_vo_plot_review_log", (AActor)null, (Nullable)new PostEventArgs
		{
			ExternalSourceName = "external_plot_review_log_voice",
			ExternalSourceMediaName = externalSourcesMediaName,
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				if (currentVersion == DialogVersion && (int)callbackType == 0)
				{
					if (!isStartOrVoiceFinish)
					{
						isStartOrVoiceFinish = true;
					}
					else
					{
						OnDialogEnd();
					}
				}
			}
		});
		void OnAnimComplete()
		{
			if (currentVersion == DialogVersion)
			{
				if (!isStartOrVoiceFinish)
				{
					isStartOrVoiceFinish = true;
				}
				else
				{
					OnDialogEnd();
				}
			}
		}
	}

	private void OnDialogEnd()
	{
		if (Data == null || TalkData == null)
		{
			FinishCallback?.Invoke();
			FinishCallback = null;
			return;
		}
		EGuessJokerPlayerType playerType = GetPlayerType();
		if (Data.OnDialogEnd != null)
		{
			Data.OnDialogEnd(playerType, OnComplete);
		}
		else if (Data.GetDialogItem != null)
		{
			UUIItem val = Data.GetDialogItem(playerType);
			if (val != null)
			{
				val.SetUIActive(false);
			}
			OnComplete();
		}
		else
		{
			OnComplete();
		}
		void OnComplete()
		{
			FinishCallback?.Invoke();
			FinishCallback = null;
		}
	}

	private EGuessJokerPlayerType GetPlayerType()
	{
		if (TalkData == null)
		{
			return EGuessJokerPlayerType.Ai;
		}
		if (((ITalkItem)TalkData).WhoId != 750088 && ((ITalkItem)TalkData).WhoId != 701052)
		{
			return EGuessJokerPlayerType.Ai;
		}
		return EGuessJokerPlayerType.Me;
	}

	private void PlayMouthAnim(ITalkItemDialog talkItem)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I4
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (((ITalkItem)talkItem).PlayVoice != true || ((ITalkItem)talkItem).TidTalk == null || string.IsNullOrEmpty(((ITalkItem)talkItem).TidTalk) || talkItem.NoMouthAnim == true || ((ITalkItem)talkItem).Type != (Nullable)0)
		{
			return;
		}
		ITalkItemStyle style = talkItem.Style;
		if (style != null && (int)style.Type == 0)
		{
			return;
		}
		int entityId = GuessJokerGamePlayModel.Instance.EntityId;
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
		if (entityByPbDataId?.Entity == null)
		{
			return;
		}
		UAnimInstance curAnimInst = ((Entity)entityByPbDataId.Entity).GetComponent<CharacterAnimationComponent>()?.MainAnimInstance;
		if (curAnimInst == null)
		{
			return;
		}
		Nullable config = ConfigPlotAudioById.GetConfig(((ITalkItem)talkItem).TidTalk, true);
		if (!config.HasValue)
		{
			return;
		}
		PlotAudio value = config.Value;
		if (!value.GenLipSync)
		{
			return;
		}
		if (MouthAnimLoadingId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(MouthAnimLoadingId);
			MouthAnimLoadingId = -1;
		}
		string audioMouthAnimName = PlotAudioModel.Instance.GetAudioMouthAnimName(config.Value);
		MouthAnimLoadingId = ResourceSystem.Instance.LoadAsync<UAnimSequence>(audioMouthAnimName, (Action<UAnimSequence, string>)((UAnimSequence? anim, string path) =>
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			MouthAnimLoadingId = -1;
			if (anim != null && ((UnrealObject)anim).IsValid())
			{
				curAnimInst.StopSlotAnimation(0f, SequenceDefine.ABP_Mouth_Slot_Name);
				UAnimMontage animMontage = curAnimInst.PlaySlotAnimationAsDynamicMontage((UAnimSequenceBase)(object)anim, SequenceDefine.ABP_Mouth_Slot_Name, 0f, 0f, 1f, 1, -1f, 0f, false);
				EntityHandle entityByPbDataId2 = CreatureModel.Instance.GetEntityByPbDataId(entityId);
				if (entityByPbDataId2?.Entity != null)
				{
					(((Entity)entityByPbDataId2.Entity).GetComponent<CommonNpcPerformComponent>()?.ExpressionController)?.ChangeFaceForMouthMontage(animMontage);
				}
			}
		}), 100, "js_undefined");
	}

	public void Clear()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		DialogVersion++;
		AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
		{
			TransitionDuration = 0
		});
		if (MouthAnimLoadingId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(MouthAnimLoadingId);
		}
		EGuessJokerPlayerType playerType = GetPlayerType();
		Data?.OnCancelDialogStartAnim?.Invoke(playerType);
		MouthAnimLoadingId = -1;
		PlotPlayEventResult = 0;
		TalkData = null;
		FinishCallback?.Invoke();
		FinishCallback = null;
	}
}
