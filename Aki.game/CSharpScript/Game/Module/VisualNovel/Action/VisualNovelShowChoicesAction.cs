using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelShowChoicesAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelShowChoicesAction _003C_003E4__this;

		private Awaiter<int> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelShowChoicesAction visualNovelShowChoicesAction = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<int> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_015f;
					}
					val2 = visualNovelShowChoicesAction.Context.Player.ShowChoicesAsync(visualNovelShowChoicesAction.Item).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CExecuteCoreAsync_003Ed__3>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				int result = val2.GetResult();
				VisualNovelOption option = visualNovelShowChoicesAction.Item.GetOption(result);
				if (option != null)
				{
					IReadOnlyList<IVisualNovelPerformanceBase> performances = option.Performances;
					visualNovelShowChoicesAction.OptionPerformances = visualNovelShowChoicesAction.Context.ActionCenter.Create(visualNovelShowChoicesAction.Context, performances);
					visualNovelShowChoicesAction.OptionPerformances.SetPlaybackRate(visualNovelShowChoicesAction.PlaybackRate);
					visualNovelShowChoicesAction.OptionPerformances.SetPaused(visualNovelShowChoicesAction.IsPaused);
					UniTask val3 = visualNovelShowChoicesAction.OptionPerformances.ExecuteAsync();
					if (visualNovelShowChoicesAction.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
					{
						visualNovelShowChoicesAction.OptionPerformances.TryComplete();
					}
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_015f;
				}
				goto end_IL_000e;
				IL_015f:
				val.GetResult();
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

	private readonly VisualNovelItem Item;

	private VisualNovelAction? OptionPerformances;

	public VisualNovelShowChoicesAction(VisualNovelContext context, VisualNovelItem item)
		: base(context)
	{
		Item = item;
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__3))]
	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetPlaybackRate(float playbackRate)
	{
		base.SetPlaybackRate(playbackRate);
		OptionPerformances?.SetPlaybackRate(PlaybackRate);
	}

	public override void SetPaused(bool paused)
	{
		base.SetPaused(paused);
		OptionPerformances?.SetPaused(paused);
	}

	public override bool TryComplete()
	{
		return OptionPerformances?.TryComplete() ?? false;
	}

	internal override void Release()
	{
		OptionPerformances?.Release();
		OptionPerformances = null;
	}
}
