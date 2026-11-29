using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.World.RemoveWait;

[StaticVariableRuleIgnore]
public static class EntityRemoveWaitManager
{
	private static readonly Dictionary<int, EntityRemoveWaitHandler> Handlers = new Dictionary<int, EntityRemoveWaitHandler>();

	private static readonly Dictionary<int, EntityRemoveWaitHandler> ActiveHandlers = new Dictionary<int, EntityRemoveWaitHandler>();

	private static bool IsClearing = false;

	private static int TickId = -1;

	public static int? RegisterTask(int entityId, EntityRemoveWaitTaskBase task)
	{
		if (IsClearing)
		{
			return null;
		}
		if (!CanRegisterTask(entityId, task.Name))
		{
			return null;
		}
		if (!Handlers.TryGetValue(entityId, out EntityRemoveWaitHandler value))
		{
			value = new EntityRemoveWaitHandler(entityId);
			Handlers[entityId] = value;
		}
		int? result = value.RegisterTask(task);
		if (!result.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("EntityId", entityId);
			buffer[1] = ("TaskName", task.Name);
			buffer[2] = ("HandlerState", value.State);
			instance.Error((ELogModule)9, (ELogAuthor)10, "[EntityRemoveWaitManager.RegisterTask] Handler已结束或Task重复注册", (ReadOnlySpan<(string, object)>)buffer);
		}
		return result;
	}

