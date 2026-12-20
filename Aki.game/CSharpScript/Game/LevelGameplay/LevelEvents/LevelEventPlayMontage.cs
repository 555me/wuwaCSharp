using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventPlayMontage : LevelEventBase
{
	private int EntityId;

	private EntityHandle? EntityHandle;

	private PlayMontage? EventParam;

	public LevelEventPlayMontage(int id)
		: base(id)
	{
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "[LevelEventPlayMontage]关卡事件参数为空", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		PlayMontage val = (PlayMontage)inParams;
		if ((int)val.ActionMontage.MontageType != 0 || StringUtils.IsEmpty(val.ActionMontage.Path))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("MontageType", val.ActionMontage.MontageType);
			buffer[1] = ("Path", val.ActionMontage.Path);
			instance.Error((ELogModule)122, (ELogAuthor)51, "[LevelEventPlayMontage]蒙太奇类型错误或路径为空", (ReadOnlySpan<(string, object)>)buffer);
			FinishExecute(value: false);
			return;
		}
		EntityId = val.EntityId;
		EventParam = val;
		if (EntityId == 0 && context is EntityContext entityContext)
		{
			Entity val2 = EntitySystem.Instance.Get(entityContext.EntityId.GetValueOrDefault());
			int? num = ((val2 != null) ? val2.GetComponent<BaseActorComponent>() : null)?.CreatureData.GetPbDataId();
			if (!num.HasValue)
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "[LevelEventPlayMontage] 无法从行为上下文中获取PbDataId", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityContext.EntityId)));
				FinishExecute(value: false);
				return;
			}
			EntityId = num.Value;
		}
		if (EntityId == 0)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "[LevelEventPlayMontage] 无法获取执行Montage的实体", new ReadOnlySpan<(string, object)>(("PbDataId", (object)EntityId)));
			FinishExecute(value: false);
			return;
		}
		EntityHandle = CreatureModel.Instance.GetEntityByPbDataId(EntityId);
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle != null)
		{
			WorldEntity? entity = entityHandle.Entity;
			if (((entity != null) ? new bool?(((Entity)entity).IsInit) : ((bool?)null)) == true)
			{
				ExecutePlayMontageTask();
				return;
			}
		}
		WaitEntityTask.CreateWithPbDataId("LevelEventPlayMontage.ExecuteNew", EntityId, (bool? result) =>
		{
			if (result != true)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", EntityId);
				buffer2[1] = ("Timeout", 10000);
				instance2.Error((ELogModule)10, (ELogAuthor)51, "[LevelEventPlayMontage] 等待实体加载超时", (ReadOnlySpan<(string, object)>)buffer2);
				FinishExecute(value: false);
			}
			else
			{
				ExecutePlayMontageTask();
			}
		}, 10000, checkExist: false);
	}

	private void ExecutePlayMontageTask()
	{
		EntityHandle = CreatureModel.Instance.GetEntityByPbDataId(EntityId);
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle == null || !entityHandle.Valid)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)51, "播放蒙太奇时找不到Entity", new ReadOnlySpan<(string, object)>(("PbDataId", (object)EntityId)));
			FinishExecute(value: false);
			return;
		}
		CharacterAiComponent component = ((Entity)EntityHandle.Entity).GetComponent<CharacterAiComponent>();
		if (component != null && component.IsAiDriver)
		{
			BaseActorComponent component2 = ((Entity)EntityHandle.Entity).GetComponent<BaseActorComponent>();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", EntityId);
			buffer[1] = ("Name", component2.Owner);
			instance.Error((ELogModule)122, (ELogAuthor)7, "当前实体正在由行为树AI驱动，请检查需求设计是否合理（播放蒙太奇动画）", (ReadOnlySpan<(string, object)>)buffer);
			FinishExecute(value: true);
			return;
		}
		WorldEntity? entity = EntityHandle.Entity;
		BasePerformComponent basePerformComponent = ((entity != null) ? ((Entity)entity).GetComponent<BasePerformComponent>() : null);
		WorldEntity? entity2 = EntityHandle.Entity;
		BaseAnimationComponent baseAnimationComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseAnimationComponent>() : null);
		if (basePerformComponent == null && baseAnimationComponent == null)
		{
			FinishExecute(value: true);
			return;
		}
		bool flag = !EventParam.Duration.HasValue || (EventParam.Duration >= 0 && EventParam.Duration < 20);
		if (!IsAsync)
		{
			EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
			if (basePerformComponent != null)
			{
				basePerformComponent.PlayPerformMontage(EPerformMode.Action, new IPlayMontageParam
				{
					MontagePath = EventParam.ActionMontage.Path,
					IsLoop = !flag,
					Duration = EventParam.Duration,
					OnEndCallback = OnEnd
				});
			}
			else
			{
				baseAnimationComponent.MontageManager.PlayMontage(new IPlayMontageParam
				{
					MontagePath = EventParam.ActionMontage.Path,
					IsLoop = !flag,
					Duration = EventParam.Duration,
					OnEndCallback = OnEnd
				});
			}
		}
		else
		{
			if (basePerformComponent != null)
			{
				basePerformComponent.PlayPerformMontage(EPerformMode.Action, new IPlayMontageParam
				{
					MontagePath = EventParam.ActionMontage.Path,
					IsLoop = !flag,
					Duration = EventParam.Duration
				});
			}
			else
			{
				baseAnimationComponent.MontageManager.PlayMontage(new IPlayMontageParam
				{
					MontagePath = EventParam.ActionMontage.Path,
					IsLoop = !flag,
					Duration = EventParam.Duration
				});
			}
			FinishExecute(value: true);
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (EntityHandle == handle)
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)27, "实体被移除,PlayMontage保底结束", new ReadOnlySpan<(string, object)>(("PbDataId", (object)handle.PbDataId)));
			if (EventSystem.Instance.HasWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity))
			{
				EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
			}
			FinishExecute(value: true);
		}
	}

	private void OnEnd(UAnimMontage? montage, bool bInterrupted)
	{
		if (EventSystem.Instance.HasWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity))
		{
			EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
		}
		FinishExecute(value: true);
	}
}
