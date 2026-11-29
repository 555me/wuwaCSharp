using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventChangeEntityPerformanceState : LevelEventBase
{
	public LevelEventChangeEntityPerformanceState(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		ChangeEntityPrefabPerformance actionInfo = (ChangeEntityPrefabPerformance)(object)((inParams is ChangeEntityPrefabPerformance) ? inParams : null);
		if (actionInfo == null)
		{
			return;
		}
		int? entityId = null;
		EntityHandle handle = null;
		string performanceTag = null;
		ChangeEntityPrefabPerformance val = actionInfo;
		IChangeTargetEntityPrefabPerformance val2 = (IChangeTargetEntityPrefabPerformance)(object)((val is IChangeTargetEntityPrefabPerformance) ? val : null);
		if (val2 == null)
		{
			ChangeEntityPrefabPerformance val3 = actionInfo;
			IChangeSelfEntityPrefabPerformance val4 = (IChangeSelfEntityPrefabPerformance)(object)((val3 is IChangeSelfEntityPrefabPerformance) ? val3 : null);
			if (val4 != null)
			{
				if (!(context is EntityContext entityContext))
				{
					return;
				}
				entityId = entityContext.EntityId;
				handle = CreatureModel.Instance.GetEntityById(entityId.Value);
				performanceTag = val4.PerformanceTag;
			}
		}
		else
		{
			entityId = val2.EntityId;
			handle = CreatureModel.Instance.GetEntityByPbDataId(entityId.Value);
			performanceTag = val2.PerformanceTag;
		}
		if (!entityId.HasValue)
		{
			return;
		}
		WaitEntityTask.CreateWithPbDataId("LevelEventChangeEntityPerformanceState.ExecuteNew", entityId.Value, (bool? result) =>
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			if (result != true)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("pbDataId", entityId);
				buffer[1] = ("Type", actionInfo.Type);
				instance.Warn((ELogModule)122, (ELogAuthor)37, "[ LevelEventChangeEntityPerformanceState] 找不到对应的Entity", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				EntityHandle entityHandle = handle;
				object obj;
				if (entityHandle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = entityHandle.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemStateComponent>() : null);
				}
				SceneItemStateComponent sceneItemStateComponent = (SceneItemStateComponent)obj;
				if (sceneItemStateComponent == null)
				{
					Log.Instance.Warn((ELogModule)122, (ELogAuthor)37, "[LevelEventChangeEntityPerformanceState] 找不到对应的SceneItemStateComponent", new ReadOnlySpan<(string, object)>(("pbDataId", (object)entityId)));
				}
				else
				{
					int tagIdByName = GameplayTagUtils.GetTagIdByName(performanceTag);
					if (tagIdByName == 0)
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("pbDataId", entityId);
						buffer2[1] = ("Type", actionInfo.Type);
						instance2.Warn((ELogModule)122, (ELogAuthor)37, "[LevelEventChangeEntityPerformanceState] 找不到对应的StateTag", (ReadOnlySpan<(string, object)>)buffer2);
					}
					else
					{
						sceneItemStateComponent.ChangePerformanceState(tagIdByName);
					}
				}
			}
		});
	}
}
