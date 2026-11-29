using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class SurvivorsRogueCommandBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COpenView_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass22_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter<int?> _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_0071: Unknown result type (might be due to invalid IL or missing references)
				//IL_0076: Unknown result type (might be due to invalid IL or missing references)
				//IL_007d: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00af: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_0058: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass22_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					Awaiter<int?> val;
					Awaiter<bool> val2;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0106;
						}
						if (!UiManager.Instance.IsViewOpen(obj.viewName))
						{
							goto IL_0094;
						}
						val2 = UiManager.Instance.CloseViewAsync(obj.viewName).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003COpenView_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val2.GetResult();
					goto IL_0094;
					IL_0106:
					val.GetResult();
					result = true;
					goto end_IL_000e;
					IL_0094:
					val = UiManager.Instance.OpenViewAsync(obj.viewName, obj.viewData).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003C_003COpenView_003Eb__0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_0106;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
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

		public EUiViewName viewName;

		public SurvivorsRogueCommandViewData viewData;

		[AsyncStateMachine(typeof(_003C_003COpenView_003Eb__0_003Ed))]
		internal UniTask<bool> _003COpenView_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	public int IncId = -1;

	protected int StepSize = 1;

	protected int CurrentStep = -1;

	protected ISurvivorsRogueCommandView? ViewProxy;

	public bool InForeground;

	public SurvivorsOpData Data;

	public bool AfterDelete;

	public readonly ESurvivorsRogueCommandType Type;

	public bool IsFinished => CurrentStep >= StepSize;

	public bool IsStarted => CurrentStep >= 0;

	public SurvivorsRogueCommandBase(ESurvivorsRogueCommandType type)
	{
		Type = type;
	}

	public override string ToString()
	{
		return $"[Command] {IncId}";
	}

	public void SetForegroundStatus(bool inForeground)
	{
		bool inForeground2 = InForeground;
		if (inForeground2 == inForeground)
		{
			return;
		}
		InForeground = inForeground;
		if (!IsStarted || IsFinished)
		{
			return;
		}
		bool inForeground3 = InForeground;
		if (inForeground2 != inForeground3)
		{
			if (inForeground3)
			{
				Back2Fore();
			}
			else
			{
				Fore2Back();
			}
		}
	}

	public void Update(SurvivorsOpData data)
	{
		Data = data;
		IncId = Data.IncId;
		OnUpdate();
		ViewProxy?.Refresh();
	}

	public void TryStartExecute()
	{
		if (!IsStarted && InForeground)
		{
			CurrentStep = 0;
			OnStartExecute();
		}
	}

	public void Execute()
	{
		if (!IsFinished && InForeground)
		{
			CurrentStep++;
			if (IsFinished)
			{
				Finish();
			}
			else
			{
				OnExecute();
			}
		}
	}

	public void BindView(ISurvivorsRogueCommandView? viewProxy)
	{
		ViewProxy = viewProxy;
		OnBindView();
	}

	private void Finish()
	{
		OnFinish();
	}

	public void Delete()
	{
		OnDelete();
		if (CanCloseViewOnDelete())
		{
			ViewProxy?.CloseView();
		}
		ViewProxy = null;
		AfterDelete = true;
	}

	public void RequestCommand(int[] executeIds, Action<bool>? callback = null)
	{
		if (!InForeground)
		{
			callback?.Invoke(obj: false);
		}
		else
		{
			SurvivorsRogueController.Instance.RequestCommandOperation(IncId, executeIds, callback);
		}
	}

	protected void OpenView(EUiViewName viewName, bool isMultipleView)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass22_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass22_0();
		CS_0024_003C_003E8__locals6.viewName = viewName;
		CS_0024_003C_003E8__locals6.viewData = new SurvivorsRogueCommandViewData(IncId, isMultipleView);
		if (isMultipleView)
		{
			UiManager.Instance.OpenView(CS_0024_003C_003E8__locals6.viewName, CS_0024_003C_003E8__locals6.viewData);
			return;
		}
		AsyncTask task = new AsyncTask($"SurvivorsRogueCommandBase.Open{CS_0024_003C_003E8__locals6.viewName}", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass22_0._003C_003COpenView_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass22_0._003C_003COpenView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals6;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass22_0._003C_003COpenView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		TaskSystem.Instance.AddTask(task);
		TaskSystem.Instance.Run();
	}

	protected virtual void OnUpdate()
	{
	}

	protected virtual void Back2Fore()
	{
	}

	protected virtual void Fore2Back()
	{
	}

	protected virtual void OnStartExecute()
	{
	}

	protected virtual void OnExecute()
	{
	}

	protected virtual void OnFinish()
	{
	}

	protected virtual void OnDelete()
	{
	}

	protected virtual void OnBindView()
	{
	}

	protected virtual bool CanCloseViewOnDelete()
	{
		return true;
	}
}
