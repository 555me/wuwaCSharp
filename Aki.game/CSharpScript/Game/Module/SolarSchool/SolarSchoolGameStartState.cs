using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.ActivityGamePlay.CommonFSMManager;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolGameStartState : ActivityGameplayTurnStateBase<ESolarSchoolStageStateType>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenRootViewThenStartDay_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolGameStartState _003C_003E4__this;

		private SolarSchoolGamePlayModel _003Cmodel_003E5__2;

		private Awaiter<SolarSchoolRootView?> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGameStartState solarSchoolGameStartState = _003C_003E4__this;
			try
			{
				Awaiter<SolarSchoolRootView> val3;
				Awaiter val2;
				Awaiter<bool> val;
				SolarSchoolRootView result;
				UniTask val4;
				switch (num)
				{
				default:
					_003Cmodel_003E5__2 = SolarSchoolGamePlayModel.Instance;
					val3 = _003Cmodel_003E5__2.EnsureRootViewAsync().GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SolarSchoolRootView>, _003COpenRootViewThenStartDay_003Ed__1>(ref val3, ref this);
						return;
					}
					goto IL_008f;
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012b;
				case 2:
					val2 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01aa;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0231;
					}
					IL_0231:
					val.GetResult();
					break;
					IL_008f:
					result = val3.GetResult();
					if (!_003Cmodel_003E5__2.IsCurrentStageState(solarSchoolGameStartState))
					{
						if (result != null && solarSchoolGameStartState.IsExitedWithoutNewGame(_003Cmodel_003E5__2))
						{
							_003Cmodel_003E5__2.ClearRootViewId();
							val = UiManager.Instance.CloseViewAsync(EUiViewName.SolarSchoolRootView).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenRootViewThenStartDay_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_012b;
						}
						break;
					}
					if (result == null)
					{
						SolarSchoolModel.Instance.CloseLoadingView();
						break;
					}
					val4 = _003Cmodel_003E5__2.OpenRewardTipViewAsync();
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenRootViewThenStartDay_003Ed__1>(ref val2, ref this);
						return;
					}
					goto IL_01aa;
					IL_01aa:
					val2.GetResult();
					if (!_003Cmodel_003E5__2.IsCurrentStageState(solarSchoolGameStartState))
					{
						if (solarSchoolGameStartState.IsExitedWithoutNewGame(_003Cmodel_003E5__2))
						{
							val = UiManager.Instance.CloseViewAsync(EUiViewName.SolarSchoolRewardTipView).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenRootViewThenStartDay_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_0231;
						}
						break;
					}
					SolarSchoolModel.Instance.SetLoadingPhaseFinish(ESolarSchoolLoadingPhase.RootViewReady);
					if (_003Cmodel_003E5__2.IsAfterLastDay)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("dayIndex", _003Cmodel_003E5__2.TimeData.DayIndex);
						buffer[1] = ("totalDay", _003Cmodel_003E5__2.TotalDay);
						instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 读到结局档，直接进入结局流程", (ReadOnlySpan<(string, object)>)buffer);
						_003Cmodel_003E5__2.ChangeState(ESolarSchoolStageStateType.Ending);
					}
					else
					{
						_003Cmodel_003E5__2.ChangeState(ESolarSchoolStageStateType.DayStart);
					}
					break;
					IL_012b:
					val.GetResult();
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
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

	public override void Enter(ESolarSchoolStageStateType? prev)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] GameStart 进入，开始第一天", default(ReadOnlySpan<(string, object)>));
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		instance.InitGameplayAudioState();
		instance.AddGameplayAudioEvents();
		instance.PushGameplayAudioFilter();
		instance.PlayGameplayBgm();
		UniTaskExtensions.Forget(OpenRootViewThenStartDay());
	}

	[AsyncStateMachine(typeof(_003COpenRootViewThenStartDay_003Ed__1))]
	private UniTask OpenRootViewThenStartDay()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenRootViewThenStartDay_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenRootViewThenStartDay_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool IsExitedWithoutNewGame(SolarSchoolGamePlayModel model)
	{
		ESolarSchoolStageStateType currentStateType = model.GetCurrentStateType();
		if (currentStateType == ESolarSchoolStageStateType.None || currentStateType == ESolarSchoolStageStateType.GameExit)
		{
			return true;
		}
		return false;
	}
}
