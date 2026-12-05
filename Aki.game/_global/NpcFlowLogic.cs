using System;
using Aki.Config;
using Aki.Game.Module.Plot;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Module.Plot;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class NpcFlowLogic(BaseActorComponent actorComp, BubbleComponent bubbleData) : CharacterFlowLogic(actorComp, bubbleData)
{
	private const int DEFAULT_WAIT_TIME = 3;

	private const int LOAD_AUDIO_TIME = 1;

	private const int BREAK_TIME = 1000;

	private int PlayEventHandle;

	private int AudioUniqueId;

	private Entity? AudioEntity;

	private ITalkItem? AudioConfig;

	private float AudioExtraDuration;

	private bool IsAudioLoading;

	private PlotMouthAnimPlayer MouthAnimPlayer = new PlotMouthAnimPlayer();

	private NpcRedDotFlowLogic? RedDotInternal;

	public NpcRedDotFlowLogic RedDotLogic
	{
		get
		{
			if (RedDotInternal == null)
			{
				RedDotInternal = new NpcRedDotFlowLogic();
			}
			return RedDotInternal;
		}
	}

	protected override void ResetFlowState()
	{
		MouthAnimPlayer.Stop();
		base.ResetFlowState();
		RedDotLogic.ManualControlRedDotActive(manualControl: false, redDotActive: false);
	}

	protected override void PlayTalk(int id)
	{
		MouthAnimPlayer.Stop();
		if (id < CurrentTalkItems.Count && DynamicFlowData != null && DynamicFlowData.RedDot.HasValue)
		{
			RedDotLogic.ManualControlRedDotActive(manualControl: true, DynamicFlowData.RedDot.Value);
		}
		base.PlayTalk(id);
	}

	protected override bool HandleTalkAction(Entity? entity, ITalkItem config)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		if (entity == null)
		{
			return false;
		}
		PlayAkEvent((config != null) ? config.TalkAkEvent : null);
		IsAudioLoading = false;
		if (config.Montage != null)
		{
			entity.GetComponent<NpcFlowComponent>()?.TryPlayMontage(config.Montage.ActionMontage.Path);
		}
		Nullable val = ((config.PlayVoice == true) ? ConfigPlotAudioById.GetConfig(config.TidTalk, true) : ((Nullable)null));
		if (val.HasValue)
		{
			HandleNormalAudio(val.Value, config, entity);
			return true;
		}
		if (config.UniversalTone != null)
		{
			int universalToneId = config.UniversalTone.UniversalToneId;
			int? num = (config.UniversalTone.TimberId.HasValue ? config.UniversalTone.TimberId : entity.GetComponent<NpcFlowComponent>()?.GetTimberId());
			if (num.HasValue)
			{
				Nullable config2 = ConfigInterjectionByTimberIdAndUniversalToneId.GetConfig(num.Value, universalToneId, true);
				if (config2.HasValue)
				{
					HandleInterjection(config2.Value, config, entity);
					return true;
				}
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("entity", ((ObjectBase)entity).Id);
			buffer[1] = ("timberId", num);
			buffer[2] = ("universalToneId", universalToneId);
			instance.Error((ELogModule)112, (ELogAuthor)27, "通用语气配置无法获取，策划检查配置捏", (ReadOnlySpan<(string, object)>)buffer);
		}
		string flowText = GetFlowText(config.TidTalk);
		WaitSecondsRemain = GetWaitSeconds(config);
		double num2 = WaitSecondsRemain + 0.05000000074505806;
		IsWaitForDialogueUi = true;
		UniTaskExtensions.ContinueWith(entity.GetComponent<PawnHeadInfoComponent>().SetDialogueText(flowText, (float)num2, RedDotLogic.GetRedDotActive()), (Action)(() =>
		{
			IsWaitForDialogueUi = false;
		}));
		return true;
	}

	private void HandleNormalAudio(PlotAudio audioConfig, ITalkItem config, Entity entity)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		Nullable config2 = ConfigExternalSourceSettingById.GetConfig(audioConfig.ExternalSourceSetting, true);
		BeginAudio(entity, config, (audioConfig.TailTime < 0) ? PlotModel.Instance.PlotGlobalConfig.BubbleAudioEndDelay : ((float)audioConfig.TailTime));
		int id = AudioUniqueId;
		AudioSystem instance = AudioSystem.Instance;
		ExternalSourceSetting value = config2.Value;
		string eventName = instance.parseAudioEventPath(value.BubbleEvent);
		PostEventArgs args = default;
		value = config2.Value;
		args.ExternalSourceName = value.BubbleSrc;
		args.ExternalSourceMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(audioConfig);
		args.CallbackMask = (ECallbackMask)8;
		args.CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			OnAudioCallback(id, callbackType, callbackInfo, audioConfig);
		};
		PlayEventHandle = PostBubbleAudio(eventName, args);
	}

	private void HandleInterjection(Interjection audioConfig, ITalkItem config, Entity entity)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		BeginAudio(entity, config);
		int id = AudioUniqueId;
		PlayEventHandle = PostBubbleAudio(AudioSystem.Instance.parseAudioEventPath(audioConfig.AkEvent), new PostEventArgs
		{
			CallbackMask = (ECallbackMask)8,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				OnAudioCallback(id, callbackType, callbackInfo);
			}
		});
	}

	private void BeginAudio(Entity entity, ITalkItem config, float extraDuration = 0f)
	{
		IsAudioLoading = true;
		WaitSecondsRemain = 1.0;
		AudioUniqueId++;
		AudioEntity = entity;
		AudioConfig = config;
		AudioExtraDuration = extraDuration;
	}

	private void OnAudioCallback(int id, EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo, Nullable plotAudio = null)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (id != AudioUniqueId || (int)callbackType != 3)
		{
			return;
		}
		if (IsPlayMouthAnim && plotAudio.HasValue && AudioConfig.Type == (Nullable)0)
		{
			ITalkItem? audioConfig = AudioConfig;
			ITalkItem? obj = ((audioConfig is ITalkItemDialog) ? audioConfig : null);
			if (obj == null || ((ITalkItemDialog)obj).NoMouthAnim != true)
			{
				ITalkItem? audioConfig2 = AudioConfig;
				ITalkItem? obj2 = ((audioConfig2 is ITalkItemDialog) ? audioConfig2 : null);
				if (obj2 != null)
				{
					ITalkItemStyle style = ((ITalkItemDialog)obj2).Style;
					if (((style != null) ? new Nullable(style.Type) : ((Nullable)null)) == (Nullable)0)
					{
						goto IL_00e0;
					}
				}
				MouthAnimPlayer.Play(AudioEntity, plotAudio.Value, AudioConfig.TidTalk);
			}
		}
		goto IL_00e0;
		IL_00e0:
		float duration = ((UAkDurationCallbackInfo)((callbackInfo is UAkDurationCallbackInfo) ? callbackInfo : null)).Duration;
		CallBackDuration(duration + AudioExtraDuration, AudioEntity, AudioConfig);
	}

	private int PostBubbleAudio(string eventName, PostEventArgs args)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorComp?.Owner;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return 0;
		}
		UAkComponent andPrepareAudioTarget = GetAndPrepareAudioTarget(val);
		if (andPrepareAudioTarget == null)
		{
			return AudioSystem.Instance.PostEvent(eventName, val, (Nullable)args);
		}
		return AudioSystem.Instance.PostEvent(eventName, andPrepareAudioTarget, (Nullable)args);
	}

	private UAkComponent? GetAndPrepareAudioTarget(AActor owner)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UAkComponent akComponent = AudioSystem.Instance.GetAkComponent(OneOf<AActor, USceneComponent>.op_Implicit(owner), (Nullable)FName.NAME_None, (Action<AActor, UAkComponent>)null);
		if (akComponent == null || !((UnrealObject)akComponent).IsValid())
		{
			return null;
		}
		akComponent.bEnableOcclusion = IsAudioOccludedByScene;
		return akComponent;
	}

	private void PlayAkEvent(IPostAkEventType? config)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		if (config == null)
		{
			return;
		}
		if ((int)config.Type == 0)
		{
			string akEvent = ((IPostAkEventGlobal)((config is IPostAkEventGlobal) ? config : null)).AkEvent;
			AudioController.Instance.PostEvent(akEvent, (AActor)null, (PlayResult)null, (int?)null, (FOnAkPostEventCallback)null, (bool?)null, true, "");
		}
		else if ((int)config.Type == 1)
		{
			string akEvent2 = ((IPostAkEventTargeted)((config is IPostAkEventTargeted) ? config : null)).AkEvent;
			int entityId = ((IPostAkEventTargeted)((config is IPostAkEventTargeted) ? config : null)).EntityId;
			EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			if (entityByPbDataId == null)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)27, "实体不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			}
			AActor val = ((Entity)entityByPbDataId.Entity).GetComponent<BaseActorComponent>()?.Owner;
			if (val == null || !((UnrealObject)val).IsValid())
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)27, "未能获取到该实体对应的有效Actor", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			}
			else
			{
				AudioController.Instance.PostEvent(akEvent2, val, (PlayResult)null, (int?)null, (FOnAkPostEventCallback)null, (bool?)null, true, "");
			}
		}
	}

	private void CallBackDuration(float duration, Entity entity, ITalkItem config)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		IsAudioLoading = false;
		WaitSecondsRemain = ((duration > 0f) ? TimeUtil.Instance.SetTimeSecond(duration) : 3.0);
		string flowText = GetFlowText(config.TidTalk);
		if (!StringUtils.IsEmpty(flowText))
		{
			double num = ((config.WaitTime.HasValue && config.WaitTime > 0f) ? ((double)(config.WaitTime.Value + 0.05f)) : (WaitSecondsRemain + 0.05000000074505806));
			PawnHeadInfoComponent component = entity.GetComponent<PawnHeadInfoComponent>();
			IsWaitForDialogueUi = true;
			UniTaskExtensions.ContinueWith(component.SetDialogueText(flowText, (float)num), (Action)(() =>
			{
				IsWaitForDialogueUi = false;
			}));
		}
	}

	public override void Tick(float deltaSeconds)
	{
		if (!EnableUpdate || IsWaitForDialogueUi)
		{
			return;
		}
		WaitSecondsRemain -= deltaSeconds;
		if (!(WaitSecondsRemain <= 0.0))
		{
			return;
		}
		if (IsAudioLoading)
		{
			Log.Instance.Warn((ELogModule)33, (ELogAuthor)27, "冒泡音频加载超时", default(ReadOnlySpan<(string, object)>));
			ClearAudio();
			CallBackDuration(0f, AudioEntity, AudioConfig);
		}
		else if (IsExecuteFlowEnd)
		{
			if (!IsPause)
			{
				StartFlow();
			}
			else
			{
				EnableUpdate = false;
			}
		}
		else
		{
			PlayTalk(CurrentTalkId + 1);
		}
	}

	public void ClearAudio()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		MouthAnimPlayer.Stop();
		IsAudioLoading = false;
		AudioUniqueId++;
		if (PlayEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlayEventHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 1000
			});
			PlayEventHandle = 0;
		}
	}
}
