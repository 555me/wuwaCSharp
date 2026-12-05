using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelSequenceAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelSequenceAction _003C_003E4__this;

		private IEnumerator<VisualNovelAction> _003C_003E7__wrap1;

		private VisualNovelAction _003Caction_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelSequenceAction visualNovelSequenceAction = _003C_003E4__this;
			try
			{
				if ((uint)num > 1u)
				{
					visualNovelSequenceAction.CompleteRequested = false;
					_003C_003E7__wrap1 = visualNovelSequenceAction.Actions.GetEnumerator();
				}
				try
				{
					Awaiter val;
					if (num != 0)
					{
						if (num != 1)
						{
							goto IL_017b;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016d;
					}
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
					IL_016d:
					val.GetResult();
					_003Caction_003E5__3 = null;
					goto IL_017b;
					IL_017b:
					if (_003C_003E7__wrap1.MoveNext())
					{
						_003Caction_003E5__3 = _003C_003E7__wrap1.Current;
						if (!visualNovelSequenceAction.Context.IsStopped)
						{
							UniTask val2 = visualNovelSequenceAction.Context.WaitUntilResumedAsync();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__4>(ref val, ref this);
								return;
							}
							goto IL_00b8;
						}
					}
					goto end_IL_002b;
					IL_00b8:
					val.GetResult();
					if (!visualNovelSequenceAction.Context.IsStopped)
					{
						visualNovelSequenceAction.CurrentAction = _003Caction_003E5__3;
						_003Caction_003E5__3.SetPlaybackRate(visualNovelSequenceAction.PlaybackRate);
						_003Caction_003E5__3.SetPaused(visualNovelSequenceAction.IsPaused);
						UniTask val3 = _003Caction_003E5__3.ExecuteAsync();
						if (visualNovelSequenceAction.CompleteRequested)
						{
							_003Caction_003E5__3.TryComplete();
						}
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_016d;
					}
					end_IL_002b:;
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap1 != null)
					{
						_003C_003E7__wrap1.Dispose();
					}
				}
				_003C_003E7__wrap1 = null;
				visualNovelSequenceAction.CurrentAction = null;
				visualNovelSequenceAction.CompleteRequested = false;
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

	private readonly IReadOnlyList<VisualNovelAction> Actions;

	private VisualNovelAction? CurrentAction;

	private bool CompleteRequested;

	public VisualNovelSequenceAction(VisualNovelContext context, IReadOnlyList<VisualNovelAction> actions)
		: base(context)
	{
		Actions = actions;
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__4))]
	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetPlaybackRate(float playbackRate)
	{
		base.SetPlaybackRate(playbackRate);
		CurrentAction?.SetPlaybackRate(playbackRate);
	}

	public override void SetPaused(bool paused)
	{
		base.SetPaused(paused);
		CurrentAction?.SetPaused(paused);
	}

	public override bool TryComplete()
	{
		if (!IsExecuting || CurrentAction == null)
		{
			return false;
		}
		CompleteRequested = true;
		return CurrentAction.TryComplete();
	}

	internal override void Release()
	{
		CurrentAction?.Release();
		CurrentAction = null;
		CompleteRequested = false;
	}
}
