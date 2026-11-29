using System;
using System.Collections.Generic;
using UnrealEngine.Extension;

[Model(0)]
public class WaitEntityTaskModel : ModelBase
{
	private Dictionary<int, WaitEntityTask>? TaskMap;

	private const int MaxTraversingMapScale = 10000;

	private static WaitEntityTaskModel? _Instance;

	public static WaitEntityTaskModel Instance => _Instance;

	public void OnAddEntity(long creatureDataId, int pbDataId)
	{
		EntityEventHandler(creatureDataId, pbDataId, isAdd: true);
	}

	public void OnRemoveEntity(long creatureDataId, int pbDataId)
	{
		EntityEventHandler(creatureDataId, pbDataId, isAdd: false);
	}

	protected override bool OnInit()
	{
		TaskMap = new Dictionary<int, WaitEntityTask>();
		return true;
	}

	protected override bool OnClear()
	{
		TaskMap?.Clear();
		return true;
	}

	public void AddTask(int taskId, WaitEntityTask task)
	{
		Dictionary<int, WaitEntityTask>? taskMap = TaskMap;
		if (taskMap == null || !taskMap.TryAdd(taskId, task))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("taskId", taskId);
			buffer[1] = ("task", task);
			buffer[2] = ("TaskMap", TaskMap);
			instance.Error((ELogModule)9, (ELogAuthor)73, "[WaitEntityTaskModel] AddTask 尝试用一个已经存在的任务ID添加新任务, 阻止添加", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void RemoveTask(int taskId)
	{
		TaskMap?.Remove(taskId);
	}

	private void EntityEventHandler(long creatureDataId, int pbDataId, bool isAdd)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (TaskMap == null)
		{
			return;
		}
		int count = TaskMap.Count;
		PoolArray<WaitEntityTask> val = PoolArrayExtensions.ToPoolArray<WaitEntityTask>((IEnumerable<WaitEntityTask>)TaskMap.Values);
		try
		{
			PoolArrayEnumerator<WaitEntityTask> enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					WaitEntityTask current = enumerator.Current;
					if (isAdd)
					{
						current.OnAddEntity(creatureDataId, pbDataId);
					}
					else
					{
						current.OnRemoveEntity(creatureDataId, pbDataId);
					}
					if (TaskMap.Count - count >= 10000)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("creatureDataId", creatureDataId);
						buffer[1] = ("pbDataId", pbDataId);
						buffer[2] = ("task", current);
						instance.Error((ELogModule)9, (ELogAuthor)73, "[WaitEntityTaskModel] 可能是WaitEntityTask的Callback中又创建了WaitEntityTask，导致死循环, 请检查", (ReadOnlySpan<(string, object)>)buffer);
						break;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		finally
		{
			((IDisposable)val/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public static WaitEntityTaskModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new WaitEntityTaskModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WaitEntityTaskModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
