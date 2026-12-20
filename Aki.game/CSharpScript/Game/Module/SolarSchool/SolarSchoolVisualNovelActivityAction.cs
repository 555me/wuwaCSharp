using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Module.VisualNovel.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelActivityAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelActivityAction _003C_003E4__this;

		private int _003CactionId_003E5__2;

		private bool _003CblockUltraFastForward_003E5__3;

		private CancellationTokenSource _003Ccancellation_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelActivityAction solarSchoolVisualNovelActivityAction = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0112;
				}
				if (solarSchoolVisualNovelActivityAction.Context.PlaybackMode != EVisualNovelPlaybackMode.Skip)
				{
					IVisualNovelActivityActionSolarSchool activityActionConfig = solarSchoolVisualNovelActivityAction.Performance.ActivityActionConfig;
					if (activityActionConfig != null && activityActionConfig.SolarSchoolActionId > 0)
					{
						_003CactionId_003E5__2 = activityActionConfig.SolarSchoolActionId;
						Nullable config = ConfigActivityActionById.GetConfig(_003CactionId_003E5__2, true);
						Nullable val;
						if (config.HasValue)
						{
							ActivityAction value = config.Value;
							val = ConfigActivityActionClientTypeById.GetConfig(value.ActionType, true);
						}
						else
						{
							val = null;
						}
						Nullable val2 = val;
						int num2;
						if (!val2.HasValue)
						{
							num2 = 0;
						}
						else
						{
							ActivityActionClientType valueOrDefault = val2.GetValueOrDefault();
							num2 = (valueOrDefault.StopUltraFastForward ? 1 : 0);
						}
						_003CblockUltraFastForward_003E5__3 = (byte)num2 != 0;
						if (_003CblockUltraFastForward_003E5__3)
						{
							solarSchoolVisualNovelActivityAction.Context.Player.StopUltraFastForward("activityAction");
							solarSchoolVisualNovelActivityAction.Context.Player.UltraFastForwardBlocked = true;
						}
						_003Ccancellation_003E5__4 = new CancellationTokenSource();
						solarSchoolVisualNovelActivityAction.Cancellation = _003Ccancellation_003E5__4;
						goto IL_0112;
					}
					Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "第二索拉视觉小说活动行为配置无效", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_0112:
				try
				{
					Awaiter<bool> val3;
					if (num != 0)
					{
						val3 = SolarSchoolGamePlayModel.Instance.RunActionParallelAsync(_003CactionId_003E5__2, _003Ccancellation_003E5__4.Token).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteCoreAsync_003Ed__3>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					if (!val3.GetResult() && !_003Ccancellation_003E5__4.IsCancellationRequested)
					{
						Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "第二索拉视觉小说活动行为执行失败", new ReadOnlySpan<(string, object)>(("actionId", (object)_003CactionId_003E5__2)));
					}
				}
				finally
				{
					if (num < 0 && _003CblockUltraFastForward_003E5__3)
					{
						solarSchoolVisualNovelActivityAction.Context.Player.UltraFastForwardBlocked = false;
					}
				}
				if (solarSchoolVisualNovelActivityAction.Cancellation == _003Ccancellation_003E5__4)
				{
					solarSchoolVisualNovelActivityAction.Cancellation = null;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccancellation_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccancellation_003E5__4 = null;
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

	private readonly IVisualNovelPerformanceActivityAction Performance;

	private CancellationTokenSource? Cancellation;

	public SolarSchoolVisualNovelActivityAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		Performance = (IVisualNovelPerformanceActivityAction)performance;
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

	public override bool TryComplete()
	{
		if (!IsExecuting || Context.PlaybackMode != EVisualNovelPlaybackMode.Skip)
		{
			return false;
		}
		Cancellation?.Cancel();
		return true;
	}

	internal override void Release()
	{
		if (IsExecuting)
		{
			Cancellation?.Cancel();
		}
	}
}
