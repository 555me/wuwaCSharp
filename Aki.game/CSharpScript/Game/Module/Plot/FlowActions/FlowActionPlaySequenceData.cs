using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Module.Teleport;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionPlaySequenceData : FlowActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSkipPromise_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlowActionPlaySequenceData _003C_003E4__this;

		private Transform _003CfinalPos_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlowActionPlaySequenceData flowActionPlaySequenceData = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
				{
					int num2 = SequenceModel.Instance.IsFadeEnd.Count - 1;
					PlotModel.Instance.IsFadeIn = num2 >= 0 && SequenceModel.Instance.IsFadeEnd[num2];
					int num3 = SequenceModel.Instance.CurFinalPos.Count - 1;
					_003CfinalPos_003E5__2 = ((num3 >= 0) ? SequenceModel.Instance.CurFinalPos[num3] : null);
					if (num3 > 0 && _003CfinalPos_003E5__2 == null)
					{
						Log.Instance.Warn((ELogModule)112, (ELogAuthor)27, "SequenceData内缺失FinalPos", default(ReadOnlySpan<(string, object)>));
					}
					SequenceController.Instance.ManualFinish();
					val3 = PlotController.Instance.CheckSwitchSubLevel();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSkipPromise_003Ed__5>(ref val2, ref this);
						return;
					}
					goto IL_0114;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0114;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017a;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_017a:
					val2.GetResult();
					if (_003CfinalPos_003E5__2 != null && !AutoRunModel.Instance.IsInLogicTreeGmMode())
					{
						val = TeleportController.Instance.TeleportToPositionNoLoading(_003CfinalPos_003E5__2.GetLocation().ToUeVector(false), _003CfinalPos_003E5__2.GetRotation().Rotator((Rotator)null).ToUeRotator(), "FlowActionPlaySequenceData.OnInterruptExecute").GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSkipPromise_003Ed__5>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_0114:
					val2.GetResult();
					val3 = PlotController.Instance.CheckFormation();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSkipPromise_003Ed__5>(ref val2, ref this);
						return;
					}
					goto IL_017a;
				}
				val.GetResult();
				FlowNetworks.RequestSeqEndPosition(flowActionPlaySequenceData.Context, (IVector)(object)_003CfinalPos_003E5__2.GetLocation(), (IRotator)(object)_003CfinalPos_003E5__2.GetRotation().Rotator((Rotator)null));
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfinalPos_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfinalPos_003E5__2 = null;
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

	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		PlaySequenceData val2 = (PlaySequenceData)(object)((val is PlaySequenceData) ? val : null);
		if (val2 == null || StringUtils.IsEmpty(val2.Path))
		{
			FlowController.Instance.LogError("SequenceData路径为空", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: true);
			return;
		}
		EPlotLevel? plotLevel = PlotModel.Instance.PlotConfig.PlotLevel;
		if (plotLevel == EPlotLevel.LevelA || plotLevel == EPlotLevel.ControlEntity)
		{
			SequenceModel.Instance.Type = EPlotSequenceType.过场;
		}
		else if (plotLevel == EPlotLevel.LevelB)
		{
			SequenceModel.Instance.Type = EPlotSequenceType.站桩;
		}
		if (!Context.IsBackground)
		{
			EventSystem.Instance.Once<float>(EEventName.PlotSequencePlay, OnSequenceStart);
			SequenceController.Instance.Play(val2, new List<string>(), OnSequenceFinish);
			return;
		}
		SequenceController.Instance.LoadData(val2, () =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(SkipPromise(), (Action)(() =>
			{
				FinishExecute(isSuccess: true);
			})));
		});
	}

	private void OnSequenceStart(float _)
	{
		FlowController.Instance.EnableSkip(enable: true);
	}

	private void OnSequenceFinish(bool state)
	{
		FlowController.Instance.EnableSkip(enable: false);
		if (EventSystem.Instance.Has<float>(EEventName.PlotSequencePlay, OnSequenceStart))
		{
			EventSystem.Instance.Remove<float>(EEventName.PlotSequencePlay, OnSequenceStart);
		}
		FinishExecute(isSuccess: true);
	}

	protected override void OnInterruptExecute()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		FlowController.Instance.EnableSkip(enable: false);
		if (EventSystem.Instance.Has<float>(EEventName.PlotSequencePlay, OnSequenceStart))
		{
			EventSystem.Instance.Remove<float>(EEventName.PlotSequencePlay, OnSequenceStart);
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(SkipPromise(), (Action)(() =>
		{
			FinishExecute(isSuccess: true);
		})));
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}

	[AsyncStateMachine(typeof(_003CSkipPromise_003Ed__5))]
	private UniTask SkipPromise()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSkipPromise_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSkipPromise_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
