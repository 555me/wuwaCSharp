using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[Controller(0)]
public class WaitEntityTaskController : ControllerBase
{
	private int TaskId;

	private static WaitEntityTaskController? _Instance;

	public static WaitEntityTaskController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnAddEntity);
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnAddEntity));
		EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		return true;
	}

	private void OnAddEntity(EAddEntityType addType, EntityHandle handle, AActor? actor)
	{
		WorldEntity? entity = handle.Entity;
		CreatureDataComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		long? num = obj?.GetCreatureDataId();
		int? num2 = obj?.GetPbDataId();
		WaitEntityTaskModel.Instance.OnAddEntity(num.GetValueOrDefault(), num2.GetValueOrDefault());
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		WorldEntity? entity = handle.Entity;
		CreatureDataComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		long? num = obj?.GetCreatureDataId();
		int? num2 = obj?.GetPbDataId();
		WaitEntityTaskModel.Instance.OnRemoveEntity(num.GetValueOrDefault(), num2.GetValueOrDefault());
	}

	public int AddTask(WaitEntityTask task)
	{
		int num = TaskId++;
		WaitEntityTaskModel.Instance.AddTask(num, task);
		return num;
	}

	public void RemoveTask(int taskId)
	{
		WaitEntityTaskModel.Instance.RemoveTask(taskId);
	}

	public static WaitEntityTaskController GetOrCreateInstance()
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
		_Instance = new WaitEntityTaskController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WaitEntityTaskController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
