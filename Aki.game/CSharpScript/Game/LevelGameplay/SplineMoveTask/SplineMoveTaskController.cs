using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

[TickController(0)]
public class SplineMoveTaskController : ControllerBase
{
	private readonly List<SplineMoveTaskBase> TickTasks = new List<SplineMoveTaskBase>();

	private readonly Dictionary<long, List<SplineMoveTaskBase>> EntitySplineMoveTasks = new Dictionary<long, List<SplineMoveTaskBase>>();

	private static SplineMoveTaskController? _Instance;

	public static SplineMoveTaskController Instance => _Instance;

	protected override void OnTick(float delta)
	{
		TickTasks.Clear();
		foreach (List<SplineMoveTaskBase> value in EntitySplineMoveTasks.Values)
		{
			TickTasks.AddRange(value);
		}
		foreach (SplineMoveTaskBase tickTask in TickTasks)
		{
			tickTask.TickTask(delta);
		}
		TickTasks.Clear();
	}

	protected override bool OnInit()
	{
		if (!EventSystem.Instance.Has(EEventName.ClearWorld, OnClearWorld))
		{
			EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		}
		return true;
	}

	protected override bool OnClear()
	{
		if (EventSystem.Instance.Has(EEventName.ClearWorld, OnClearWorld))
		{
			EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		}
		return true;
	}

	public List<SplineMoveTaskBase>? GetEntitySplineMoveTasks(long entityId)
	{
		EntitySplineMoveTasks.TryGetValue(entityId, out List<SplineMoveTaskBase> value);
		return value;
	}

	public SplineMoveTaskBase? GetEntityCurSplineMoveTask(long entityId)
	{
		if (EntitySplineMoveTasks.TryGetValue(entityId, out List<SplineMoveTaskBase> value) && value != null && value.Count > 0)
		{
			return value[0];
		}
		return null;
	}

	public void EndEntityTasks(long entityId)
	{
		List<SplineMoveTaskBase> entitySplineMoveTasks = GetEntitySplineMoveTasks(entityId);
		if (entitySplineMoveTasks == null || entitySplineMoveTasks.Count == 0)
		{
			return;
		}
		foreach (SplineMoveTaskBase item in new List<SplineMoveTaskBase>(entitySplineMoveTasks))
		{
			item.EndTask(success: false);
		}
	}

	public bool RegisterTask(SplineMoveTaskBase task)
	{
		if (!task.EntityHandle.Valid)
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)40, "[SplineMoveTaskController] Task所属实体非valid，不允许注册", new ReadOnlySpan<(string, object)>(("EntityId", (object)task.EntityHandle.Id)));
			return false;
		}
		if (!EntitySplineMoveTasks.TryGetValue(task.EntityHandle.Id, out List<SplineMoveTaskBase> value) || value == null)
		{
			value = new List<SplineMoveTaskBase>();
			EntitySplineMoveTasks[task.EntityHandle.Id] = value;
		}
		else if (value.Contains(task))
		{
			Log.Instance.Warn((ELogModule)109, (ELogAuthor)40, "[SplineMoveTaskController] Task已注册过，可能存在错误导致重复注册", new ReadOnlySpan<(string, object)>(("EntityId", (object)task.EntityHandle.Id)));
			return true;
		}
		value.Add(task);
		if (task.EntityHandle != null && !EventSystem.Instance.HasWithTarget((object)task.EntityHandle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity)))
		{
			EventSystem.Instance.AddWithTarget((object)task.EntityHandle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		}
		return true;
	}

	public bool UnregisterTask(SplineMoveTaskBase task)
	{
		if (EntitySplineMoveTasks.TryGetValue(task.EntityHandle.Id, out List<SplineMoveTaskBase> value) && value != null)
		{
			int num = value.IndexOf(task);
			if (num != -1)
			{
				value.RemoveAt(num);
			}
		}
		if (task.EntityHandle != null && EventSystem.Instance.HasWithTarget((object)task.EntityHandle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity)))
		{
			EventSystem.Instance.RemoveWithTarget((object)task.EntityHandle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		}
		return true;
	}

	protected void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		Log.Instance.Warn((ELogModule)109, (ELogAuthor)40, "[SplineMoveTaskController] 检测到移动实体被销毁，直接结束Task", new ReadOnlySpan<(string, object)>(("EntityId", (object)handle.Id)));
		List<SplineMoveTaskBase> entitySplineMoveTasks = GetEntitySplineMoveTasks(handle.Id);
		if (entitySplineMoveTasks == null || entitySplineMoveTasks.Count == 0)
		{
			return;
		}
		foreach (SplineMoveTaskBase item in new List<SplineMoveTaskBase>(entitySplineMoveTasks))
		{
			item.EndTask(success: false);
		}
	}

	protected void OnClearWorld()
	{
		Log.Instance.Warn((ELogModule)109, (ELogAuthor)40, "[SplineMoveTaskController]检测到世界清理，结束所有Task", default(ReadOnlySpan<(string, object)>));
		List<SplineMoveTaskBase> list = new List<SplineMoveTaskBase>();
		foreach (KeyValuePair<long, List<SplineMoveTaskBase>> entitySplineMoveTask in EntitySplineMoveTasks)
		{
			List<SplineMoveTaskBase> value = entitySplineMoveTask.Value;
			if (value != null && value.Count != 0)
			{
				list.AddRange(value);
			}
		}
		foreach (SplineMoveTaskBase item in list)
		{
			item.EndTask(success: false);
		}
	}

	public static SplineMoveTaskController GetOrCreateInstance()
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
		_Instance = new SplineMoveTaskController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SplineMoveTaskController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
