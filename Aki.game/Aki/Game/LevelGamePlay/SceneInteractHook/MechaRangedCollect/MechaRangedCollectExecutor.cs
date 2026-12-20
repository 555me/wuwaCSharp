using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.NewWorld.Character.Custom.Components;

namespace Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;

public sealed class MechaRangedCollectExecutor
{
	private readonly List<EntityHandle> TmpHandles = new List<EntityHandle>();

	public void Clear()
	{
		TmpHandles.Clear();
	}

	public bool Execute(Entity ownerEntity, GrapplingHookPointComponent mainHook, MechaRangedCollectNetGateway net, int targetEntityId, Func<bool> tryAcceptCollectSucceeded, Func<bool> canHandleCollectFailed, Action onCollectFailed)
	{
		List<GrapplingHookPointComponent> list = null;
		if (mainHook.RangedCollectAllowBatch)
		{
			list = new List<GrapplingHookPointComponent>();
			float batchRangedCollectRadius = MechaRangedCollectConfig.BatchRangedCollectRadius;
			int batchRangedCollectMaxCount = MechaRangedCollectConfig.BatchRangedCollectMaxCount;
			CreatureModel.Instance.GetEntitiesInRangeWithLocation(mainHook.HookLocation, batchRangedCollectRadius, (EEntityTypeQuery)15, TmpHandles);
			foreach (EntityHandle tmpHandle in TmpHandles)
			{
				WorldEntity? entity = tmpHandle.Entity;
				GrapplingHookPointComponent grapplingHookPointComponent = ((entity != null) ? ((Entity)entity).GetComponent<GrapplingHookPointComponent>() : null);
				WorldEntity? entity2 = tmpHandle.Entity;
				SceneInteractHookComponent sceneInteractHookComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<SceneInteractHookComponent>() : null);
				if (sceneInteractHookComponent != null && sceneInteractHookComponent.IsRegistered && sceneInteractHookComponent.HasCapability(ESceneInteractType.MechaRangedCollect) && grapplingHookPointComponent != null && ((EntityComponent)grapplingHookPointComponent).Valid && grapplingHookPointComponent.ServerEntityId != 0L && !grapplingHookPointComponent.IsHookDisabled && tmpHandle.Id != ((ObjectBase)((EntityComponent)mainHook).Entity).Id && !grapplingHookPointComponent.RangedCollectWithProgress)
				{
					if (list.Count >= batchRangedCollectMaxCount)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("TargetEntityId", targetEntityId);
						buffer[1] = ("TargetEntityConfigId", mainHook.EntityConfigId);
						buffer[2] = ("TargetCount", list.Count);
						buffer[3] = ("Result", "ExceededLimit");
						instance.Error((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 批量目标数量超过限制", (ReadOnlySpan<(string, object)>)buffer);
						break;
					}
					list.Add(grapplingHookPointComponent);
				}
			}
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("TargetEntityId", targetEntityId);
		buffer2[1] = ("TargetEntityConfigId", mainHook.EntityConfigId);
		buffer2[2] = ("ServerEntityId", mainHook.ServerEntityId);
		buffer2[3] = ("TargetCount", list?.Count ?? 0);
		instance2.Info((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 批量目标选定", (ReadOnlySpan<(string, object)>)buffer2);
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (mainHook.RangedCollectWithProgress)
		{
			return ExecuteWithProgress(ownerEntity, mainHook, net, targetEntityId, instanceId, list, tryAcceptCollectSucceeded, canHandleCollectFailed, onCollectFailed);
		}
		long serverEntityId = mainHook.ServerEntityId;
		object batchTargetEntityIds;
		if (list != null)
		{
			List<GrapplingHookPointComponent> list2 = list;
			batchTargetEntityIds = NoLinq.SelectToList<GrapplingHookPointComponent, long>((IEnumerable<GrapplingHookPointComponent>)list2, (Func<GrapplingHookPointComponent, long>)((GrapplingHookPointComponent hook) => hook.ServerEntityId));
		}
		else
		{
			batchTargetEntityIds = null;
		}
		net.SendBatchCollect(instanceId, serverEntityId, (List<long>?)batchTargetEntityIds, () =>
		{
			tryAcceptCollectSucceeded();
		}, () =>
		{
			if (!canHandleCollectFailed())
			{
				return false;
			}
			onCollectFailed();
			return true;
		});
		CreateBatchEffects(ownerEntity, list);
		return true;
	}

	private static bool ExecuteWithProgress(Entity ownerEntity, GrapplingHookPointComponent mainHook, MechaRangedCollectNetGateway net, int targetEntityId, int instanceId, List<GrapplingHookPointComponent>? batchHooks, Func<bool> tryAcceptCollectSucceeded, Func<bool> canHandleCollectFailed, Action onCollectFailed)
	{
		bool collectCompleted = false;
		Func<bool> handleCollectFailure = () =>
		{
			if (!canHandleCollectFailed())
			{
				return false;
			}
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityConfigId", mainHook.EntityConfigId);
			buffer3[1] = ("ServerEntityId", mainHook.ServerEntityId);
			instance3.Error((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 采集协议失败,等待表现结束后收尾", (ReadOnlySpan<(string, object)>)buffer3);
			onCollectFailed();
			return true;
		};
		EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(ownerEntity);
		if (handleByEntity == null)
		{
			return false;
		}
		if (!mainHook.StartRangedCollectMove(handleByEntity, (EMechaRangedCollectMoveResult moveResult) =>
		{
			if (collectCompleted)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("TargetEntityId", targetEntityId);
				buffer3[1] = ("TargetEntityConfigId", mainHook.EntityConfigId);
				buffer3[2] = ("ServerEntityId", mainHook.ServerEntityId);
				instance3.Warn((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 忽略重复的拉取完成回调", (ReadOnlySpan<(string, object)>)buffer3);
			}
			else
			{
				if (moveResult == EMechaRangedCollectMoveResult.ExceededDistanceLimit)
				{
					Log instance4 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
					buffer4[0] = ("TargetEntityId", targetEntityId);
					buffer4[1] = ("TargetEntityConfigId", mainHook.EntityConfigId);
					buffer4[2] = ("ServerEntityId", mainHook.ServerEntityId);
					instance4.Warn((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 拉取超过距离上限,按策划规则继续发送保底采集请求", (ReadOnlySpan<(string, object)>)buffer4);
				}
				collectCompleted = true;
				net.SendBatchCollect(instanceId, mainHook.ServerEntityId, null, () =>
				{
					tryAcceptCollectSucceeded();
				}, handleCollectFailure);
				if (!mainHook.RangedCollectDisableEffect)
				{
					BulletController.Instance.CreateBulletCustomTarget(ownerEntity, MechaRangedCollectConfig.CollectBulletRowName, mainHook.HookTransform);
				}
			}
		}))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("TargetEntityId", targetEntityId);
			buffer[1] = ("TargetEntityConfigId", mainHook.EntityConfigId);
			buffer[2] = ("ServerEntityId", mainHook.ServerEntityId);
			buffer[3] = ("Result", false);
			instance.Error((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 移动启动失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("TargetEntityId", targetEntityId);
		buffer2[1] = ("TargetEntityConfigId", mainHook.EntityConfigId);
		buffer2[2] = ("ServerEntityId", mainHook.ServerEntityId);
		buffer2[3] = ("Result", true);
		instance2.Info((ELogModule)246, (ELogAuthor)80, "[机甲远程采集] 移动启动成功", (ReadOnlySpan<(string, object)>)buffer2);
		if (batchHooks != null && batchHooks.Count > 0)
		{
			net.SendBatchCollect(instanceId, 0L, NoLinq.SelectToList<GrapplingHookPointComponent, long>((IEnumerable<GrapplingHookPointComponent>)batchHooks, (Func<GrapplingHookPointComponent, long>)((GrapplingHookPointComponent hook) => hook.ServerEntityId)), null, null);
		}
		CreateBatchEffects(ownerEntity, batchHooks);
		return true;
	}

	private static void CreateBatchEffects(Entity playerEntity, List<GrapplingHookPointComponent>? batchHooks)
	{
		if (batchHooks == null || batchHooks.Count <= 0)
		{
			return;
		}
		foreach (GrapplingHookPointComponent batchHook in batchHooks)
		{
			if (!batchHook.RangedCollectDisableEffect)
			{
				BulletController.Instance.CreateBulletCustomTarget(playerEntity, MechaRangedCollectConfig.CollectBulletRowName, batchHook.HookTransform);
			}
		}
	}
}
