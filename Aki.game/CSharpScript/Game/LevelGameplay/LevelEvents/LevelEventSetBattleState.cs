using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Common.Component;
using Google.Protobuf;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetBattleState(int id) : LevelEventBase(id)
{
	private readonly List<TimerHandle> DelayTaskIds = new List<TimerHandle>();

	private int TotalTaskNum;

	private int FinishTaskNum;

	private ISendBattleStateType? StateOption;

	private NotifyData? NotifyData;

	private TimerHandle? TimerId;

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		SetBattleState val = (SetBattleState)(object)((inParams is SetBattleState) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)34, "LevelEventSetBattleState 参数不合法", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		StateOption = val.StateOption;
		ISendBattleStateType stateOption = StateOption;
		ISetBattleTag val2 = (ISetBattleTag)(object)((stateOption is ISetBattleTag) ? stateOption : null);
		if (val2 == null)
		{
			INotifyMonsterPerception val3 = (INotifyMonsterPerception)(object)((stateOption is INotifyMonsterPerception) ? stateOption : null);
			if (val3 == null)
			{
				INotifyMonsterPlayStandbyTags val4 = (INotifyMonsterPlayStandbyTags)(object)((stateOption is INotifyMonsterPlayStandbyTags) ? stateOption : null);
				if (val4 != null)
				{
					NotifyMonsterStandByTags(val4, context);
				}
			}
			else
			{
				NotifyMonsterPerception(val3);
			}
			return;
		}
		if (val2.SetTags == null || val2.SetTags.Count == 0)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)34, "LevelEventSetBattleState 未配置具体操作对象", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		List<int> list = new List<int>();
		foreach (ISetEntityTag setTag in val2.SetTags)
		{
			list.Add(setTag.EntityId);
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(setTag.EntityId);
			if (setTag.BeforeHide == true && entityByPbDataId != null)
			{
				WorldEntity? entity = entityByPbDataId.Entity;
				if (entity != null)
				{
					((Entity)entity).GetComponent<BaseTagComponent>()?.AddTag(GameplayTagDefine.EGameplayTagId["怪物.common.关卡.无音区专用.怪物首次出场"]);
				}
			}
		}
		CreateWaitEntityTask(list);
		Log.Instance.Info((ELogModule)10, (ELogAuthor)34, "LevelEventSetBattleState CreateWaitEntityTask", new ReadOnlySpan<(string, object)>(("EntityIds", (object)list)));
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		ESetBattleStateType type = StateOption.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				NotifyGatherToEntity(NotifyData);
			}
		}
		else
		{
			SetBattleTag();
		}
	}

	private void SetBattleTag()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected Obj, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected Obj, but got Unknown
		ISendBattleStateType? stateOption = StateOption;
		ISetBattleTag val = (ISetBattleTag)(object)((stateOption is ISetBattleTag) ? stateOption : null);
		TotalTaskNum = val.SetTags.Count;
		foreach (ISetEntityTag entityTag in val.SetTags)
		{
			EntityHandle handle = CreatureModel.Instance.GetEntityByPbDataId(entityTag.EntityId);
			EntityHandle entityHandle = handle;
			if (entityHandle == null || !entityHandle.IsInit)
			{
				FinishTaskNum++;
				continue;
			}
			string tagName = entityTag.GameplayTag;
			float? delayTime = entityTag.DelayTime;
			ESetEntityTagType setType = entityTag.SetType;
			if ((int)setType != 0)
			{
				if ((int)setType != 1)
				{
					continue;
				}
				if (delayTime.HasValue && delayTime > 0f)
				{
					DelayTaskIds.Add(TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						RemoveTag(entityTag.EntityId, handle, tagName);
					}), delayTime.Value * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f));
				}
				else
				{
					RemoveTag(entityTag.EntityId, handle, tagName);
				}
			}
			else if (delayTime.HasValue && delayTime > 0f)
			{
				DelayTaskIds.Add(TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
				{
					AddTag(entityTag.EntityId, handle, tagName);
				}), delayTime.Value * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f));
			}
			else
			{
				AddTag(entityTag.EntityId, handle, tagName);
			}
		}
		if (FinishTaskNum >= TotalTaskNum)
		{
			FinishExecute(value: true);
		}
	}

	private void AddTag(int pbDataId, EntityHandle handle, string tagName)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityId", pbDataId);
		buffer[1] = ("TagName", tagName);
		instance.Info((ELogModule)10, (ELogAuthor)34, "LevelEventSetBattleState AddTag", (ReadOnlySpan<(string, object)>)buffer);
		BaseTagComponent component = ((Entity)handle.Entity).GetComponent<BaseTagComponent>();
		if (component != null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", pbDataId);
			buffer2[1] = ("TagName", tagName);
			instance2.Info((ELogModule)10, (ELogAuthor)34, "LevelEventSetBattleState AddTagByName", (ReadOnlySpan<(string, object)>)buffer2);
			component.AddTag(GameplayTagUtils.GetTagIdByName(tagName));
			FinishTaskNum++;
			if (FinishTaskNum >= TotalTaskNum)
			{
				FinishExecute(value: true);
			}
		}
		else
		{
			FinishExecute(value: false);
		}
	}

	private void RemoveTag(int pbDataId, EntityHandle handle, string tagName)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityId", pbDataId);
		buffer[1] = ("TagName", tagName);
		instance.Info((ELogModule)10, (ELogAuthor)34, "LevelEventSetBattleState RemoveTag", (ReadOnlySpan<(string, object)>)buffer);
		BaseTagComponent component = ((Entity)handle.Entity).GetComponent<BaseTagComponent>();
		if (component != null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", pbDataId);
			buffer2[1] = ("TagName", tagName);
			instance2.Info((ELogModule)10, (ELogAuthor)34, "LevelEventSetBattleState RemoveTagByName", (ReadOnlySpan<(string, object)>)buffer2);
			component.RemoveTag(GameplayTagUtils.GetTagIdByName(tagName));
			FinishTaskNum++;
			if (FinishTaskNum >= TotalTaskNum)
			{
				FinishExecute(value: true);
			}
		}
		else
		{
			FinishExecute(value: false);
		}
	}

	private void NotifyMonsterPerception(INotifyMonsterPerception stateOption)
	{
		List<AiController> list = new List<AiController>();
		List<int> list2 = new List<int>();
		foreach (int entityId in stateOption.EntityIds)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			if (entityByPbDataId == null || !entityByPbDataId.Valid)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)32, "被通知Entity不合法", new ReadOnlySpan<(string, object)>(("ID", (object)entityId)));
				FinishExecute(value: false);
				return;
			}
			CharacterAiComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<CharacterAiComponent>();
			if (component == null || !((EntityComponent)component).Valid)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)32, "被通知Entity没有AIComponent", new ReadOnlySpan<(string, object)>(("ID", (object)entityId)));
				FinishExecute(value: false);
				return;
			}
			list.Add(component.AiController);
			list2.Add(entityId);
		}
		NotifyData = new NotifyData();
		NotifyData.Entities = list;
		IBattleStatePerceptionBehaviorType perceptionBehaviorOption = stateOption.PerceptionBehaviorOption;
		IPerceptionNotifyGatherToEntity val = (IPerceptionNotifyGatherToEntity)(object)((perceptionBehaviorOption is IPerceptionNotifyGatherToEntity) ? perceptionBehaviorOption : null);
		if (val == null)
		{
			if (perceptionBehaviorOption is IPerceptionNotifyGatherToPlayer)
			{
				NotifyData.Target = Global.BaseCharacter.CharacterActorComponent;
				CreateWaitEntityTask(list2);
			}
			return;
		}
		EntityHandle entityByPbDataId2 = CreatureModel.Instance.GetEntityByPbDataId(val.EntityId);
		if (entityByPbDataId2 == null || !entityByPbDataId2.Valid)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)34, "中心实体不合法", new ReadOnlySpan<(string, object)>(("ID", (object)val.EntityId)));
			FinishExecute(value: false);
			return;
		}
		BaseActorComponent component2 = ((Entity)entityByPbDataId2.Entity).GetComponent<BaseActorComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)34, "未能获取到该实体对应的有效Actor", new ReadOnlySpan<(string, object)>(("entityId", (object)val.EntityId)));
			FinishExecute(value: false);
		}
		else
		{
			NotifyData.Target = component2;
			list2.Add(val.EntityId);
			CreateWaitEntityTask(list2);
		}
	}

	private void NotifyGatherToEntity(NotifyData data)
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		foreach (AiController entity in data.Entities)
		{
			if (!((EntityComponent)entity.CharActorComp).Entity.IsInit)
			{
				return;
			}
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("qianxing_notify_interval");
		CharacterActorComponent actorComp = Global.BaseCharacter.CharacterActorComponent;
		CharacterActorComponent characterActorComponent = actorComp;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "[NotifyGatherToEntity] 获取不到BaseCharacter的CharacterActorComponent，无法通知怪物靠近", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			data.Entities.Sort((AiController a, AiController b) =>
			{
				double num = Vector.DistSquared(actorComp.ActorLocationProxy, a.CharActorComp.ActorLocationProxy);
				double num2 = Vector.DistSquared(actorComp.ActorLocationProxy, b.CharActorComp.ActorLocationProxy);
				return (int)(num - num2);
			});
		}
		int currentIndex = 0;
		if (data.Entities.Count == 1)
		{
			TimerId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				data.Entities[currentIndex++].AiPerceptionEvents.ForceTriggerSceneItemDestroyEvent(data.Target.Owner);
			}), (float)intConfig.Value, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			TimerId = TimerSystem.GameplayTimeInstance.Loop((TTimerAction)((float _) =>
			{
				data.Entities[currentIndex++].AiPerceptionEvents.ForceTriggerSceneItemDestroyEvent(data.Target.Owner);
			}), (float)intConfig.Value, data.Entities.Count, 1f, (Stat)null, (string)null, true);
		}
	}

	private void NotifyMonsterStandByTags(INotifyMonsterPlayStandbyTags config, GeneralContext context)
	{
		if (!(context is EntityContext entityContext))
		{
			FinishExecute(value: true);
			return;
		}
		Entity val = EntitySystem.Instance.Get(entityContext.EntityId.Value);
		if (val == null)
		{
			FinishExecute(value: true);
			return;
		}
		if (val.GetComponent<CharacterAiComponent>()?.AiController?.AiPatrol == null)
		{
			FinishExecute(value: true);
			return;
		}
		BaseActorComponent actorComp = val.GetComponent<BaseActorComponent>();
		CharacterPatrolComponent component = val.GetComponent<CharacterPatrolComponent>();
		if (component == null || component.GetLastPointRawIndex() == -1)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "[NotifyMonsterStandByTags] 获取不到巡逻组件，无法通知怪物切换表演状态", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: true);
			return;
		}
		if (config.StandbyConfigs == null || config.StandbyConfigs.Count == 0)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "[NotifyMonsterStandByTags] 无对应待机表演配置，无法通知怪物切换表演状态", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: true);
			return;
		}
		if (config.StandbyConfigs != null)
		{
			foreach (IMonsterStandByConfig standbyConfig in config.StandbyConfigs)
			{
				if (standbyConfig.EmotionId.HasValue && standbyConfig.EmotionId != 0)
				{
					val.GetComponent<CharacterEmotionBubbleComponent>()?.PlayEmotionBubbleById(standbyConfig.EmotionId.Value, once: true);
				}
			}
		}
		EntityPatrolAddTagRequest request = EntityPatrolAddTagRequest.Create();
		request.EntityId = actorComp.CreatureData.GetCreatureDataId();
		request.SplineEntityConfigId = component.GetCurrentPatrolSplineId();
		request.Index = component.GetLastPointRawIndex();
		request.TagId = 0;
		Net.Instance.Call((ERequestMessageId)25481, (IMessage)(object)request, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			EntityPatrolAddTagResponse val2 = (EntityPatrolAddTagResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("CreatureId", request.EntityId);
				buffer[1] = ("PbDataId", actorComp.CreatureData.GetPbDataId());
				buffer[2] = ("SplineId", request.SplineEntityConfigId);
				buffer[3] = ("Index", request.Index);
				buffer[4] = ("Tag", request.TagId);
				instance.Warn((ELogModule)97, (ELogAuthor)51, "请求状态机切换生态表演失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 0);
		FinishExecute(value: true);
	}

	protected override void OnReset()
	{
		foreach (TimerHandle delayTaskId in DelayTaskIds)
		{
			if (TimerSystem.GameplayTimeInstance.Has(delayTaskId))
			{
				TimerSystem.GameplayTimeInstance.Remove(delayTaskId);
			}
		}
		if (TimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
		}
		DelayTaskIds.Clear();
		TotalTaskNum = 0;
		FinishTaskNum = 0;
	}
}
