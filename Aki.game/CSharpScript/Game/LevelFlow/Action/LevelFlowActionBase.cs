using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowActionBase : IStaticVariableResetter
{
	public readonly int ActionId;

	private static int SelfIncrementId;

	private bool IsExecute;

	private Action<LevelFlowActionBase, bool>? CompleteCallBack;

	private const int EACH_WAIT_ENTITY_OVER_TIME = 30000;

	static LevelFlowActionBase()
	{
		StaticVariableRegister.RegisterAndExecute((System.Action)CreateStaticDefaultValue, (System.Action)ResetStaticDefaultValue);
	}

	public LevelFlowActionBase()
	{
		ActionId = SelfIncrementId++;
	}

	public void BindCompleteCallBack(Action<LevelFlowActionBase, bool> completeCallBack)
	{
		CompleteCallBack = completeCallBack;
	}

	public void Execute()
	{
		IsExecute = true;
		LogExecuteInfo();
		OnAddEventListener();
		OnExecute();
	}

	public void FinishExecute(bool isSuccess)
	{
		if (IsExecute)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("ActionId", ActionId);
			buffer[1] = ("ActionName", GetType().Name);
			buffer[2] = ("IsSuccess", isSuccess);
			instance.Info((ELogModule)275, (ELogAuthor)59, "行为完成", (ReadOnlySpan<(string, object)>)buffer);
			IsExecute = false;
			OnRemoveEventListener();
			OnComplete(isSuccess);
			CompleteCallBack?.Invoke(this, isSuccess);
			CompleteCallBack = null;
		}
	}

	public void Tick(float deltaTime)
	{
		if (IsExecute)
		{
			OnTick(deltaTime);
		}
	}

	public void Reset()
	{
		IsExecute = false;
		OnReset();
	}

	protected void CreateWaitEntityTask(OneOf<List<int>, int> entityIds)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("行为Id", ActionId);
		buffer[1] = ("EntityIds", ((object)entityIds/*cast due to constrained. prefix*/).ToString());
		instance.Info((ELogModule)275, (ELogAuthor)59, "等待实体创建", (ReadOnlySpan<(string, object)>)buffer);
		int count = 1;
		if (entityIds.IsT1)
		{
			count = entityIds.AsT1.Count;
		}
		if (entityIds.IsT1)
		{
			WaitEntityTask.CreateWithPbDataId("LevelEventBase.CreateWaitEntityTask", entityIds.AsT1, (bool? result) =>
			{
				if (result != true)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("EntityCount", count);
					buffer2[1] = ("EntityIds", entityIds.AsT1.ToString());
					instance2.Error((ELogModule)10, (ELogAuthor)7, "Entity加载超时或已被移除", (ReadOnlySpan<(string, object)>)buffer2);
					FinishExecute(isSuccess: false);
				}
				else
				{
					ExecuteWhenEntitiesReady();
				}
			}, 30000 * count);
		}
		if (!entityIds.IsT2)
		{
			return;
		}
		WaitEntityTask.CreateWithPbDataId("LevelEventBase.CreateWaitEntityTask", entityIds.AsT2, (bool? result) =>
		{
			if (result != true)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("EntityCount", count);
				buffer2[1] = ("EntityIds", entityIds.AsT1.ToString());
				instance2.Error((ELogModule)10, (ELogAuthor)7, "Entity加载超时或已被移除", (ReadOnlySpan<(string, object)>)buffer2);
				FinishExecute(isSuccess: false);
			}
			else
			{
				ExecuteWhenEntitiesReady();
			}
		}, 30000 * count);
	}

	protected void CreateWaitEntityTaskBigInt(OneOf<List<long>, long> entityIds)
	{
		if (LevelGeneralController.Instance.LevelEventLogOpen)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("行为Id", ActionId);
			buffer[1] = ("EntityIds", ((object)entityIds/*cast due to constrained. prefix*/).ToString());
			instance.Info((ELogModule)119, (ELogAuthor)7, "等待实体创建", (ReadOnlySpan<(string, object)>)buffer);
		}
		int count = 1;
		if (entityIds.IsT1)
		{
			count = entityIds.AsT1.Count;
		}
		if (entityIds.IsT1)
		{
			WaitEntityTask.Create("LevelEventBase.CreateWaitEntityTaskBigInt", entityIds.AsT1, (bool? result) =>
			{
				if (result != true)
				{
					Log.Instance.Error((ELogModule)10, (ELogAuthor)7, "Entity加载超时或已被移除", new ReadOnlySpan<(string, object)>(("EntityCount", (object)count)));
					FinishExecute(isSuccess: false);
				}
				else
				{
					ExecuteWhenEntitiesReady();
				}
			}, count * 30000);
		}
		if (!entityIds.IsT2)
		{
			return;
		}
		WaitEntityTask.Create("LevelEventBase.CreateWaitEntityTaskBigInt", entityIds.AsT2, (bool? result) =>
		{
			if (result != true)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)7, "Entity加载超时或已被移除", new ReadOnlySpan<(string, object)>(("EntityCount", (object)count)));
				FinishExecute(isSuccess: false);
			}
			else
			{
				ExecuteWhenEntitiesReady();
			}
		}, count * 30000);
	}

	protected virtual void OnExecute()
	{
	}

	protected virtual void OnAddEventListener()
	{
	}

	protected virtual void OnTick(float deltaTime)
	{
	}

	protected virtual void ExecuteWhenEntitiesReady()
	{
	}

	protected virtual void OnRemoveEventListener()
	{
	}

	protected virtual void OnComplete(bool isSuccess)
	{
	}

	protected virtual void OnReset()
	{
	}

	protected virtual void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		instance.Info((ELogModule)275, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}

	public static void CreateStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}
}
