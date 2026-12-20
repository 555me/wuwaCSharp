using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay;

public class LevelEventBase
{
	public const int EACH_WAIT_ENTITY_OVER_TIME = 30000;

	public int GroupId;

	public string Type = "";

	public bool IsWaitEnd;

	public bool IsAsync;

	public int SessionId = -1;

	public int ActionIndex;

	public string ActionGuid = "";

	private bool IsFinished;

	public GeneralContext? BaseContext;

	public int Id { get; }

	public LevelEventBase(int id)
	{
		Id = id;
	}

	public virtual void ExecuteAction(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		BaseContext = context;
		if (LevelGeneralController.Instance.LevelEventLogOpen)
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)19, "LevelEvent:开始执行行为", new ReadOnlySpan<(string, object)>(("行为类型", (object)Type)));
		}
		if (AutoRunModel.Instance.IsInLogicTreeGmMode())
		{
			ExecuteInGm(inParams, context, actionId);
		}
		else
		{
			if (LevelGeneralBaseFrameScheduler.Instance.PushActionToFrameScheduler(this, inParams, context, actionId))
			{
				return;
			}
			if (context is CombinationContext combinationContext)
			{
				EntityContext contextByType = combinationContext.GetContextByType<EntityContext>(EGeneralContextType.Entity);
				if (contextByType == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("行为类型", Type);
					buffer[1] = ("ActionId", actionId);
					instance.Info((ELogModule)122, (ELogAuthor)80, "CombinationContext内不包含EntityContext, 直接传递CombinationContext", (ReadOnlySpan<(string, object)>)buffer);
					ExecuteNew(inParams, context, actionId);
				}
				else
				{
					ExecuteNew(inParams, contextByType, actionId);
				}
			}
			else
			{
				ExecuteNew(inParams, context, actionId);
			}
		}
	}

	public virtual void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
	}

	protected virtual void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		ExecuteNew(inParams, context, actionId);
	}

	protected void CreateWaitEntityTask(List<int> entityIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CreateWaitEntityTaskInternal(OneOf<List<int>, int>.op_Implicit(entityIds));
	}

	protected void CreateWaitEntityTask(int entityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CreateWaitEntityTaskInternal(OneOf<List<int>, int>.op_Implicit(entityId));
	}

	private void CreateWaitEntityTaskInternal(OneOf<List<int>, int> entityIds)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (LevelGeneralController.Instance.LevelEventLogOpen)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("行为类型", Type);
			buffer[1] = ("EntityIds", ((object)entityIds/*cast due to constrained. prefix*/).ToString());
			instance.Info((ELogModule)122, (ELogAuthor)7, "等待实体创建", (ReadOnlySpan<(string, object)>)buffer);
		}
		int count = 1;
		if (entityIds.IsT1)
		{
			count = entityIds.AsT1.Count;
			WaitEntityTask.CreateWithPbDataId("LevelEventBase.CreateWaitEntityTask", entityIds.AsT1, (bool? result) =>
			{
				if (result != true)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("EntityCount", count);
					buffer2[1] = ("EntityIds", entityIds.AsT1);
					instance2.Error((ELogModule)10, (ELogAuthor)7, "Entity加载超时或已被移除", (ReadOnlySpan<(string, object)>)buffer2);
					FinishExecute(value: false);
				}
				else
				{
					ExecuteWhenEntitiesReady();
				}
			}, 30000 * count);
			return;
		}
		WaitEntityTask.CreateWithPbDataId("LevelEventBase.CreateWaitEntityTask", entityIds.AsT2, (bool? result) =>
		{
			if (result != true)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("EntityCount", count);
				buffer2[1] = ("EntityIds", entityIds.AsT2);
				instance2.Error((ELogModule)10, (ELogAuthor)7, "Entity加载超时或已被移除", (ReadOnlySpan<(string, object)>)buffer2);
				FinishExecute(value: false);
			}
			else
			{
				ExecuteWhenEntitiesReady();
			}
		}, 30000 * count);
	}

	protected void CreateWaitEntityTaskBigInt(List<long> entityIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CreateWaitEntityTaskBigIntInternal(OneOf<List<long>, long>.op_Implicit(entityIds));
	}

	protected void CreateWaitEntityTaskBigInt(long entityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CreateWaitEntityTaskBigIntInternal(OneOf<List<long>, long>.op_Implicit(entityId));
	}

	private void CreateWaitEntityTaskBigIntInternal(OneOf<List<long>, long> entityIds)
	{
		if (LevelGeneralController.Instance.LevelEventLogOpen)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("行为类型", Type);
			buffer[1] = ("EntityIds", ((object)entityIds/*cast due to constrained. prefix*/).ToString());
			instance.Info((ELogModule)122, (ELogAuthor)7, "等待实体创建", (ReadOnlySpan<(string, object)>)buffer);
		}
		int count = 1;
		if (entityIds.IsT1)
		{
			count = entityIds.AsT1.Count;
			WaitEntityTask.Create("LevelEventBase.CreateWaitEntityTaskBigInt", entityIds.AsT1, (bool? result) =>
			{
				if (result != true)
				{
					Log.Instance.Error((ELogModule)10, (ELogAuthor)7, "Entity加载超时或已被移除", new ReadOnlySpan<(string, object)>(("EntityCount", (object)count)));
					FinishExecute(value: false);
				}
				else
				{
					ExecuteWhenEntitiesReady();
				}
			}, count * 30000);
			return;
		}
		WaitEntityTask.Create("LevelEventBase.CreateWaitEntityTaskBigInt", entityIds.AsT2, (bool? result) =>
		{
			if (result != true)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)7, "Entity加载超时或已被移除", new ReadOnlySpan<(string, object)>(("EntityCount", (object)count)));
				FinishExecute(value: false);
			}
			else
			{
				ExecuteWhenEntitiesReady();
			}
		}, count * 30000);
	}

	protected virtual void ExecuteWhenEntitiesReady()
	{
	}

	public void OpenTick()
	{
		IsWaitEnd = true;
		IsFinished = false;
		EventSystem.Instance.Emit(EEventName.AddToTickList, p1: true, this);
	}

	public virtual bool Tick(float deltaTime)
	{
		OnTick(deltaTime);
		return IsFinished;
	}

	protected virtual void OnTick(float deltaTime)
	{
	}

	protected void FinishExecute(bool value, bool isError = false, bool showLog = true)
	{
		IsFinished = value;
		if (!IsFinished)
		{
			Failure(isError, showLog);
		}
	}

	public void Finish()
	{
		OnFinish();
		UpdateGuarantee();
		Release();
		if (LevelGeneralController.Instance.LevelEventLogOpen)
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)19, "LevelEvent:行为执行完毕_NodeFinished", new ReadOnlySpan<(string, object)>(("行为类型", (object)Type)));
		}
		EventSystem.Instance.Emit(EEventName.HandleNextAction, GroupId);
	}

	protected virtual void OnFinish()
	{
	}

	public void UpdateGuarantee()
	{
		OnUpdateGuarantee();
	}

	protected virtual void OnUpdateGuarantee()
	{
	}

	public void Failure(bool isError = false, bool showLog = true)
	{
		if (GlobalData.IsPlayInEditor)
		{
			EventSystem.Instance.Emit(EEventName.GmHandleActionFailed, BaseContext, ActionIndex);
		}
		OnFailure();
		Release();
		Log.Instance.Info((ELogModule)122, (ELogAuthor)19, "LevelEvent:行为执行失败", new ReadOnlySpan<(string, object)>(("行为类型", (object)Type)));
		EventSystem.Instance.Emit(EEventName.HandleActionFailure, GroupId, Type, isError, showLog);
	}

	protected virtual void OnFailure()
	{
	}

	public virtual void Release()
	{
		if (IsWaitEnd)
		{
			EventSystem.Instance.Emit(EEventName.AddToTickList, p1: false, this);
		}
	}

	public void Reset()
	{
		OnReset();
		GroupId = 0;
		IsWaitEnd = false;
		IsFinished = true;
		IsAsync = false;
		SessionId = -1;
		ActionIndex = -1;
	}

	protected virtual void OnReset()
	{
	}
}
