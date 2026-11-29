using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public class JobsPlayer
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public JobsPlayer _003C_003E4__this;

		public List<IJob> jobs;

		private int _003Ci_003E5__2;

		private List<UniTask>.Enumerator _003C_003E7__wrap2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			JobsPlayer jobsPlayer = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00ec;
				}
				if (jobsPlayer.Presenter != null && !jobsPlayer.Muted && jobs.Count != 0)
				{
					jobs.Sort(jobsPlayer.OrderComparison);
					_003Ci_003E5__2 = 0;
					goto IL_0189;
				}
				goto end_IL_000e;
				IL_0189:
				if (_003Ci_003E5__2 < jobs.Count)
				{
					int executionOrder = jobs[_003Ci_003E5__2].ExecutionOrder;
					jobsPlayer.Batch.Clear();
					while (_003Ci_003E5__2 < jobs.Count && jobs[_003Ci_003E5__2].ExecutionOrder == executionOrder)
					{
						jobsPlayer.Batch.Add(jobs[_003Ci_003E5__2].ExecuteAsync(jobsPlayer.Presenter));
						_003Ci_003E5__2++;
					}
					_003C_003E7__wrap2 = jobsPlayer.Batch.GetEnumerator();
					goto IL_00ec;
				}
				goto end_IL_000e;
				IL_00ec:
				try
				{
					if (num != 0)
					{
						goto IL_0158;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0151;
					IL_0151:
					val.GetResult();
					goto IL_0158;
					IL_0158:
					if (_003C_003E7__wrap2.MoveNext())
					{
						UniTask current = _003C_003E7__wrap2.Current;
						val = current.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunAsync_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_0151;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap2 = default;
				goto IL_0189;
				end_IL_000e:;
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

	private readonly Comparison<IJob> OrderComparison = (IJob a, IJob b) => a.ExecutionOrder.CompareTo(b.ExecutionOrder);

	private readonly List<UniTask> Batch = new List<UniTask>();

	private IMatchThreePresentation? Presenter;

	public bool Muted;

	public void BindPresenter(IMatchThreePresentation presenter)
	{
		Presenter = presenter;
	}

	[AsyncStateMachine(typeof(_003CRunAsync_003Ed__5))]
	public UniTask RunAsync(List<IJob> jobs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRunAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.jobs = jobs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
