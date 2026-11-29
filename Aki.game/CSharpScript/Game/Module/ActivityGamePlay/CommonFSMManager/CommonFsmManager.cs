using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.ActivityGamePlay.CommonFSMManager;

public abstract class CommonFsmManager<TStateClass, TStateType> where TStateClass : ActivityGameplayTurnStateBase<TStateType> where TStateType : struct, Enum
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChangeState_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonFsmManager<TStateClass, TStateType> _003C_003E4__this;

		public TStateType stateType;

		private TStateClass _003CnextStateInstance_003E5__2;

		private TStateType? _003ColdType_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonFsmManager<TStateClass, TStateType> commonFsmManager = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				Log instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer;
				switch (num)
				{
				default:
					if (commonFsmManager.IsChangingState)
					{
						commonFsmManager.PendingStateType = stateType;
					}
					else if (!commonFsmManager.CheckCanChangeState(commonFsmManager.CurrentStateType, stateType))
					{
						commonFsmManager.PendingStateType = null;
					}
					else
					{
						_003CnextStateInstance_003E5__2 = commonFsmManager.GetStateInstance(stateType);
						if (_003CnextStateInstance_003E5__2 != null)
						{
							commonFsmManager.IsChangingState = true;
							_003ColdType_003E5__3 = ((commonFsmManager.CurrentState != null) ? new TStateType?(commonFsmManager.CurrentStateType) : ((TStateType?)null));
							if (commonFsmManager.CurrentState != null)
							{
								commonFsmManager.CurrentState.Exit(stateType);
								val2 = commonFsmManager.CurrentState.ExitAsync(stateType);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeState_003Ed__13>(ref val, ref this);
									return;
								}
								goto IL_015e;
							}
							goto IL_0165;
						}
						commonFsmManager.PendingStateType = null;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015e;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fe;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01fe:
					val.GetResult();
					instance = Log.Instance;
					buffer = default;
					buffer[0] = ("prev", _003ColdType_003E5__3);
					buffer[1] = ("cur", stateType);
					instance.Info((ELogModule)202, (ELogAuthor)78, "CommonFsmManager 状态转换", (ReadOnlySpan<(string, object)>)buffer);
					commonFsmManager.IsChangingState = false;
					if (commonFsmManager.PendingStateType.HasValue)
					{
						TStateType value = commonFsmManager.PendingStateType.Value;
						commonFsmManager.PendingStateType = null;
						val2 = commonFsmManager.ChangeState(value);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeState_003Ed__13>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_015e:
					val.GetResult();
					goto IL_0165;
					IL_0165:
					commonFsmManager.CurrentStateType = stateType;
					commonFsmManager.CurrentState = _003CnextStateInstance_003E5__2;
					commonFsmManager.CurrentState.Enter(_003ColdType_003E5__3);
					val2 = commonFsmManager.CurrentState.EnterAsync(_003ColdType_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeState_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_01fe;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnextStateInstance_003E5__2 = null;
				_003ColdType_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnextStateInstance_003E5__2 = null;
			_003ColdType_003E5__3 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	protected Dictionary<TStateType, List<TStateType>> StateParentInfo = new Dictionary<TStateType, List<TStateType>>();

	protected Dictionary<TStateType, TStateClass> StateMap = new Dictionary<TStateType, TStateClass>();

	protected TStateType CurrentStateType;

	protected TStateClass? CurrentState;

	private bool IsChangingState;

	private bool IsInited;

	private TStateType? PendingStateType;

	public void Init()
	{
		if (IsInited)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)78, "CommonFsmManager 重复初始化", default(ReadOnlySpan<(string, object)>));
			return;
		}
		InitState();
		IsInited = true;
	}

	protected abstract void InitState();

	public void Clear()
	{
		if (IsInited)
		{
			if (CurrentState != null)
			{
				CurrentState.Exit(null);
			}
			CurrentState = null;
			CurrentStateType = default;
			StateMap.Clear();
			StateParentInfo.Clear();
			IsChangingState = false;
			IsInited = false;
			PendingStateType = null;
		}
	}

	public void Tick(float deltaTime)
	{
		if (!IsChangingState && CurrentState != null)
		{
			CurrentState.Tick(deltaTime);
		}
	}

	protected void RegisterTransition(TStateType from, List<TStateType> to)
	{
		if (StateParentInfo.ContainsKey(from))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)78, "CommonFsmManager 状态流转重复", new ReadOnlySpan<(string, object)>(("from", (object)from)));
		}
		else
		{
			StateParentInfo[from] = to;
		}
	}

	protected void RegisterState(TStateType type, TStateClass stateClass)
	{
		if (StateMap.ContainsKey(type))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)78, "CommonFsmManager 注册状态失败", new ReadOnlySpan<(string, object)>(("stateType", (object)stateClass)));
		}
		else
		{
			StateMap[type] = stateClass;
		}
	}

	[AsyncStateMachine(typeof(CommonFsmManager<, >._003CChangeState_003Ed__13))]
	public UniTask ChangeState(TStateType stateType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeState_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.stateType = stateType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeState_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TStateClass? GetStateInstance(TStateType stateType)
	{
		if (!StateMap.ContainsKey(stateType))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)78, "CommonFsmManager 获取状态实例失败", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return StateMap[stateType];
	}

	public TStateType GetCurrentStateType()
	{
		return CurrentStateType;
	}

	public TStateClass? GetCurrentState()
	{
		return CurrentState;
	}

	protected bool CheckCanChangeState(TStateType curStateType, TStateType nextStateType)
	{
		if (CurrentState == null)
		{
			return true;
		}
		if (!StateParentInfo.TryGetValue(curStateType, out List<TStateType> value))
		{
			return false;
		}
		return value.Contains(nextStateType);
	}
}
