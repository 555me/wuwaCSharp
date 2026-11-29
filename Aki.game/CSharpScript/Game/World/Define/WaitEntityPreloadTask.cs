using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.World.Define;

public class WaitEntityPreloadTask
{
	private EntityHandle? Handle;

	private Action<EWaitEntityPreloadResult>? CallBack;

	private EWaitEntityPreloadResult Result;

	private CreatureDataComponent? CreatureData;

	private readonly Dictionary<long, EWaitPreloadId> CreatureDataIdMap = new Dictionary<long, EWaitPreloadId>();

	private readonly Dictionary<int, EWaitPreloadId> PbDataIdMap = new Dictionary<int, EWaitPreloadId>();

	private readonly Dictionary<int, EWaitPreloadId> EntityIdMap = new Dictionary<int, EWaitPreloadId>();

	private string? WaitEntityString;

	private const int WAIT_TIME = 60000;

	private int Count => EntityIdMap.Count + PbDataIdMap.Count + CreatureDataIdMap.Count;

	public WaitEntityPreloadTask(EntityHandle handle, Action<EWaitEntityPreloadResult> callBack)
	{
		Handle = handle;
		CallBack = callBack;
	}

	public void Init()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		CreatureData = ((Entity)Handle.Entity).GetComponent<CreatureDataComponent>();
		EventSystem.Instance.Add<EntityHandle>(EEventName.PreloadEntityFinished, OnPreloadEntityFinished);
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			EntityHandle? handle = Handle;
			if ((handle == null || handle.Valid) && (Result & EWaitEntityPreloadResult.Finished) == 0)
			{
				Result |= EWaitEntityPreloadResult.Timeout;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("CreatureDataId", CreatureData.GetCreatureDataId());
				buffer[1] = ("依赖的实体", WaitEntityString);
				buffer[2] = ("没有预加载的实体", GetDoNotPreloadEntityString());
				instance.Error((ELogModule)9, (ELogAuthor)3, "等待实体超时", (ReadOnlySpan<(string, object)>)buffer);
				DoCallback();
			}
		}), 60000f, (Stat)null, (string)null, true, 1f);
		FilterEntity();
		if (Count == 0)
		{
			DoCallback();
		}
	}

	public void Clear()
	{
		Handle = null;
		CreatureDataIdMap.Clear();
		PbDataIdMap.Clear();
		EntityIdMap.Clear();
		WaitEntityString = null;
		CallBack = null;
	}

	private void FilterEntity()
	{
		foreach (long item in new List<long>(CreatureDataIdMap.Keys))
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(item);
			if (entity != null && entity.Valid && (((Entity)entity.Entity).GetComponent<CreatureDataComponent>().GetPreloadFinished() || entity.IsInit))
			{
				CreatureDataIdMap.Remove(item);
			}
		}
		foreach (int item2 in new List<int>(PbDataIdMap.Keys))
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(item2);
			if (entityByPbDataId != null && entityByPbDataId.Valid && (((Entity)entityByPbDataId.Entity).GetComponent<CreatureDataComponent>().GetPreloadFinished() || entityByPbDataId.IsInit))
			{
				PbDataIdMap.Remove(item2);
			}
		}
		foreach (int item3 in new List<int>(EntityIdMap.Keys))
		{
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(item3);
			if (entityById != null && entityById.Valid && (((Entity)entityById.Entity).GetComponent<CreatureDataComponent>().GetPreloadFinished() || entityById.IsInit))
			{
				EntityIdMap.Remove(item3);
			}
		}
	}

	private void DoCallback()
	{
		EventSystem.Instance.Remove<EntityHandle>(EEventName.PreloadEntityFinished, OnPreloadEntityFinished);
		EventSystem.Instance.Remove<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		Result |= EWaitEntityPreloadResult.Finished;
		CallBack(Result);
		Clear();
	}

	private string GetDoNotPreloadEntityString()
	{
		string text = "";
		if (CreatureDataIdMap.Count != 0)
		{
			foreach (KeyValuePair<long, EWaitPreloadId> item in CreatureDataIdMap)
			{
				long key = item.Key;
				text += $"CreatureDataId:{key},";
			}
		}
		if (PbDataIdMap.Count != 0)
		{
			foreach (KeyValuePair<int, EWaitPreloadId> item2 in PbDataIdMap)
			{
				int key2 = item2.Key;
				text += $"PbDataId:{key2},";
			}
		}
		if (EntityIdMap.Count != 0)
		{
			foreach (KeyValuePair<int, EWaitPreloadId> item3 in EntityIdMap)
			{
				int key3 = item3.Key;
				text += $"EntityId:{key3},";
			}
		}
		return text;
	}

	private void OnPreloadEntityFinished(EntityHandle handle)
	{
		if ((Result & EWaitEntityPreloadResult.Finished) == 0)
		{
			CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
			long creatureDataId = component.GetCreatureDataId();
			int pbDataId = component.GetPbDataId();
			int id = handle.Id;
			bool flag = false;
			if (CreatureDataIdMap.ContainsKey(creatureDataId))
			{
				flag = true;
				CreatureDataIdMap.Remove(creatureDataId);
			}
			if (PbDataIdMap.ContainsKey(pbDataId))
			{
				flag = true;
				PbDataIdMap.Remove(pbDataId);
			}
			if (EntityIdMap.ContainsKey(id))
			{
				flag = true;
				EntityIdMap.Remove(id);
			}
			if (flag && Count == 0)
			{
				DoCallback();
			}
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if ((Result & EWaitEntityPreloadResult.Finished) != 0)
		{
			return;
		}
		if (handle.Id == Handle.Id)
		{
			Result |= EWaitEntityPreloadResult.Cancel;
			DoCallback();
			return;
		}
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		long creatureDataId = component.GetCreatureDataId();
		int pbDataId = component.GetPbDataId();
		int id = handle.Id;
		bool flag = false;
		if (CreatureDataIdMap.ContainsKey(creatureDataId))
		{
			flag = true;
			CreatureDataIdMap.Remove(creatureDataId);
			if (!CreatureModel.Instance.LeavingLevel)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
				buffer[1] = ("被删的实体CreatureDataId", creatureDataId);
				buffer[2] = ("依赖的实体列表", WaitEntityString);
				instance.Error((ELogModule)9, (ELogAuthor)3, "实体需要等待的实体被删了", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		if (PbDataIdMap.ContainsKey(pbDataId))
		{
			flag = true;
			PbDataIdMap.Remove(pbDataId);
			if (!CreatureModel.Instance.LeavingLevel)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
				buffer2[1] = ("被删的实体PbDataId", pbDataId);
				buffer2[2] = ("依赖的实体列表", WaitEntityString);
				instance2.Error((ELogModule)9, (ELogAuthor)3, "实体需要等待的实体被删了", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
		if (EntityIdMap.ContainsKey(id))
		{
			flag = true;
			EntityIdMap.Remove(id);
			if (!CreatureModel.Instance.LeavingLevel)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
				buffer3[1] = ("被删的实体EntityId", id);
				buffer3[2] = ("依赖的实体列表", WaitEntityString);
				instance3.Error((ELogModule)9, (ELogAuthor)3, "实体需要等待的实体被删了", (ReadOnlySpan<(string, object)>)buffer3);
			}
		}
		if (flag)
		{
			Result |= EWaitEntityPreloadResult.Fail;
			if (Count == 0)
			{
				DoCallback();
			}
		}
	}

	public static WaitEntityPreloadTask Create(EntityHandle handle, Action<EWaitEntityPreloadResult> callBack)
	{
		WaitEntityPreloadTask waitEntityPreloadTask = new WaitEntityPreloadTask(handle, callBack);
		waitEntityPreloadTask.Init();
		return waitEntityPreloadTask;
	}
}
