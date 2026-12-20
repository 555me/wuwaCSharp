using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class CharacterFlowLogic
{
	private const float DEFAULT_WAIT_TIME = 3f;

	private const float DEFAULT_LOOP_TIME = 10f;

	private const int LOAD_AUDIO_TIME = 1;

	private const int BREAK_TIME = 1000;

	private readonly int EntityConfigId;

	protected readonly BaseActorComponent? ActorComp;

	protected readonly PawnHeadInfoComponent? HeadInfoComp;

	protected readonly List<IConditionBubbleData> FlowInfoList = new List<IConditionBubbleData>();

	protected readonly List<IConditionBubbleData> TempFlowInfoList = new List<IConditionBubbleData>();

	protected IConditionBubbleData? CurrentFlowInfo;

	protected List<int> EntityList = new List<int>();

	private int PlayEventHandle;

	private int AudioUniqueId;

	private Entity? AudioEntity;

	private ITalkItem? AudioConfig;

	private float AudioExtraDuration;

	private bool IsAudioLoading;

	private bool? StaticIsAudioOccludedByScene;

	private bool? StaticIsPlayMouthAnim;

	protected List<ITalkItem>? CurrentTalkItems;

	protected int CurrentTalkId;

	protected AddPlayBubble? DynamicFlowData;

	protected bool IsInsertTalk;

	private Entity? CurrentSpeakEntity;

	public bool IsPause = true;

	public bool EnableUpdate;

	protected bool IsExecuteFlowEndInternal = true;

	protected double WaitSecondsRemain;

	protected bool IsWaitForDialogueUi;

	protected bool CanPlayBubbleAudio
	{
		get
		{
			CreatureDataComponent creatureData = ActorComp.CreatureData;
			if (!creatureData.IsNpc())
			{
				return creatureData.IsMonster();
			}
			return true;
		}
	}

	public bool IsInsertPlaying => IsInsertTalk;

	protected bool IsExecuteFlowEnd
	{
		get
		{
			return IsExecuteFlowEndInternal;
		}
		set
		{
			if (IsExecuteFlowEndInternal != value)
			{
				IsExecuteFlowEndInternal = value;
				HeadInfoComp?.UpdateDialogUseState(!value);
			}
		}
	}

	public bool IsPlaying => !IsExecuteFlowEnd;

	protected bool IsAudioOccludedByScene
	{
		get
		{
			AddPlayBubble? dynamicFlowData = DynamicFlowData;
			return ((dynamicFlowData != null) ? dynamicFlowData.IsAudioOccludedByScene : ((bool?)null)) ?? (StaticIsAudioOccludedByScene == true);
		}
	}

	protected bool IsPlayMouthAnim
	{
		get
		{
			AddPlayBubble? dynamicFlowData = DynamicFlowData;
			return ((dynamicFlowData != null) ? dynamicFlowData.IsPlayMouthAnim : ((bool?)null)) ?? (StaticIsPlayMouthAnim == true);
		}
	}

	public bool IsShowDialogue()
	{
		if (!IsExecuteFlowEnd && EnableUpdate && WaitSecondsRemain > 0.0)
		{
			return !IsWaitForDialogueUi;
		}
		return false;
	}

	public CharacterFlowLogic(BaseActorComponent actorComp, BubbleComponent bubbleData)
	{
		ActorComp = actorComp;
		HeadInfoComp = ((EntityComponent)actorComp).Entity.GetComponent<PawnHeadInfoComponent>();
		TempFlowInfoList = new List<IConditionBubbleData>();
		EntityConfigId = ActorComp.CreatureData.GetPbDataId();
		if (bubbleData != null)
		{
			EntityList = bubbleData.NpcIds;
			FlowInfoList = bubbleData.Flows;
			StaticIsAudioOccludedByScene = bubbleData.IsAudioOccludedByScene;
			StaticIsPlayMouthAnim = bubbleData.IsPlayMouthAnim;
		}
	}

	public virtual void Tick(float deltaSeconds)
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

	public void StartFlow()
	{
		FindRandomFlow();
		PlayFlow();
	}

	public void StopFlow()
	{
		bool isInsertTalk = IsInsertTalk;
		IsInsertTalk = false;
		CurrentSpeakEntity = null;
		IsExecuteFlowEnd = true;
		WaitSecondsRemain = 0.0;
		List<int> list = null;
		if (isInsertTalk)
		{
			list = null;
		}
		else
		{
			list = ((DynamicFlowData == null) ? EntityList : DynamicFlowData.EntityIds);
		}
		if (list != null && list.Count >= 2)
		{
			int i = 0;
			for (int count = list.Count; i < count; i++)
			{
				Entity entity = GetEntity(list[i]);
				if (entity != null)
				{
					CharacterFlowComponent component = entity.GetComponent<CharacterFlowComponent>();
					if (entity == ((EntityComponent)ActorComp).Entity || component == null || !component.IsInsertPlaying)
					{
						component?.RemoveFlowActions();
					}
				}
			}
		}
		else
		{
			((EntityComponent)ActorComp).Entity.GetComponent<CharacterFlowComponent>()?.RemoveFlowActions();
		}
	}

	public void PlayInsertTalk(string textKey)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		CharacterFlowLogic characterFlowLogic = ((EntityComponent)ActorComp).Entity.GetComponent<CharacterFlowComponent>()?.MultiFlowMasterLogic;
		if (characterFlowLogic != null && characterFlowLogic != this)
		{
			characterFlowLogic.InterruptTalkForInsert(((EntityComponent)ActorComp).Entity);
		}
		if (IsPlaying)
		{
			StopFlow();
		}
		ClearAudio();
		ResetFlowState();
		ITalkItem item = ITalkItem.CreateFromSetValue(new ITalkItem_SetValue
		{
			Type = (ETalkItemType)0,
			TidTalk = textKey,
			PlayVoice = true
		});
		CurrentTalkItems = new List<ITalkItem> { item };
		IsInsertTalk = true;
		EnableUpdate = true;
		WaitSecondsRemain = 0.0;
		IsExecuteFlowEnd = false;
		PlayTalk(0);
	}

	public void InterruptTalkForInsert(Entity speaker)
	{
		if (!IsExecuteFlowEnd && !IsInsertTalk && CurrentSpeakEntity == speaker)
		{
			ClearAudio();
			CurrentSpeakEntity = null;
			IsWaitForDialogueUi = false;
			WaitSecondsRemain = 0.0;
		}
	}

	protected void PlayFlow()
	{
		if (CurrentFlowInfo == null && DynamicFlowData == null)
		{
			HandleFlowEnd();
		}
		else
		{
			if (!IsFlowActorsReady())
			{
				return;
			}
			IBubbleIndex val = null;
			int value = 0;
			if (DynamicFlowData != null)
			{
				val = DynamicFlowData.Flow;
				IBubbleIndex flow = DynamicFlowData.Flow;
				value = ((flow != null) ? flow.StateId : ((int?)null)).GetValueOrDefault();
			}
			else
			{
				IBubbleData flow2 = CurrentFlowInfo.Flow;
				if (flow2 != null)
				{
					val = flow2.FlowIndex;
					IBubbleIndex flowIndex = flow2.FlowIndex;
					value = ((flowIndex != null) ? flowIndex.StateId : ((int?)null)).GetValueOrDefault();
				}
			}
			if (val == null)
			{
				HandleFlowEnd();
				return;
			}
			ShowTalk randomFlow = FlowConfig.Instance.GetRandomFlow(((IFlowIndex)val).FlowListName, ((IFlowIndex)val).FlowId, ((UnrealUObject)ActorComp.Owner).GetName(), value);
			if (randomFlow != null)
			{
				CurrentTalkItems = randomFlow.TalkItems;
				IsExecuteFlowEnd = false;
				PlayTalk(0);
				TryToSendLogReport(val);
			}
			else
			{
				HandleFlowEnd();
			}
		}
	}

	protected virtual void PlayTalk(int id)
	{
		CurrentTalkId = id;
		List<ITalkItem> currentTalkItems = CurrentTalkItems;
		if (id >= currentTalkItems.Count)
		{
			HandleFlowEnd();
			return;
		}
		object obj;
		if (DynamicFlowData == null)
		{
			IConditionBubbleData? currentFlowInfo = CurrentFlowInfo;
			obj = ((currentFlowInfo != null) ? currentFlowInfo.Flow.FlowIndex : null);
		}
		else
		{
			obj = DynamicFlowData.Flow;
		}
		IBubbleIndex val = (IBubbleIndex)obj;
		List<int> list;
		if (IsInsertTalk)
		{
			list = null;
		}
		else
		{
			list = ((DynamicFlowData != null) ? DynamicFlowData.EntityIds : EntityList);
		}
		ITalkItem val2 = currentTalkItems[id];
		Entity entity = ((EntityComponent)ActorComp).Entity;
		if (list != null && list.Count >= 2)
		{
			int flowActorIndex = SimpleNpcFlowConditionChecker.GetFlowActorIndex(val2.WhoId.Value);
			if (flowActorIndex == -1)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
				buffer[1] = ("FlowName", (val != null) ? ((IFlowIndex)val).FlowListName : null);
				buffer[2] = ("FlowId", (val != null) ? new int?(((IFlowIndex)val).FlowId) : ((int?)null));
				buffer[3] = ("StateId", (val != null) ? val.StateId : ((int?)null));
				buffer[4] = ("TalkId", id);
				instance.Error((ELogModule)33, (ELogAuthor)51, "请配置演出目标", (ReadOnlySpan<(string, object)>)buffer);
				PlayTalk(id + 1);
				return;
			}
			if (flowActorIndex >= list.Count)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
				buffer2[1] = ("FlowName", (val != null) ? ((IFlowIndex)val).FlowListName : null);
				buffer2[2] = ("FlowId", (val != null) ? new int?(((IFlowIndex)val).FlowId) : ((int?)null));
				buffer2[3] = ("StateId", (val != null) ? val.StateId : ((int?)null));
				buffer2[4] = ("Index", flowActorIndex);
				instance2.Error((ELogModule)33, (ELogAuthor)51, "演出目标索引越界", (ReadOnlySpan<(string, object)>)buffer2);
				PlayTalk(id + 1);
				return;
			}
			int num = list[flowActorIndex];
			entity = GetEntity(num);
			if (entity == null)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer3 = default;
				buffer3[0] = ("MasterPbDataId", ActorComp.CreatureData.GetPbDataId());
				buffer3[1] = ("ActorPbDataId", num);
				buffer3[2] = ("FlowName", (val != null) ? ((IFlowIndex)val).FlowListName : null);
				buffer3[3] = ("FlowId", (val != null) ? new int?(((IFlowIndex)val).FlowId) : ((int?)null));
				buffer3[4] = ("StateId", (val != null) ? val.StateId : ((int?)null));
				buffer3[5] = ("Index", flowActorIndex);
				instance3.Warn((ELogModule)33, (ELogAuthor)51, "播放多人冒泡时找不到演员,停止冒泡", (ReadOnlySpan<(string, object)>)buffer3);
				HandleFlowEnd();
				return;
			}
			if (entity != ((EntityComponent)ActorComp).Entity)
			{
				CharacterFlowComponent component = entity.GetComponent<CharacterFlowComponent>();
				if (component != null && component.IsInsertPlaying)
				{
					PlayTalk(id + 1);
					return;
				}
			}
			if (entity != ((EntityComponent)ActorComp).Entity)
			{
				CharacterFlowComponent component2 = entity.GetComponent<CharacterFlowComponent>();
				if (component2 != null)
				{
					component2.MultiFlowMasterLogic = this;
				}
			}
		}
		CurrentSpeakEntity = entity;
		if (HandleTalkAction(entity, val2))
		{
			IsExecuteFlowEnd = false;
			if (WaitSecondsRemain <= 0.0)
			{
				WaitSecondsRemain = GetWaitSeconds(val2);
			}
		}
		else
		{
			PlayTalk(id + 1);
		}
	}

	protected virtual bool HandleTalkAction(Entity entity, ITalkItem config)
	{
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		if (entity == null)
		{
			return false;
		}
		if (CanPlayBubbleAudio)
		{
			PlayAkEvent((config != null) ? config.TalkAkEvent : null);
		}
		IsAudioLoading = false;
		if (config.Montage != null)
		{
			entity.GetComponent<NpcFlowComponent>()?.TryPlayMontage(config.Montage.ActionMontage.Path);
		}
		if (CanPlayBubbleAudio)
		{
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
				instance.Error((ELogModule)115, (ELogAuthor)27, "通用语气配置无法获取，策划检查配置捏", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		bool result = false;
		string flowText = GetFlowText(config.TidTalk);
		if (flowText != null)
		{
			result = true;
			WaitSecondsRemain = GetWaitSeconds(config);
			double num2 = WaitSecondsRemain + 0.05000000074505806;
			IsWaitForDialogueUi = true;
			PawnHeadInfoComponent component = entity.GetComponent<PawnHeadInfoComponent>();
			if (component != null)
			{
				UniTaskExtensions.ContinueWith<bool>(component.SetDialogueText(flowText, (float)num2, GetDialogueRedDot()), (Func<bool>)(() => IsWaitForDialogueUi = false));
			}
		}
		return result;
	}

	protected virtual bool GetDialogueRedDot()
	{
		return false;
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
		if (id == AudioUniqueId && (int)callbackType == 3)
		{
			PlayMouthAnim(AudioEntity, AudioConfig, plotAudio);
			float duration = ((UAkDurationCallbackInfo)((callbackInfo is UAkDurationCallbackInfo) ? callbackInfo : null)).Duration;
			CallBackDuration(duration + AudioExtraDuration, AudioEntity, AudioConfig);
		}
	}

	protected virtual void PlayMouthAnim(Entity entity, ITalkItem config, Nullable plotAudio)
	{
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

	public virtual void ClearAudio()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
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

	protected void HandleFlowEnd()
	{
		IsExecuteFlowEnd = true;
		IsWaitForDialogueUi = false;
		if (IsInsertTalk)
		{
			IsInsertTalk = false;
			WaitSecondsRemain = 0.0;
			ResetFlowState();
			return;
		}
		if (DynamicFlowData != null)
		{
			WaitSecondsRemain = ((float?)DynamicFlowData.WaitTime) ?? 10f;
			DynamicFlowActorInfo dynamicFlowActorInfo = new DynamicFlowActorInfo();
			dynamicFlowActorInfo.PbDataId = ActorComp.CreatureData.GetPbDataId();
			dynamicFlowActorInfo.CreatureId = ActorComp.CreatureData.GetCreatureDataId();
			DynamicFlowController.Instance.GetDynamicFlowByMasterActorInfo(dynamicFlowActorInfo).Callback?.Invoke();
		}
		else if (CurrentFlowInfo != null)
		{
			IBubbleData flow = CurrentFlowInfo.Flow;
			float num = 10f;
			if (flow != null && flow.WaitTime != 0)
			{
				num = flow.WaitTime;
			}
			WaitSecondsRemain = num;
		}
		ResetFlowState();
	}

	protected virtual void ResetFlowState()
	{
		CurrentTalkItems = null;
		CurrentTalkId = 0;
		CurrentSpeakEntity = null;
		CurrentFlowInfo = null;
		DynamicFlowData = null;
	}

	protected void FindRandomFlow()
	{
		if (FindDynamicFlow())
		{
			return;
		}
		TempFlowInfoList.Clear();
		CurrentFlowInfo = null;
		foreach (IConditionBubbleData flowInfo in FlowInfoList)
		{
			if (LevelGeneralController.Instance.CheckConditionNew(flowInfo.Condition, ActorComp.Owner, EntityContext.Create(((ObjectBase)((EntityComponent)ActorComp).Entity).Id)))
			{
				TempFlowInfoList.Add(flowInfo);
			}
		}
		CurrentFlowInfo = ObjectUtils.GetRandomArrayItem<IConditionBubbleData>((IList<IConditionBubbleData>)TempFlowInfoList);
	}

	public void ResetWaitTime()
	{
		WaitSecondsRemain = 0.0;
	}

	public bool HasValidFlow()
	{
		return FlowInfoList.Count > 0;
	}

	protected Entity? GetEntity(int pbDataId)
	{
		return (Entity?)(object)CreatureModel.Instance.GetEntityByPbDataId(pbDataId)?.Entity;
	}

	protected float GetWaitSeconds(ITalkItem config, float offset = 0f)
	{
		return (config.WaitTime ?? 3f) + offset;
	}

	protected string? GetFlowText(string? textId)
	{
		if (!string.IsNullOrEmpty(textId))
		{
			return PublicUtil.Instance.GetFlowConfigLocalText(textId);
		}
		return null;
	}

	private void TryToSendLogReport(IBubbleIndex flowIndex)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		PlayFlowLogData playFlowLogData = new PlayFlowLogData();
		playFlowLogData.i_bubble_type = ((DynamicFlowData == null) ? 1 : 2);
		playFlowLogData.s_flow_file = ((IFlowIndex)flowIndex).FlowListName;
		playFlowLogData.i_flow_id = ((IFlowIndex)flowIndex).FlowId;
		playFlowLogData.i_flow_status_id = flowIndex.StateId.GetValueOrDefault();
		playFlowLogData.i_config_id = EntityConfigId;
		playFlowLogData.i_area_id = AreaModel.Instance.GetCurrentAreaId();
		Area value = AreaModel.Instance.AreaInfo.Value;
		playFlowLogData.i_father_area_id = value.Father;
		Vector actorLocationProxy = Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy;
		playFlowLogData.f_pos_x = (float)actorLocationProxy.X;
		playFlowLogData.f_pos_y = (float)actorLocationProxy.Y;
		playFlowLogData.f_pos_z = (float)actorLocationProxy.Z;
		LogReportController.Instance.LogReport(playFlowLogData);
	}

	public void HideDialogueText()
	{
		IsWaitForDialogueUi = false;
		HeadInfoComp?.HideDialogueText();
	}

	public bool HasDynamicFlow()
	{
		return DynamicFlowData != null;
	}

	protected bool FindDynamicFlow()
	{
		DynamicFlowActorInfo dynamicFlowActorInfo = new DynamicFlowActorInfo();
		dynamicFlowActorInfo.PbDataId = ActorComp.CreatureData.GetPbDataId();
		dynamicFlowActorInfo.CreatureId = ActorComp.CreatureData.GetCreatureDataId();
		CharacterDynamicFlowData dynamicFlowByMasterActorInfo = DynamicFlowController.Instance.GetDynamicFlowByMasterActorInfo(dynamicFlowActorInfo);
		DynamicFlowData = dynamicFlowByMasterActorInfo?.BubbleData;
		if (dynamicFlowByMasterActorInfo == null)
		{
			return false;
		}
		return true;
	}

	protected bool IsFlowActorsReady()
	{
		List<int> list = null;
		list = ((DynamicFlowData == null) ? EntityList : DynamicFlowData.EntityIds);
		if (list == null || list.Count == 0)
		{
			BaseActorComponent? actorComp = ActorComp;
			if (actorComp == null)
			{
				return false;
			}
			return ((EntityComponent)actorComp).Entity.IsInit;
		}
		foreach (int item in list)
		{
			EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(item);
			if (entityByPbDataId == null || !entityByPbDataId.IsInit)
			{
				return false;
			}
		}
		return true;
	}
}
