using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Module.MovieMode;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventExitMovieMode : LevelEventBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteExitMovieMode_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExitMovieModeParams @params;

		public IEnterMovieModeDurationType durationType;

		public LevelEventExitMovieMode _003C_003E4__this;

		private Awaiter<object?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Invalid comparison between Unknown and I4
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelEventExitMovieMode levelEventExitMovieMode = _003C_003E4__this;
			try
			{
				Awaiter<object> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0185;
				}
				CustomPromise<object?> borderAnimPromise = new CustomPromise<object>();
				MovieModeController.Instance.ExitMovieMode(@params, (bool success) =>
				{
					borderAnimPromise.SetResult((object)null);
				});
				if (durationType != null)
				{
					if ((int)durationType.Type == 0)
					{
						val = borderAnimPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CExecuteExitMovieMode_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_00c9;
					}
					if ((int)durationType.Type == 1)
					{
						IEnterMovieModeDurationType val3 = durationType;
						IWaitMovieModeFixedTime val4 = (IWaitMovieModeFixedTime)(object)((val3 is IWaitMovieModeFixedTime) ? val3 : null);
						if (val4 != null && val4.Duration * (float)TimeUtil.Instance.InverseMillisecond >= 20f)
						{
							UniTask val5 = TimerSystem.Instance.Wait(val4.Duration * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null);
							val2 = val5.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteExitMovieMode_003Ed__2>(ref val2, ref this);
								return;
							}
							goto IL_0185;
						}
					}
					goto IL_018c;
				}
				levelEventExitMovieMode.FinishExecute(value: true);
				goto end_IL_000e;
				IL_0185:
				val2.GetResult();
				goto IL_018c;
				IL_018c:
				levelEventExitMovieMode.FinishExecute(value: true);
				goto end_IL_000e;
				IL_00c9:
				val.GetResult();
				goto IL_018c;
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

	public LevelEventExitMovieMode(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		ExitMovieMode val = (ExitMovieMode)(object)((inParams is ExitMovieMode) ? inParams : null);
		ExitMovieModeParams exitMovieModeParams = new ExitMovieModeParams
		{
			BlendTime = (val.BorderAnimDuration ?? ((float)(ConfigCommonParamById.GetIntConfig("ExitMovieModeTimeThreshold") ?? 1)))
		};
		IMovieModeFadeOutMaskConfig fadeOutMaskConfig = val.FadeOutMaskConfig;
		exitMovieModeParams.BlackFadeInTime = ((fadeOutMaskConfig != null) ? fadeOutMaskConfig.TransitionTime : ((float?)null));
		ExitMovieModeParams exitMovieModeParams2 = exitMovieModeParams;
		ExecuteExitMovieMode(exitMovieModeParams2, val.DurationType);
	}

	[AsyncStateMachine(typeof(_003CExecuteExitMovieMode_003Ed__2))]
	private UniTask ExecuteExitMovieMode(ExitMovieModeParams @params, IEnterMovieModeDurationType? durationType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteExitMovieMode_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.@params = @params;
		obj.durationType = durationType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteExitMovieMode_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	protected override void OnUpdateGuarantee()
	{
		GuaranteeActionInfo p = new GuaranteeActionInfo
		{
			Name = EGuaranteeAction.ActionExitMovieMode
		};
		EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.RemGuaranteeAction, Type, BaseContext, p, null);
	}
}
