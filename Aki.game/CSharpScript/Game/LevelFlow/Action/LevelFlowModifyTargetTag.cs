using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowModifyTargetTag : LevelFlowActionBase
{
	private int EntityId;

	private bool IsAddTag;

	private List<string> TagList = new List<string>();

	public LevelFlowModifyTargetTag Init(int entityId, bool isAddTag, List<string> tagList)
	{
		EntityId = entityId;
		IsAddTag = isAddTag;
		TagList = tagList;
		return this;
	}

	protected override void OnExecute()
	{
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(EntityId);
		if (entityById != null && entityById.Valid)
		{
			WorldEntity? entity = entityById.Entity;
			if (entity != null && ((ObjectBase)entity).Valid)
			{
				BaseTagComponent baseTagComponent = ((Entity)entityById.Entity).CheckGetComponent<BaseTagComponent>();
				if (baseTagComponent == null)
				{
					Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "LevelFlowModifyTargetTag 实体不存在TagComponent", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
					FinishExecute(isSuccess: false);
					return;
				}
				if (IsAddTag)
				{
					foreach (string tag in TagList)
					{
						int tagIdByName = GameplayTagUtils.GetTagIdByName(tag);
						LevelGamePlayController.Instance.ClientAddTagToTarget(entityById, tagIdByName);
						baseTagComponent.AddTag(tagIdByName);
					}
				}
				else
				{
					foreach (string tag2 in TagList)
					{
						int tagIdByName2 = GameplayTagUtils.GetTagIdByName(tag2);
						if (LevelGamePlayController.Instance.ClientRemoveTagFromTarget(entityById.Id, tagIdByName2))
						{
							baseTagComponent.RemoveTag(tagIdByName2);
						}
					}
				}
				FinishExecute(isSuccess: true);
				return;
			}
		}
		Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "LevelFlowModifyTargetTag 实体不存在", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
		FinishExecute(isSuccess: false);
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("EntityId", EntityId);
		buffer[3] = ("isAddTag", IsAddTag);
		buffer[4] = ("TagList", string.Join(",", TagList));
		instance.Info((ELogModule)275, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
