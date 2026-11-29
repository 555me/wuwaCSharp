using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleTopPanelHookCenter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnInitAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleTopPanelHookCenter _003C_003E4__this;

		public TopPanel topPanel;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleTopPanelHookCenter battleTopPanelHookCenter = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<IBattleTopPanelHook>.Enumerator enumerator = battleTopPanelHookCenter.Hooks.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IBattleTopPanelHook current = enumerator.Current;
							list.Add(current.OnInitAsync(topPanel));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnInitAsync_003Ed__2>(ref val2, ref this);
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
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private List<IBattleTopPanelHook> Hooks => BattleUiModel.Instance.TopPanelHooks;

	[AsyncStateMachine(typeof(_003COnInitAsync_003Ed__2))]
	public UniTask OnInitAsync(TopPanel topPanel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnInitAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.topPanel = topPanel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnInitAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnShow(TopPanel topPanel)
	{
		foreach (IBattleTopPanelHook hook in Hooks)
		{
			hook.OnShow(topPanel);
		}
	}

	public void OnHide(TopPanel topPanel)
	{
		foreach (IBattleTopPanelHook hook in Hooks)
		{
			hook.OnHide(topPanel);
		}
	}

	public void OnAddEventListener(TopPanel topPanel)
	{
		foreach (IBattleTopPanelHook hook in Hooks)
		{
			hook.OnAddEventListener(topPanel);
		}
	}

	public void OnRemoveEventListener(TopPanel topPanel)
	{
		foreach (IBattleTopPanelHook hook in Hooks)
		{
			hook.OnRemoveEventListener(topPanel);
		}
	}

	public void OnRefresh(TopPanel topPanel)
	{
		foreach (IBattleTopPanelHook hook in Hooks)
		{
			hook.OnRefresh(topPanel);
		}
	}

	public void OnReset(TopPanel topPanel)
	{
		foreach (IBattleTopPanelHook hook in Hooks)
		{
			hook.OnReset(topPanel);
		}
		Clear();
	}

	public void Clear()
	{
		BattleUiModel.Instance.TopPanelHooks.Clear();
	}
}
