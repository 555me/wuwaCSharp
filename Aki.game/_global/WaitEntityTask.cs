using System;
using System.Collections.Generic;
using System.Text.Json;

public class WaitEntityTask
{
	public const int REASON_LENGTH_LIMIT = 4;

	public const int WAIT_TIME = 60000;

	private HashSet<long>? LoadCustomEntitySet;

	private readonly HashSet<long> LoadResultSet = new HashSet<long>();

	public EWaitType? WaitType;

	private TimerHandle? TimeoutId;

	private int TaskId;

	private bool HasRemoveEntity;

	public string? Reason;

	private Action<bool?>? CallBack;

	public void AddEntities(long creatureDataId, Action<bool?> callBack, int timeout = 60000, bool checkExist = true, bool waitUntil = false)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		AddCustomEntity(creatureDataId);
		LoadResultSet.Add(creatureDataId);
		CallBack = callBack;
		if (timeout >= 0)
		{
			TimeoutId = TimerSystem.Instance.Delay((TTimerAction)((float id) =>
			{
				TimeoutId = null;
				if (waitUntil)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("Id类型", "CreatureDataId");
					buffer[1] = ("实体", creatureDataId);
					buffer[2] = ("Reason", Reason);
					instance.Warn((ELogModule)9, (ELogAuthor)3, "等待实体超时，强行等待", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("Id类型", "CreatureDataId");
					buffer2[1] = ("实体列表", creatureDataId);
					buffer2[2] = ("Reason", Reason);
					instance2.Warn((ELogModule)9, (ELogAuthor)3, "等待实体超时，强行回调", (ReadOnlySpan<(string, object)>)buffer2);
					DoCallback(null);
				}
			}), (float)timeout, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			TimeoutId = null;
		}
		FilterEntity(creatureDataId, checkExist);
		if (LoadCustomEntitySet != null)
		{
			foreach (long item in LoadCustomEntitySet)
			{
				FilterEntity(item, checkExist);
			}
			LoadCustomEntitySet = null;
		}
		if (LoadResultSet.Count <= 0)
		{
			DoCallback(true);
		}
	}

	public void AddEntities(IList<long> creatureDataIds, Action<bool?> callBack, int timeout = 60000, bool checkExist = true, bool waitUntil = false)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		foreach (long creatureDataId in creatureDataIds)
		{
			AddCustomEntity(creatureDataId);
			LoadResultSet.Add(creatureDataId);
		}
		CallBack = callBack;
		if (timeout >= 0)
		{
			TimeoutId = TimerSystem.Instance.Delay((TTimerAction)((float id) =>
			{
				TimeoutId = null;
				if (waitUntil)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("Id类型", "CreatureDataId");
					buffer[1] = ("实体列表", string.Join(",", creatureDataIds));
					buffer[2] = ("Reason", Reason);
					instance.Warn((ELogModule)9, (ELogAuthor)3, "等待实体超时，强行等待", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("Id类型", "CreatureDataId");
					buffer2[1] = ("实体列表", string.Join(",", creatureDataIds));
					buffer2[2] = ("Reason", Reason);
					instance2.Warn((ELogModule)9, (ELogAuthor)3, "等待实体超时，强行回调", (ReadOnlySpan<(string, object)>)buffer2);
					DoCallback(null);
				}
			}), (float)timeout, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			TimeoutId = null;
		}
		foreach (long creatureDataId2 in creatureDataIds)
		{
			FilterEntity(creatureDataId2, checkExist);
		}
		if (LoadCustomEntitySet != null)
		{
			foreach (long item in LoadCustomEntitySet)
			{
				FilterEntity(item, checkExist);
			}
			LoadCustomEntitySet = null;
		}
		if (LoadResultSet.Count <= 0)
		{
			DoCallback(true);
		}
	}

