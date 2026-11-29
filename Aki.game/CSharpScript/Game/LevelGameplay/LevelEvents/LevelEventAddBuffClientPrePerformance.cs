using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Character.Custom.Components;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public abstract class LevelEventAddBuffClientPrePerformance : LevelEventBase
{
	protected LevelEventAddBuffClientPrePerformance(int id)
		: base(id)
	{
	}

	protected abstract EntityHandle? GetTargetEntity(TriggerContext context);

	protected abstract List<long> GetBuffIds(ActionParams inParams);

	protected EntityHandle? GetTriggerEntity(TriggerContext context)
	{
		return CreatureModel.Instance.GetEntityById(context.TriggerEntityId.Value);
	}

	protected EntityHandle? GetOtherEntity(TriggerContext context)
	{
		return CreatureModel.Instance.GetEntityById(context.OtherEntityId.Value);
	}

	protected string GetDebugName()
	{
		return GetType().Name;
	}

	protected long GetPreMessageId(EntityHandle entityHandle)
	{
		ClientTriggerComponent component = ((Entity)entityHandle.Entity).GetComponent<ClientTriggerComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log instance = Log.Instance;
			string text = "[" + GetDebugName() + "] 触发器所属实体获取ClientTriggerComponent失败";
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("entityHandle", entityHandle);
			buffer[1] = ("clientTriggerComponent", component);
			instance.Error((ELogModule)122, (ELogAuthor)73, text, (ReadOnlySpan<(string, object)>)buffer);
			return 0L;
		}
		return component.ClientPrePerformancePreMessageId;
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		EGeneralContextType? type = context.Type;
		if (type.HasValue && type == EGeneralContextType.Trigger)
		{
			EntityHandle targetEntity = GetTargetEntity(context as TriggerContext);
			if (targetEntity == null || !targetEntity.Valid)
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)73, "[" + GetDebugName() + "] 加Buff的目标实体不存在或者无效", new ReadOnlySpan<(string, object)>(("targetEntityHandle", (object)targetEntity)));
				return;
			}
			EntityHandle triggerEntity = GetTriggerEntity(context as TriggerContext);
			if (triggerEntity == null || !triggerEntity.Valid)
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)73, "[" + GetDebugName() + "] 触发器组件所属实体不存在或者无效", new ReadOnlySpan<(string, object)>(("triggerEntityHandle", (object)triggerEntity)));
				return;
			}
			long preMessageId = GetPreMessageId(triggerEntity);
			if (preMessageId == 0L)
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)73, "[" + GetDebugName() + "] 获取PreMessageId失败", new ReadOnlySpan<(string, object)>(("preMessageId", (object)preMessageId)));
				return;
			}
			BaseBuffComponent component = ((Entity)targetEntity.Entity).GetComponent<BaseBuffComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				foreach (long buffId in GetBuffIds(inParams))
				{
					component.AddBuff(buffId, new AddBuffParam
					{
						InstigatorId = triggerEntity.CreatureDataId,
						Level = 1,
						PreMessageId = preMessageId,
						Reason = "[" + GetDebugName() + "] ExecuteNew"
					});
				}
				return;
			}
			Log instance = Log.Instance;
			string text = "[" + GetDebugName() + "] 获取 BuffComponent失败";
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffComponent", component);
			buffer[1] = ("targetEntityHandle", targetEntity);
			instance.Error((ELogModule)122, (ELogAuthor)73, text, (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)73, "[" + GetDebugName() + "] 未支持的context.Type", new ReadOnlySpan<(string, object)>(("context", (object)context)));
		}
	}
}
