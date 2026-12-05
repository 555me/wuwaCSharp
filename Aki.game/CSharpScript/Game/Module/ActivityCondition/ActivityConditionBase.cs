using System;
using System.Threading;

namespace CSharpScript.Game.Module.ActivityCondition;

public abstract class ActivityConditionBase
{
	[StaticVariableRuleIgnore]
	private static long NextUniqueId;

	private Action? FinishCallback;

	public long UniqueId { get; private set; }

	public int ConditionId { get; private set; }

	internal bool CanListen => CanListenInternal;

	internal EActivityConditionState State { get; private set; }

	protected virtual bool CanListenInternal => false;

	internal bool Initialize(int conditionId, ConditionParams conditionParams)
	{
		return InitializeCore(conditionId, () => OnInitialize(conditionParams));
	}

	protected bool InitializeCore(int conditionId, Func<bool> initializeAction)
	{
		if (State != EActivityConditionState.Idle)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("conditionId", ConditionId);
			buffer[1] = ("uniqueId", UniqueId);
			buffer[2] = ("conditionType", GetType().Name);
			buffer[3] = ("state", State);
			instance.Error((ELogModule)121, (ELogAuthor)59, "[ActivityCondition] Condition 状态异常，无法初始化", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		State = EActivityConditionState.Initializing;
		UniqueId = Interlocked.Increment(ref NextUniqueId);
		ConditionId = conditionId;
		bool removeEventListener = false;
		try
		{
			if (!initializeAction() || !ValidateInitialized())
			{
				return RollbackInitialization(removeEventListener: false);
			}
			removeEventListener = true;
			OnAddEventListener();
			State = EActivityConditionState.Active;
			return true;
		}
		catch (Exception ex)
		{
			State = EActivityConditionState.Faulted;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("conditionId", ConditionId);
			buffer2[1] = ("uniqueId", UniqueId);
			buffer2[2] = ("conditionType", GetType().Name);
			instance2.ErrorWithStack((ELogModule)121, (ELogAuthor)59, "[ActivityCondition] Condition 初始化异常", ex, (ReadOnlySpan<(string, object)>)buffer2);
			CleanupFaulted(removeEventListener);
			return false;
		}
	}

	public bool Check()
	{
		if (State != EActivityConditionState.Active)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("conditionId", ConditionId);
			buffer[1] = ("uniqueId", UniqueId);
			buffer[2] = ("conditionType", GetType().Name);
			buffer[3] = ("state", State);
			instance.Error((ELogModule)121, (ELogAuthor)59, "[ActivityCondition] 当前状态不允许执行 Check", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (ActivityConditionCenter.Instance.IsGmForced(ConditionId))
		{
			return true;
		}
		try
		{
			return OnCheck();
		}
		catch (Exception ex)
		{
			State = EActivityConditionState.Faulted;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("conditionId", ConditionId);
			buffer2[1] = ("uniqueId", UniqueId);
			buffer2[2] = ("conditionType", GetType().Name);
			instance2.ErrorWithStack((ELogModule)121, (ELogAuthor)59, "[ActivityCondition] Condition 检查异常", ex, (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
	}

	protected void FinishExecute()
	{
		if (State == EActivityConditionState.Active)
		{
			bool flag = Check();
			if (flag || State == EActivityConditionState.Faulted)
			{
				InvokeFinishCallback(flag);
			}
		}
	}

	protected void FinishExecute(bool isSuccess)
	{
		if (State == EActivityConditionState.Active)
		{
			InvokeFinishCallback(isSuccess);
		}
	}

	private void InvokeFinishCallback(bool isSuccess)
	{
		Action finishCallback = FinishCallback;
		if (finishCallback == null)
		{
			return;
		}
		long uniqueId = UniqueId;
		int conditionId = ConditionId;
		bool flag = ActivityConditionCenter.Instance.TryGetCondition(uniqueId, out ActivityConditionBase _);
		if (flag)
		{
			FinishCallback = null;
		}
		try
		{
			if (isSuccess || !flag)
			{
				finishCallback();
			}
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("conditionId", conditionId);
			buffer[1] = ("uniqueId", uniqueId);
			instance.ErrorWithStack((ELogModule)121, (ELogAuthor)59, "[ActivityCondition] Condition 业务回调异常", ex, (ReadOnlySpan<(string, object)>)buffer);
		}
		finally
		{
			if (flag)
			{
				ActivityConditionCenter.Instance.Unregister(uniqueId);
			}
		}
	}

	internal void Recheck()
	{
		FinishExecute();
	}

	internal bool SetFinishCallback(Action finishCallback)
	{
		if (State != EActivityConditionState.Active || FinishCallback != null)
		{
			return false;
		}
		FinishCallback = finishCallback;
		return true;
	}

	internal bool Clear()
	{
		if (State == EActivityConditionState.Idle || State == EActivityConditionState.Clearing)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("conditionId", ConditionId);
			buffer[1] = ("uniqueId", UniqueId);
			buffer[2] = ("conditionType", GetType().Name);
			buffer[3] = ("state", State);
			instance.Error((ELogModule)121, (ELogAuthor)59, "[ActivityCondition] Condition 重复清理", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		State = EActivityConditionState.Clearing;
		FinishCallback = null;
		if (!CleanupHooks(removeEventListener: true, "Condition 清理异常，实例不会重新进入对象池"))
		{
			State = EActivityConditionState.Faulted;
			return false;
		}
		ResetBaseData();
		State = EActivityConditionState.Idle;
		return true;
	}

	private bool RollbackInitialization(bool removeEventListener)
	{
		State = EActivityConditionState.Clearing;
		FinishCallback = null;
		if (CleanupHooks(removeEventListener, "Condition 初始化回滚异常"))
		{
			ResetBaseData();
			State = EActivityConditionState.Idle;
		}
		else
		{
			State = EActivityConditionState.Faulted;
		}
		return false;
	}

	private void CleanupFaulted(bool removeEventListener)
	{
		FinishCallback = null;
		CleanupHooks(removeEventListener, "Faulted Condition 清理仍然异常");
	}

	private bool CleanupHooks(bool removeEventListener, string errorMessage)
	{
		bool result = true;
		if (removeEventListener)
		{
			try
			{
				OnRemoveEventListener();
			}
			catch (Exception ex)
			{
				result = false;
				Log instance = Log.Instance;
				string text = "[ActivityCondition] " + errorMessage + "：移除事件监听失败";
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("conditionId", ConditionId);
				buffer[1] = ("uniqueId", UniqueId);
				buffer[2] = ("conditionType", GetType().Name);
				instance.ErrorWithStack((ELogModule)121, (ELogAuthor)59, text, ex, (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		try
		{
			OnClear();
		}
		catch (Exception ex2)
		{
			result = false;
			Log instance2 = Log.Instance;
			string text2 = "[ActivityCondition] " + errorMessage + "：清理字段失败";
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("conditionId", ConditionId);
			buffer2[1] = ("uniqueId", UniqueId);
			buffer2[2] = ("conditionType", GetType().Name);
			instance2.ErrorWithStack((ELogModule)121, (ELogAuthor)59, text2, ex2, (ReadOnlySpan<(string, object)>)buffer2);
		}
		return result;
	}

	private void ResetBaseData()
	{
		UniqueId = 0L;
		ConditionId = 0;
	}

	protected virtual bool OnInitialize(ConditionParams conditionParams)
	{
		return false;
	}

	protected virtual bool ValidateInitialized()
	{
		return true;
	}

	protected abstract bool OnCheck();

	protected virtual void OnAddEventListener()
	{
	}

	protected virtual void OnRemoveEventListener()
	{
	}

	protected virtual void OnClear()
	{
	}
}