	public void AddEntitiesWithPbDataId(int pbDataId, Action<bool?> callBack, int timeout = 60000, bool checkExist = true, bool waitUntil = false)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		LoadResultSet.Add(pbDataId);
		CallBack = callBack;
		if (timeout >= 0)
		{
			TimeoutId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				TimeoutId = null;
				if (waitUntil)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("Id类型", "PbDataId");
					buffer[1] = ("实体", pbDataId);
					buffer[2] = ("Reason", Reason);
					instance.Warn((ELogModule)9, (ELogAuthor)3, "等待实体超时，强行等待", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("Id类型", "PbDataId");
					buffer2[1] = ("实体", pbDataId);
					buffer2[2] = ("Reason", Reason);
					instance2.Warn((ELogModule)9, (ELogAuthor)3, "等待实体超时，强行回调", (ReadOnlySpan<(string, object)>)buffer2);
					DoCallback(false);
				}
			}), (float)timeout, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			TimeoutId = null;
		}
		FilterEntity(pbDataId, checkExist);
		if (LoadResultSet.Count <= 0)
		{
			DoCallback(true);
		}
	}

	public void AddEntitiesWithPbDataId(IList<int> pbDataIds, Action<bool?> callBack, int timeout = 60000, bool checkExist = true, bool waitUntil = false)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		foreach (int pbDataId in pbDataIds)
		{
			LoadResultSet.Add(pbDataId);
		}
		CallBack = callBack;
		if (timeout >= 0)
		{
			TimeoutId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				TimeoutId = null;
				if (waitUntil)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("Id类型", "PbDataId");
					buffer[1] = ("实体列表", JsonSerializer.Serialize(pbDataIds));
					buffer[2] = ("Reason", Reason);
					instance.Warn((ELogModule)9, (ELogAuthor)3, "等待实体超时，强行等待", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("Id类型", "PbDataId");
					buffer2[1] = ("实体列表", JsonSerializer.Serialize(pbDataIds));
					buffer2[2] = ("Reason", Reason);
					instance2.Warn((ELogModule)9, (ELogAuthor)3, "等待实体超时，强行回调", (ReadOnlySpan<(string, object)>)buffer2);
					DoCallback(false);
				}
			}), (float)timeout, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			TimeoutId = null;
		}
		foreach (int pbDataId2 in pbDataIds)
		{
			FilterEntity(pbDataId2, checkExist);
		}
		if (LoadResultSet.Count <= 0)
		{
			DoCallback(true);
		}
	}

	private void FilterEntity(long id, bool checkExist = true)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityHandle = null;
		entityHandle = ((WaitType != EWaitType.PbDataId) ? CreatureModel.Instance.GetEntity(id) : CreatureModel.Instance.GetEntityByPbDataId((int)id));
		if ((entityHandle == null) & checkExist)
		{
			LoadResultSet.Remove(id);
		}
		else
		{
			if (entityHandle == null)
			{
				return;
			}
			if (entityHandle.IsInit)
			{
				LoadResultSet.Remove(id);
				return;
			}
			if ((int)entityHandle.Priority < 101)
			{
				entityHandle.Priority = (EResourceLoadPriority)101;
			}
			CharacterController.Instance.SortItem(entityHandle);
		}
	}

	public void OnAddEntity(long creatureDataId, int pbDataId)
	{
		if (WaitType == EWaitType.CreatureDataId)
		{
			LoadResultSet.Remove(creatureDataId);
		}
		else if (WaitType == EWaitType.PbDataId)
		{
			LoadResultSet.Remove(pbDataId);
		}
		if (LoadResultSet.Count <= 0)
		{
			DoCallback(!HasRemoveEntity);
		}
	}

	public void OnRemoveEntity(long creatureDataId, int pbDataId)
	{
		if (WaitType == EWaitType.CreatureDataId)
		{
			if (!LoadResultSet.Contains(creatureDataId))
			{
				return;
			}
			LoadResultSet.Remove(creatureDataId);
		}
		else if (WaitType == EWaitType.PbDataId)
		{
			if (!LoadResultSet.Contains(pbDataId))
			{
				return;
			}
			LoadResultSet.Remove(pbDataId);
		}
		HasRemoveEntity = true;
		if (LoadResultSet.Count <= 0)
		{
			DoCallback(false);
		}
	}

	private void DoCallback(bool? result)
	{
		if (TimeoutId != null)
		{
			TimerSystem.Instance.Remove(TimeoutId);
			TimeoutId = null;
		}
		LoadResultSet.Clear();
		WaitEntityTaskController.Instance.RemoveTask(TaskId);
		CallBack?.Invoke(result);
	}

	public static WaitEntityTask? Create(string reason, long creatureDataId, Action<bool?> callBack, int timeout = 60000, bool checkExist = true, bool waitUntil = false)
	{
		if (string.IsNullOrEmpty(reason))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "WaitEntityTask的Reason不能使用undefined", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (reason.Length < 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("限制的字符数量", 4);
			instance.Error((ELogModule)9, (ELogAuthor)3, "WaitEntityTask的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		WaitEntityTask waitEntityTask = new WaitEntityTask();
		waitEntityTask.WaitType = EWaitType.CreatureDataId;
		waitEntityTask.Reason = reason;
		waitEntityTask.TaskId = WaitEntityTaskController.Instance.AddTask(waitEntityTask);
		waitEntityTask.AddEntities(creatureDataId, callBack, timeout, checkExist, waitUntil);
		return waitEntityTask;
	}

	public static WaitEntityTask? Create(string reason, IList<long> creatureDataIds, Action<bool?> callBack, int timeout = 60000, bool checkExist = true, bool waitUntil = false)
	{
		if (string.IsNullOrEmpty(reason))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "WaitEntityTask的Reason不能使用undefined", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (reason.Length < 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("限制的字符数量", 4);
			instance.Error((ELogModule)9, (ELogAuthor)3, "WaitEntityTask的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		WaitEntityTask waitEntityTask = new WaitEntityTask();
		waitEntityTask.WaitType = EWaitType.CreatureDataId;
		waitEntityTask.Reason = reason;
		waitEntityTask.TaskId = WaitEntityTaskController.Instance.AddTask(waitEntityTask);
		waitEntityTask.AddEntities(creatureDataIds, callBack, timeout, checkExist, waitUntil);
		return waitEntityTask;
	}

	public static WaitEntityTask? CreateWithPbDataId(string reason, int pbDataId, Action<bool?> callBack, int timeout = 60000, bool checkExist = true, bool waitUntil = false)
	{
		if (string.IsNullOrEmpty(reason))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "WaitEntityTask的Reason不能使用undefined", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (reason.Length < 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("限制的字符数量", 4);
			instance.Error((ELogModule)9, (ELogAuthor)3, "WaitEntityTask的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		WaitEntityTask waitEntityTask = new WaitEntityTask();
		waitEntityTask.WaitType = EWaitType.PbDataId;
		waitEntityTask.Reason = reason;
		waitEntityTask.TaskId = WaitEntityTaskController.Instance.AddTask(waitEntityTask);
		waitEntityTask.AddEntitiesWithPbDataId(pbDataId, callBack, timeout, checkExist, waitUntil);
		return waitEntityTask;
	}

	public static WaitEntityTask? CreateWithPbDataId(string reason, IList<int> pbDataIds, Action<bool?> callBack, int timeout = 60000, bool checkExist = true, bool waitUntil = false)
	{
		if (string.IsNullOrEmpty(reason))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "WaitEntityTask的Reason不能使用undefined", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (reason.Length < 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("限制的字符数量", 4);
			instance.Error((ELogModule)9, (ELogAuthor)3, "WaitEntityTask的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		WaitEntityTask waitEntityTask = new WaitEntityTask();
		waitEntityTask.WaitType = EWaitType.PbDataId;
		waitEntityTask.Reason = reason;
		waitEntityTask.TaskId = WaitEntityTaskController.Instance.AddTask(waitEntityTask);
		waitEntityTask.AddEntitiesWithPbDataId(pbDataIds, callBack, timeout, checkExist, waitUntil);
		return waitEntityTask;
	}

	public void Cancel()
	{
		if (TimeoutId != null)
		{
			TimerSystem.Instance.Remove(TimeoutId);
			TimeoutId = null;
		}
		LoadResultSet.Clear();
		WaitEntityTaskController.Instance.RemoveTask(TaskId);
	}

	private void AddCustomEntity(long entityId)
	{
		EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
		if (entity == null)
		{
			return;
		}
		WorldEntity? entity2 = entity.Entity;
		if (entity2 != null)
		{
			BaseActorComponent component = ((Entity)entity2).GetComponent<BaseActorComponent>();
			if (((component != null) ? new bool?(!component.IsAutonomousProxy) : ((bool?)null)) == true)
			{
				return;
			}
		}
		WorldEntity? entity3 = entity.Entity;
		IList<long> list = ((entity3 == null) ? null : ((Entity)entity3).GetComponent<CreatureDataComponent>()?.CustomServerEntityIds);
		if (list != null)
		{
			if (LoadCustomEntitySet == null)
			{
				LoadCustomEntitySet = new HashSet<long>();
			}
			foreach (long item in list)
			{
				LoadCustomEntitySet.Add(item);
				LoadResultSet.Add(item);
			}
		}
		WorldEntity? entity4 = entity.Entity;
		long? num = ((entity4 == null) ? ((long?)null) : ((Entity)entity4).GetComponent<CreatureDataComponent>()?.GetSummonerId());
		if (num.HasValue && num.Value != 0L)
		{
			if (LoadCustomEntitySet == null)
			{
				LoadCustomEntitySet = new HashSet<long>();
			}
			LoadCustomEntitySet.Add(num.Value);
			LoadResultSet.Add(num.Value);
		}
	}
}
