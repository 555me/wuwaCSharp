using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelOptionAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelOptionAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelOptionAction visualNovelOptionAction = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					visualNovelOptionAction.Context.Player.SetDialogueVisible(visible: false);
					val2 = visualNovelOptionAction.ExecutePerformancesAsync(isStart: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0089;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0125;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0125:
					val.GetResult();
					visualNovelOptionAction.ShowChoices.Release();
					visualNovelOptionAction.ShowChoices = null;
					val2 = visualNovelOptionAction.ExecutePerformancesAsync(isStart: false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__4>(ref val, ref this);
						return;
					}
					break;
					IL_0089:
					val.GetResult();
					visualNovelOptionAction.ShowChoices = new VisualNovelShowChoicesAction(visualNovelOptionAction.Context, visualNovelOptionAction.Item);
					visualNovelOptionAction.ShowChoices.SetPlaybackRate(visualNovelOptionAction.PlaybackRate);
					visualNovelOptionAction.ShowChoices.SetPaused(visualNovelOptionAction.IsPaused);
					val2 = visualNovelOptionAction.ShowChoices.ExecuteAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0125;
				}
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecutePerformancesAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelOptionAction _003C_003E4__this;

		public bool isStart;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelOptionAction visualNovelOptionAction = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visualNovelOptionAction.CurrentPerformanceAction = visualNovelOptionAction.Context.ActionCenter.Create(visualNovelOptionAction.Context, visualNovelOptionAction.Item, isStart);
					UniTask val = visualNovelOptionAction.CurrentPerformanceAction.ExecuteAsync();
					if (visualNovelOptionAction.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
					{
						visualNovelOptionAction.CurrentPerformanceAction.TryComplete();
					}
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecutePerformancesAsync_003Ed__9>(ref val2, ref this);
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
				visualNovelOptionAction.ReleaseCurrentPerformanceAction();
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

	private readonly VisualNovelItem Item;

	private VisualNovelAction? CurrentPerformanceAction;

	private VisualNovelShowChoicesAction? ShowChoices;

	public VisualNovelOptionAction(VisualNovelContext context, VisualNovelItem item)
		: base(context)
	{
		Item = item;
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
		CurrentPerformanceAction?.SetPlaybackRate(PlaybackRate);
		ShowChoices?.SetPlaybackRate(PlaybackRate);
	}

	public override void SetPaused(bool paused)
	{
		base.SetPaused(paused);
		CurrentPerformanceAction?.SetPaused(paused);
		ShowChoices?.SetPaused(paused);
	}

	public override bool TryComplete()
	{
		VisualNovelShowChoicesAction? showChoices = ShowChoices;
		if (showChoices == null || !showChoices.TryComplete())
		{
			return CurrentPerformanceAction?.TryComplete() ?? false;
		}
		return true;
	}

	internal override void Release()
	{
		ShowChoices?.Release();
		ShowChoices = null;
		ReleaseCurrentPerformanceAction();
	}

	[AsyncStateMachine(typeof(_003CExecutePerformancesAsync_003Ed__9))]
	private UniTask ExecutePerformancesAsync(bool isStart)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecutePerformancesAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isStart = isStart;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecutePerformancesAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ReleaseCurrentPerformanceAction()
	{
		if (CurrentPerformanceAction != null)
		{
			CurrentPerformanceAction.Release();
			CurrentPerformanceAction = null;
		}
	}
}
