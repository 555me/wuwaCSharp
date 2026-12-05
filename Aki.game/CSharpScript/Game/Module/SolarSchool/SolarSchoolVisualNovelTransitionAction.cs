using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Module.VisualNovel.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelTransitionAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelTransitionAction _003C_003E4__this;

		private SolarSchoolVisualNovelTransition _003Ctransition_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelTransitionAction solarSchoolVisualNovelTransitionAction = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0097;
				}
				if (solarSchoolVisualNovelTransitionAction.RootView != null)
				{
					_003Ctransition_003E5__2 = new SolarSchoolVisualNovelTransition(solarSchoolVisualNovelTransitionAction.RootView.SetVisualNovelTime, solarSchoolVisualNovelTransitionAction.Context, solarSchoolVisualNovelTransitionAction.RootView);
					solarSchoolVisualNovelTransitionAction.Transition = _003Ctransition_003E5__2;
					_003Ctransition_003E5__2.SetPlaybackRate(solarSchoolVisualNovelTransitionAction.PlaybackRate);
					_003Ctransition_003E5__2.SetPaused(solarSchoolVisualNovelTransitionAction.IsPaused);
					goto IL_0097;
				}
				Log.Instance.Error((ELogModule)353, (ELogAuthor)44, "第二索拉学院视觉小说转场缺少 RootView", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0097:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003Ctransition_003E5__2.PlayAsync(solarSchoolVisualNovelTransitionAction.Performance, solarSchoolVisualNovelTransitionAction.Context.PlaybackMode);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__4>(ref val2, ref this);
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
				finally
				{
					if (num < 0 && solarSchoolVisualNovelTransitionAction.Transition == _003Ctransition_003E5__2)
					{
						solarSchoolVisualNovelTransitionAction.Transition = null;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctransition_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctransition_003E5__2 = null;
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

	private readonly IVisualNovelPerformanceTransition Performance;

	private readonly SolarSchoolRootView? RootView;

	private SolarSchoolVisualNovelTransition? Transition;

	public SolarSchoolVisualNovelTransitionAction(VisualNovelContext context, IVisualNovelPerformanceBase performance, SolarSchoolRootView? rootView)
		: base(context)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		Performance = (IVisualNovelPerformanceTransition)performance;
		RootView = rootView;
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
		Transition?.SetPlaybackRate(playbackRate);
	}

	public override void SetPaused(bool paused)
	{
		base.SetPaused(paused);
		Transition?.SetPaused(paused);
	}

	public override bool TryComplete()
	{
		if (!IsExecuting)
		{
			return false;
		}
		Transition?.Finish();
		return true;
	}

	internal override void Release()
	{
		if (IsExecuting)
		{
			Transition?.Finish();
		}
	}
}
