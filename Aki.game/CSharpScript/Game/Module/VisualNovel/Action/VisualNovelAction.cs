using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public abstract class VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelAction visualNovelAction = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					visualNovelAction.IsExecutingValue = true;
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = UniTaskExtensions.AttachExternalCancellation(visualNovelAction.ExecuteCoreAsync(), visualNovelAction.Context.StopToken);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAsync_003Ed__13>(ref val2, ref this);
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
					if (visualNovelAction.Context.IsStopped)
					{
						throw new OperationCanceledException();
					}
				}
				finally
				{
					if (num < 0)
					{
						visualNovelAction.IsExecutingValue = false;
					}
				}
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

	private float PlaybackRateValue;

	private bool IsPausedValue;

	private bool IsExecutingValue;

	protected VisualNovelContext Context { get; }

	protected float PlaybackRate => PlaybackRateValue;

	protected bool IsPaused => IsPausedValue;

	protected bool IsExecuting => IsExecutingValue;

	protected VisualNovelAction(VisualNovelContext context)
	{
		Context = context;
		PlaybackRateValue = context.PlaybackRate;
		IsPausedValue = context.IsPaused;
	}

	[AsyncStateMachine(typeof(_003CExecuteAsync_003Ed__13))]
	public UniTask ExecuteAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void SetPlaybackRate(float playbackRate)
	{
		PlaybackRateValue = playbackRate;
	}

	public virtual void SetPaused(bool paused)
	{
		IsPausedValue = paused;
	}

	public virtual bool TryComplete()
	{
		return false;
	}

	internal virtual void Release()
	{
	}

	protected abstract UniTask ExecuteCoreAsync();
}