	private static bool CanRegisterTask(int entityId, string taskName)
	{
		EntityHandle handle = CharacterModel.Instance.GetHandle(entityId);
		bool flag = handle?.Valid ?? false;
		bool flag2 = handle?.PendingRemoving ?? false;
		WorldEntity worldEntity = handle?.Entity;
		bool flag3 = worldEntity != null && ((Entity)worldEntity).IsEnd;
		bool flag4 = worldEntity != null && ((Entity)worldEntity).IsClear;
		if (((handle != null) & flag) && !flag2 && worldEntity != null && !flag3 && !flag4)
		{
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray8<(string, object)> buffer = default;
		buffer[0] = ("EntityId", entityId);
		buffer[1] = ("TaskName", taskName);
		buffer[2] = ("HandleExists", handle != null);
		buffer[3] = ("HandleValid", flag);
		buffer[4] = ("PendingRemoving", flag2);
		buffer[5] = ("EntityExists", worldEntity != null);
		buffer[6] = ("EntityIsEnd", flag3);
		buffer[7] = ("EntityIsClear", flag4);
		instance.Error((ELogModule)9, (ELogAuthor)10, "[EntityRemoveWaitManager.RegisterTask] 实体生命周期不允许注册移除等待Task", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	public static bool UnregisterTask(int entityId, int token)
	{
		if (Handlers.TryGetValue(entityId, out EntityRemoveWaitHandler value))
		{
			return value.UnregisterTask(token);
		}
		return false;
	}

	public static bool PrepareWait(EntityHandle entityHandle, string source, ERemoveEntityType removeType, EntityRemoveWaitFinishedCallback finishedCallback)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (!Handlers.TryGetValue(entityHandle.Id, out EntityRemoveWaitHandler value) || value.State != EEntityRemoveWaitHandlerState.Dormant || entityHandle.Entity == null)
		{
			return false;
		}
		IEntityRemoveWaitContext context = new EntityRemoveWaitContext
		{
			EntityHandle = entityHandle,
			RemoveType = removeType,
			Source = source
		};
		return value.Begin(context, () =>
		{
			OnHandlerFinished(entityHandle.Id, finishedCallback);
		}, (IReadOnlyList<string> taskNames) =>
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", entityHandle.CreatureDataId);
			buffer[1] = ("EntityId", entityHandle.Id);
			buffer[2] = ("Source", source);
			buffer[3] = ("RemoveType", removeType);
			buffer[4] = ("TaskNames", string.Join(",", taskNames));
			instance.Error((ELogModule)9, (ELogAuthor)10, "[EntityRemoveWaitManager] Task等待超时，取消超时Task", (ReadOnlySpan<(string, object)>)buffer);
		}, (string taskName, EEntityRemoveWaitTaskErrorPhase phase, Exception error) =>
		{
			LogTaskError(entityHandle, taskName, phase, error);
		});
	}

	public static bool CommitWait(int entityId)
	{
		if (!Handlers.TryGetValue(entityId, out EntityRemoveWaitHandler value) || value.State != EEntityRemoveWaitHandlerState.Waiting)
		{
			return false;
		}
		ActiveHandlers[entityId] = value;
		if (StartTick())
		{
			return true;
		}
		ActiveHandlers.Remove(entityId);
		return false;
	}

	public static bool IsManagingDelayRemoveEntity(int entityId)
	{
		return ActiveHandlers.ContainsKey(entityId);
	}

	public static bool IsEntityWaitingForRemoval(int entityId)
	{
		return ActiveHandlers.ContainsKey(entityId);
	}

	public static void AbortWait(int entityId, EEntityRemoveWaitCancelReason reason)
	{
		if (Handlers.TryGetValue(entityId, out EntityRemoveWaitHandler value))
		{
			ActiveHandlers.Remove(entityId);
			Handlers.Remove(entityId);
			value.Dispose(reason);
			StopTickIfIdle();
		}
	}

	public static void ClearEntity(int entityId)
	{
		AbortWait(entityId, EEntityRemoveWaitCancelReason.EntityDestroyed);
	}

	public static void ClearAll()
	{
		if (IsClearing)
		{
			return;
		}
		IsClearing = true;
		try
		{
			HashSet<EntityRemoveWaitHandler> hashSet = new HashSet<EntityRemoveWaitHandler>(Handlers.Values);
			Handlers.Clear();
			ActiveHandlers.Clear();
			StopTick();
			foreach (EntityRemoveWaitHandler item in hashSet)
			{
				item.Dispose(EEntityRemoveWaitCancelReason.WorldCleared);
			}
		}
		finally
		{
			Handlers.Clear();
			ActiveHandlers.Clear();
			try
			{
				StopTick();
			}
			finally
			{
				IsClearing = false;
			}
		}
	}

	private static void Tick(float deltaMs)
	{
		foreach (EntityRemoveWaitHandler item in NoLinq.ToList<EntityRemoveWaitHandler>((IEnumerable<EntityRemoveWaitHandler>)ActiveHandlers.Values))
		{
			item.Tick(deltaMs);
		}
	}

	private static bool StartTick()
	{
		if (TickId != -1 && TickSystem.Instance.Has(TickId))
		{
			return true;
		}
		Ticker val = TickSystem.Instance.Add((Action<float>)Tick, "EntityRemoveWaitManager", (ETickingGroup)3, false, 0, false);
		if (val == null)
		{
			TickId = -1;
			return false;
		}
		TickId = val.Id;
		return true;
	}

	private static void StopTick()
	{
		try
		{
			if (TickId != -1 && TickSystem.Instance.Has(TickId))
			{
				TickSystem.Instance.Remove(TickId);
			}
		}
		finally
		{
			TickId = -1;
		}
	}

	private static void StopTickIfIdle()
	{
		if (ActiveHandlers.Count == 0)
		{
			StopTick();
		}
	}

	private static void OnHandlerFinished(int entityId, EntityRemoveWaitFinishedCallback finishedCallback)
	{
		ActiveHandlers.Remove(entityId);
		Handlers.Remove(entityId);
		StopTickIfIdle();
		finishedCallback();
	}

	private static void LogTaskError(EntityHandle entityHandle, string taskName, EEntityRemoveWaitTaskErrorPhase phase, Exception error)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("CreatureDataId", entityHandle.CreatureDataId);
		buffer[1] = ("EntityId", entityHandle.Id);
		buffer[2] = ("TaskName", taskName);
		buffer[3] = ("Phase", phase);
		buffer[4] = ("Error", error.Message);
		instance.ErrorWithStack((ELogModule)9, (ELogAuthor)10, "[EntityRemoveWaitManager] 移除等待Task执行异常", error, (ReadOnlySpan<(string, object)>)buffer);
	}
}
