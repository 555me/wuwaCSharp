using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

internal class DropCatchGameplayPanelViewPool<T> where T : DropCatchGameplayPoolPanelBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public DropCatchGameplayPanelViewPool<T> _003C_003E4__this;

		public T capturedView;

		internal void _003CGetAsync_003Eb__0(DropCatchGameplayPoolPanelBase _)
		{
			_003C_003E4__this.Recycle(capturedView);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public DropCatchGameplayPanelViewPool<T> _003C_003E4__this;

		private _003C_003Ec__DisplayClass4_0 _003C_003E8__1;

		private Awaiter<T> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayPanelViewPool<T> dropCatchGameplayPanelViewPool = _003C_003E4__this;
			T result;
			try
			{
				T val;
				Awaiter<T> val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass4_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					val = null;
					if (dropCatchGameplayPanelViewPool.Pool.Count > 0)
					{
						val = dropCatchGameplayPanelViewPool.Pool[dropCatchGameplayPanelViewPool.Pool.Count - 1];
						dropCatchGameplayPanelViewPool.Pool.RemoveAt(dropCatchGameplayPanelViewPool.Pool.Count - 1);
					}
					if (val != null)
					{
						goto IL_0112;
					}
					val2 = dropCatchGameplayPanelViewPool.CreateFn().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<T>, _003CGetAsync_003Ed__4>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val = val2.GetResult();
				_003C_003E8__1.capturedView = val;
				val.OnRecycle = (DropCatchGameplayPoolPanelBase _) =>
				{
					_003C_003E8__1._003C_003E4__this.Recycle(_003C_003E8__1.capturedView);
				};
				goto IL_0112;
				IL_0112:
				dropCatchGameplayPanelViewPool.Active.Add(val);
				result = val;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private readonly List<T> Pool = new List<T>();

	private readonly HashSet<T> Active = new HashSet<T>();

	private Func<UniTask<T>> CreateFn;

	public void Init(Func<UniTask<T>> createFn)
	{
		CreateFn = createFn;
	}

	[AsyncStateMachine(typeof(DropCatchGameplayPanelViewPool<>._003CGetAsync_003Ed__4))]
	public UniTask<T> GetAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Recycle(T view)
	{
		if (Active.Contains(view))
		{
			Active.Remove(view);
			view.Hide();
			Pool.Add(view);
		}
	}

	public void RecycleAll()
	{
		foreach (T item in Active)
		{
			item.Hide();
			Pool.Add(item);
		}
		Active.Clear();
	}

	public void DestroyAll()
	{
		foreach (T item in Active)
		{
			item.Destroy();
		}
		Active.Clear();
		foreach (T item2 in Pool)
		{
			item2.Destroy();
		}
		Pool.Clear();
	}
}
