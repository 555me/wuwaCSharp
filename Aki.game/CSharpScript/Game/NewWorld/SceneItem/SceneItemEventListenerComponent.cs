using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.MechanismTimeline;
using CSharpScript.Game.Module.MechanismTimeline.MechanismEvent;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemEventListenerComponent : EntityComponent
{
	private const string SERVER_DATA = "ListenerComponentPb";

	private LevelTagComponent? TagComponent;

	private BaseActorComponent? ActorComponent;

	private CreatureDataComponent? CreatureDataComponent;

	private readonly WeakMap<UMovieSceneSequencePlayer, WeakReference<UMovieSceneSequencePlayer>> SeqPlayerToWeak = new WeakMap<UMovieSceneSequencePlayer, WeakReference<UMovieSceneSequencePlayer>>();

	private readonly Dictionary<string, Dictionary<string, IMechanismEventInfo>> EventConfigMap = new Dictionary<string, Dictionary<string, IMechanismEventInfo>>();

	private readonly Dictionary<WeakReference<UMovieSceneSequencePlayer>, Dictionary<string, MechanismEventBase>> EventStateMap = new Dictionary<WeakReference<UMovieSceneSequencePlayer>, Dictionary<string, MechanismEventBase>>();

	private readonly Dictionary<WeakReference<UMovieSceneSequencePlayer>, List<string>> ExecutedEventMap = new Dictionary<WeakReference<UMovieSceneSequencePlayer>, List<string>>();

	private readonly Dictionary<WeakReference<UMovieSceneSequencePlayer>, string> SeqPlayerToGuid = new Dictionary<WeakReference<UMovieSceneSequencePlayer>, string>();

	private readonly Dictionary<string, List<ISceneItemSeqEventCbType>> SeqEventsConfig = new Dictionary<string, List<ISceneItemSeqEventCbType>>();

	private int PbDataId;

	private long ContextId;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		CreateEntityData p = args.GetP1<CreateEntityData>();
		object? param = p.GetParam<SceneItemEventListenerComponent>();
		SceneItemEventListenerComponent val = (SceneItemEventListenerComponent)((param is SceneItemEventListenerComponent) ? param : null);
		PbDataId = p.PbDataId;
		if (((val != null) ? val.Events : null) != null)
		{
			foreach (ISceneItemEventConfig @event in val.Events)
			{
				if (@event.SequenceEvents == null)
				{
					continue;
				}
				foreach (ISceneItemSequenceEventData sequenceEvent in @event.SequenceEvents)
				{
					List<ISceneItemSeqEventCbType> list = new List<ISceneItemSeqEventCbType>();
					Dictionary<string, IMechanismEventInfo> dictionary = new Dictionary<string, IMechanismEventInfo>();
					foreach (ISceneItemSeqEventCbType eventCallback in sequenceEvent.EventCallbacks)
					{
						MechanismEventInfo value = new MechanismEventInfo
						{
							Info = eventCallback,
							SeqGuid = sequenceEvent.SeqGuid
						};
						dictionary[eventCallback.EventName] = value;
						if ((int)eventCallback.Type == 1)
						{
							list.Add(eventCallback);
						}
					}
					EventConfigMap[sequenceEvent.SeqPath] = dictionary;
					SeqEventsConfig[sequenceEvent.SeqGuid] = list;
				}
			}
		}
		TagComponent = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		ActorComponent = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		CreatureDataComponent = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		CreatureDataComponent? creatureDataComponent = CreatureDataComponent;
		object obj;
		if (creatureDataComponent == null)
		{
			obj = null;
		}
		else
		{
			Dictionary<string, EntityComponentPb> componentDataMap = creatureDataComponent.ComponentDataMap;
			if (componentDataMap == null)
			{
				obj = null;
			}
			else
			{
				EntityComponentPb? valueOrDefault = componentDataMap.GetValueOrDefault("ListenerComponentPb");
				obj = ((valueOrDefault != null) ? valueOrDefault.ListenerComponentPb : null);
			}
		}
		SceneItemEventListenerComponentPb val2 = (SceneItemEventListenerComponentPb)obj;
		if (val2 != null)
		{
			ContextId = val2.ContextId;
		}
		return true;
	}

	protected override bool OnStart()
	{
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneInteractionSequencePlay, (Delegate)new Action<int, UMovieSceneSequencePlayer>(OnSequencePlay));
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneInteractionSequenceOver, (Delegate)new Action<int, UMovieSceneSequencePlayer>(OnSequenceOver));
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneInteractionSequencePlay, (Delegate)new Action<int, UMovieSceneSequencePlayer>(OnSequencePlay));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnSceneInteractionSequenceOver, (Delegate)new Action<int, UMovieSceneSequencePlayer>(OnSequenceOver));
		foreach (Dictionary<string, MechanismEventBase> value in EventStateMap.Values)
		{
			foreach (MechanismEventBase value2 in value.Values)
			{
				value2.End();
				value2.Dispose();
			}
		}
		EventConfigMap.Clear();
		EventStateMap.Clear();
		ExecutedEventMap.Clear();
		SeqPlayerToGuid.Clear();
		SeqEventsConfig.Clear();
		TagComponent = null;
		ActorComponent = null;
		return true;
	}

	private void OnSequencePlay(int handleId, UMovieSceneSequencePlayer seqPlayer)
	{
		WeakReference<UMovieSceneSequencePlayer> orAddWeakSequencePlayer = GetOrAddWeakSequencePlayer(seqPlayer);
		if (!ExecutedEventMap.TryGetValue(orAddWeakSequencePlayer, out List<string> value))
		{
			value = new List<string>();
			ExecutedEventMap[orAddWeakSequencePlayer] = value;
		}
		else
		{
			value.Clear();
		}
	}

	private void OnSequenceOver(int handleId, UMovieSceneSequencePlayer seqPlayer)
	{
		WeakReference<UMovieSceneSequencePlayer> orAddWeakSequencePlayer = GetOrAddWeakSequencePlayer(seqPlayer);
		ClearEventStateObjOnSeqOver(orAddWeakSequencePlayer);
		ExecuteMissingEventOnSeqOver(orAddWeakSequencePlayer, handleId);
	}

	private void ClearEventStateObjOnSeqOver(WeakReference<UMovieSceneSequencePlayer> sequencePlayerWeakRef)
	{
		if (!EventStateMap.TryGetValue(sequencePlayerWeakRef, out Dictionary<string, MechanismEventBase> value))
		{
			return;
		}
		foreach (MechanismEventBase value2 in value.Values)
		{
			value2.End();
			value2.Dispose();
		}
		value.Clear();
		EventStateMap.Remove(sequencePlayerWeakRef);
	}

	private void ExecuteMissingEventOnSeqOver(WeakReference<UMovieSceneSequencePlayer> sequencePlayerWeakRef, int handleId)
	{
		if (!ExecutedEventMap.TryGetValue(sequencePlayerWeakRef, out List<string> value))
		{
			return;
		}
		if (!SeqPlayerToGuid.TryGetValue(sequencePlayerWeakRef, out string value2))
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)19, "SceneItemEventListenerComponent.ExecuteMissingEventOnSeqOver:找不到Sequence的Guid", new ReadOnlySpan<(string, object)>(("PbDataId", (object)PbDataId)));
		}
		else
		{
			if (!SeqEventsConfig.TryGetValue(value2, out List<ISceneItemSeqEventCbType> value3) || value3.Count == 0)
			{
				return;
			}
			foreach (ISceneItemSeqEventCbType item in value3)
			{
				if (!value.Contains(item.EventName))
				{
					MechanismEventInfo eventInfo = new MechanismEventInfo
					{
						Info = item,
						SeqGuid = value2
					};
					MechanismEventLevelPrefabContext context = new MechanismEventLevelPrefabContext(PbDataId, handleId);
					MechanismEventBase eventObj = GetEventObj(sequencePlayerWeakRef, eventInfo, (EMechanismEventExecuteType)0, context);
					if (eventObj != null)
					{
						eventObj.Trigger();
						value.Add(item.EventName);
					}
				}
			}
		}
	}

	public int GetPlayerId()
	{
		return CreatureDataComponent.GetPlayerId();
	}

	public long GetCreatureDataId()
	{
		return CreatureDataComponent.GetCreatureDataId();
	}

	public void ExecuteEvent(UMovieSceneSequencePlayer sequencePlayer, string eventType, string eventName, EMechanismEventExecuteType executeType, MechanismEventContext context)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Invalid comparison between Unknown and I4
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Expected I4, but got Unknown
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		string pathName = UKismetSystemLibrary.GetPathName((UObject)(object)sequencePlayer.Sequence);
		if (StringUtils.IsBlank(pathName) || pathName == "None")
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("pbDataId", PbDataId);
			buffer[1] = ("eventType", eventType);
			buffer[2] = ("eventName", eventName);
			instance.Error((ELogModule)74, (ELogAuthor)19, "SceneItemEventListenerComponent.ExecuteEvent:找不到SequencePath", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!EventConfigMap.TryGetValue(pathName, out Dictionary<string, IMechanismEventInfo> value) || !value.TryGetValue(eventName, out var value2))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("pbDataId", PbDataId);
			buffer2[1] = ("sequencePath", pathName);
			buffer2[2] = ("eventType", eventType);
			buffer2[3] = ("eventName", eventName);
			instance2.Error((ELogModule)74, (ELogAuthor)19, "SceneItemEventListenerComponent.ExecuteEvent:找不到事件配置", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		ISceneItemSeqEventCbType info = value2.Info;
		if (eventType != EActionExtensions.ToEnumString(info.Action.Name))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
			buffer3[0] = ("pbDataId", PbDataId);
			buffer3[1] = ("sequencePath", pathName);
			buffer3[2] = ("eventType", eventType);
			buffer3[3] = ("eventName", eventName);
			instance3.Error((ELogModule)74, (ELogAuthor)19, "SceneItemEventListenerComponent.ExecuteEvent:事件类型不相同，配置有误", (ReadOnlySpan<(string, object)>)buffer3);
			return;
		}
		if ((int)info.Type == 1 && (int)executeType != 0)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer4 = default;
			buffer4[0] = ("pbDataId", PbDataId);
			buffer4[1] = ("sequencePath", pathName);
			buffer4[2] = ("eventType", eventType);
			buffer4[3] = ("eventName", eventName);
			buffer4[4] = ("executeType", executeType);
			instance4.Error((ELogModule)74, (ELogAuthor)19, "SceneItemEventListenerComponent.ExecuteEvent:执行事件错误，事件配置中不为ANS", (ReadOnlySpan<(string, object)>)buffer4);
			return;
		}
		if ((int)info.Type == 0 && (int)executeType == 0)
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer5 = default;
			buffer5[0] = ("pbDataId", PbDataId);
			buffer5[1] = ("sequencePath", pathName);
			buffer5[2] = ("eventType", eventType);
			buffer5[3] = ("eventName", eventName);
			buffer5[4] = ("executeType", executeType);
			instance5.Error((ELogModule)74, (ELogAuthor)19, "SceneItemEventListenerComponent.ExecuteEvent:执行事件错误，事件配置中不为AN", (ReadOnlySpan<(string, object)>)buffer5);
			return;
		}
		WeakReference<UMovieSceneSequencePlayer> orAddWeakSequencePlayer = GetOrAddWeakSequencePlayer(sequencePlayer);
		SeqPlayerToGuid[orAddWeakSequencePlayer] = value2.SeqGuid;
		MechanismEventBase eventObj = GetEventObj(orAddWeakSequencePlayer, value2, executeType, context);
		if (eventObj == null)
		{
			return;
		}
		switch ((int)executeType)
		{
		case 0:
		{
			eventObj.Trigger();
			if (ExecutedEventMap.TryGetValue(orAddWeakSequencePlayer, out List<string> value3))
			{
				value3.Add(eventName);
			}
			break;
		}
		case 1:
			eventObj.Start();
			break;
		case 2:
			eventObj.Tick();
			break;
		case 3:
			eventObj.End();
			DestroyEventObj(orAddWeakSequencePlayer, value2, executeType);
			break;
		}
	}

	private WeakReference<UMovieSceneSequencePlayer> GetOrAddWeakSequencePlayer(UMovieSceneSequencePlayer sequencePlayer)
	{
		WeakReference<UMovieSceneSequencePlayer> weakReference = default;
		if (!SeqPlayerToWeak.TryGetValue(sequencePlayer, ref weakReference))
		{
			weakReference = new WeakReference<UMovieSceneSequencePlayer>(sequencePlayer);
			SeqPlayerToWeak.Set(sequencePlayer, weakReference);
		}
		return weakReference;
	}

	private MechanismEventBase? GetEventObj(WeakReference<UMovieSceneSequencePlayer> sequencePlayer, IMechanismEventInfo eventInfo, EMechanismEventExecuteType executeType, MechanismEventContext context)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected I4, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		EAction name = eventInfo.Info.Action.Name;
		MechanismEventCenter.EventBaseConstructor eventClass = MechanismEventCenter.Instance.GetEventClass(name);
		if (eventClass == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", PbDataId);
			buffer[1] = ("sequence", eventInfo.SeqGuid);
			buffer[2] = ("eventType", name);
			buffer[3] = ("eventName", eventInfo.Info.EventName);
			instance.Error((ELogModule)119, (ELogAuthor)19, "SceneItemEventListenerComponent.GetEventObj,机关时间轴事件未定义", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		bool eventIsServerAction = MechanismEventCenter.Instance.GetEventIsServerAction(name);
		MechanismEventBase value = null;
		switch ((int)executeType)
		{
		case 0:
			value = eventClass(eventInfo, context, this, eventIsServerAction);
			break;
		case 1:
		{
			if (!EventStateMap.TryGetValue(sequencePlayer, out Dictionary<string, MechanismEventBase> value3))
			{
				value3 = new Dictionary<string, MechanismEventBase>();
				EventStateMap[sequencePlayer] = value3;
			}
			value = eventClass(eventInfo, context, this, eventIsServerAction);
			value3[eventInfo.Info.EventName] = value;
			break;
		}
		case 2:
		case 3:
		{
			if (!EventStateMap.TryGetValue(sequencePlayer, out Dictionary<string, MechanismEventBase> value2))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", PbDataId);
				buffer2[1] = ("sequence", eventInfo.SeqGuid);
				instance2.Error((ELogModule)119, (ELogAuthor)19, "SceneItemEventListenerComponent.GetEventObj,通过sequencePlayer获取EventStates失败", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				value2.TryGetValue(eventInfo.Info.EventName, out value);
			}
			break;
		}
		}
		return value;
	}

	private bool DestroyEventObj(WeakReference<UMovieSceneSequencePlayer> sequencePlayer, IMechanismEventInfo eventInfo, EMechanismEventExecuteType executeType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		if ((int)executeType != 3)
		{
			return false;
		}
		if (!EventStateMap.TryGetValue(sequencePlayer, out Dictionary<string, MechanismEventBase> value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", PbDataId);
			buffer[1] = ("sequence", eventInfo.SeqGuid);
			buffer[2] = ("eventType", eventInfo.Info.Action.Name);
			buffer[3] = ("eventName", eventInfo.Info.EventName);
			instance.Error((ELogModule)119, (ELogAuthor)19, "SceneItemEventListenerComponent.DestroyEventObj,通过sequencePlayer获取EventStates失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!value.TryGetValue(eventInfo.Info.EventName, out var value2))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", PbDataId);
			buffer2[1] = ("sequence", eventInfo.SeqGuid);
			buffer2[2] = ("eventType", eventInfo.Info.Action.Name);
			buffer2[3] = ("eventName", eventInfo.Info.EventName);
			instance2.Error((ELogModule)119, (ELogAuthor)19, "SceneItemEventListenerComponent.DestroyEventObj,通过sequencePlayer获取EventObj失败", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		value2.Dispose();
		return value.Remove(eventInfo.Info.EventName);
	}

	public void AddTags(IList<int> tagIds)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		foreach (int tagId in tagIds)
		{
			Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(tagId);
			if (gameplayTagById.HasValue)
			{
				string reason = $"SceneItemEventListenerComponent_{PbDataId}_AddTag";
				TagComponent?.AddServerTagByIdLocal(GameplayTagExtensions.TagId(gameplayTagById.Value), reason);
			}
		}
	}

	public void RemoveTags(IList<int> tagIds)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		foreach (int tagId in tagIds)
		{
			Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(tagId);
			if (gameplayTagById.HasValue)
			{
				string reason = $"SceneItemEventListenerComponent_{PbDataId}_AddTag";
				TagComponent?.RemoveServerTagByIdLocal(GameplayTagExtensions.TagId(gameplayTagById.Value), reason);
			}
		}
	}

	public int CreateBullet(SeqEventFireBullet param, string eventName)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle sceneBulletOwner = BulletController.Instance.GetSceneBulletOwner();
		if (sceneBulletOwner == null || !sceneBulletOwner.IsInit)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "Bullet生成错误, 找不到场景子弹owner", new ReadOnlySpan<(string, object)>(("EntityID", (object)(long)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return 0;
		}
		return ((ObjectBase)(BulletController.Instance.CreateBulletCustomTarget((Entity?)(object)sceneBulletOwner.Entity, param.BulletId.ToString(), ActorComponent?.ActorTransform, new BulletController.BulletCreateParams(), ContextId)?)).Id ?? 0;
	}

	public void DestroyBullet(int bulletEntityId)
	{
		BulletController.Instance.DestroyBullet(bulletEntityId, summonChild: false);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemEventListenerComponent sceneItemEventListenerComponent = (SceneItemEventListenerComponent)(object)componentTemplate;
		if (sceneItemEventListenerComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (sceneItemEventListenerComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (sceneItemEventListenerComponent.CreatureDataComponent == null)
		{
			CreatureDataComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComponent), "CreatureDataComponent"))
		{
			return false;
		}
		if (sceneItemEventListenerComponent.SeqPlayerToWeak != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<UMovieSceneSequencePlayer, WeakReference<UMovieSceneSequencePlayer>>(SeqPlayerToWeak), "SeqPlayerToWeak"))
		{
			return false;
		}
		if (sceneItemEventListenerComponent.EventConfigMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EventConfigMap), "EventConfigMap"))
		{
			return false;
		}
		if (sceneItemEventListenerComponent.EventStateMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EventStateMap), "EventStateMap"))
		{
			return false;
		}
		if (sceneItemEventListenerComponent.ExecutedEventMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ExecutedEventMap), "ExecutedEventMap"))
		{
			return false;
		}
		if (sceneItemEventListenerComponent.SeqPlayerToGuid != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SeqPlayerToGuid), "SeqPlayerToGuid"))
		{
			return false;
		}
		if (sceneItemEventListenerComponent.SeqEventsConfig != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SeqEventsConfig), "SeqEventsConfig"))
		{
			return false;
		}
		PbDataId = sceneItemEventListenerComponent.PbDataId;
		ContextId = sceneItemEventListenerComponent.ContextId;
		return true;
	}
}
