using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventClientModifyTargetTag : LevelEventBase
{
	public LevelEventClientModifyTargetTag(int id)
		: base(id)
	{
	}

	private bool ModifySceneItemTag(int? contextEntityId, ClientModifyTargetTag clientModifyTargetTagParams)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		EntityHandle entityHandle = null;
		EClientModifyTargetType type = clientModifyTargetTagParams.Target.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				entityHandle = SceneTeamModel.Instance.GetCurrentEntity;
			}
		}
		else if (contextEntityId.HasValue)
		{
			entityHandle = CreatureModel.Instance.GetEntityById(contextEntityId.Value);
		}
		if (entityHandle != null && entityHandle.Valid)
		{
			WorldEntity? entity = entityHandle.Entity;
			if (entity != null && ((ObjectBase)entity).Valid)
			{
				BaseTagComponent baseTagComponent = ((Entity)entityHandle.Entity).CheckGetComponent<BaseTagComponent>();
				if (baseTagComponent == null)
				{
					return false;
				}
				if (clientModifyTargetTagParams.IsAddTag)
				{
					foreach (string item in clientModifyTargetTagParams.PerformanceTag)
					{
						int tagIdByName = GameplayTagUtils.GetTagIdByName(item);
						LevelGamePlayController.Instance.ClientAddTagToTarget(entityHandle, tagIdByName);
						baseTagComponent.AddTag(tagIdByName);
					}
				}
				else
				{
					foreach (string item2 in clientModifyTargetTagParams.PerformanceTag)
					{
						int tagIdByName2 = GameplayTagUtils.GetTagIdByName(item2);
						if (LevelGamePlayController.Instance.ClientRemoveTagFromTarget(entityHandle.Id, tagIdByName2))
						{
							baseTagComponent.RemoveTag(tagIdByName2);
						}
						else if (baseTagComponent.HasTag(tagIdByName2))
						{
							Log.Instance.Error((ELogModule)122, (ELogAuthor)73, "ClientModifyTargetTag 不能删除非本行为添加的Tag", new ReadOnlySpan<(string, object)>(("Params", (object)clientModifyTargetTagParams)));
						}
					}
				}
				return true;
			}
		}
		return false;
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		ClientModifyTargetTag val = (ClientModifyTargetTag)(object)((inParams is ClientModifyTargetTag) ? inParams : null);
		if (val != null)
		{
			switch (context.Type)
			{
			case EGeneralContextType.Entity:
				ModifySceneItemTag((context as EntityContext).EntityId, val);
				return;
			case EGeneralContextType.Trigger:
				ModifySceneItemTag((context as TriggerContext).TriggerEntityId, val);
				return;
			}
			Log instance = Log.Instance;
			string text = $"ClientModifyTargetTag 没有支持的类型 {context.Type}";
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Params", inParams);
			buffer[1] = ("Context", context);
			instance.Error((ELogModule)122, (ELogAuthor)73, text, (ReadOnlySpan<(string, object)>)buffer);
		}
	}
}
