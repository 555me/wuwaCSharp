using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.Common;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventClientExecEntityPrefabAction : LevelEventBase
{
	private const int SELF_ENTITY_PB_DATA_ID = -10000;

	public LevelEventClientExecEntityPrefabAction(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		ClientExecEntityPrefabAction val = (ClientExecEntityPrefabAction)(object)((inParams is ClientExecEntityPrefabAction) ? inParams : null);
		if (val != null)
		{
			IClientModifyEntityPrefabParams option = val.Option;
			if (option != null && (int)((IClientExecEntityPrefabOption)option).Type == 0 && option.Params != null)
			{
				Entity targetEntity = GetTargetEntity(option.EntityId, context);
				if (targetEntity == null || !((ObjectBase)targetEntity).Valid)
				{
					Fail("目标实体不存在", option.EntityId, option.ReferenceActorKey);
				}
				else
				{
					FinishExecute(EntityPrefabParamHelper.Apply(targetEntity, option.ReferenceActorKey, option.Params));
				}
				return;
			}
		}
		Fail("不支持的预制体行为或参数类型");
	}

	private static Entity? GetTargetEntity(int entityId, GeneralContext context)
	{
		if (entityId != -10000)
		{
			return (Entity?)(object)CreatureModel.Instance.GetEntityByPbDataId(entityId)?.Entity;
		}
		EntityContext entityContext = context as EntityContext;
		TriggerContext triggerContext = context as TriggerContext;
		if (context is CombinationContext combinationContext)
		{
			entityContext = combinationContext.GetContextByType<EntityContext>(EGeneralContextType.Entity);
			triggerContext = combinationContext.GetContextByType<TriggerContext>(EGeneralContextType.Trigger);
		}
		int? num = entityContext?.EntityId ?? triggerContext?.TriggerEntityId;
		if (!num.HasValue || num.GetValueOrDefault() <= 0)
		{
			return null;
		}
		return EntitySystem.Instance.Get(num.Value);
	}

	private void Fail(string message, int? entityId = null, string? referenceActorKey = null)
	{
		Log instance = Log.Instance;
		string text = "[LevelEventClientExecEntityPrefabAction] " + message;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityId", entityId);
		buffer[1] = ("ReferenceActorKey", referenceActorKey);
		instance.Error((ELogModule)122, (ELogAuthor)10, text, (ReadOnlySpan<(string, object)>)buffer);
		FinishExecute(value: false);
	}
}
