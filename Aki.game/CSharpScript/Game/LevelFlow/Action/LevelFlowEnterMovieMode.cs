using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.MovieMode;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowEnterMovieMode : LevelFlowActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteEnterMovieMode_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IEnterMovieModeParams params_;

		public IEnterMovieModeDurationType durationType;

		public LevelFlowEnterMovieMode _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected Obj, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Invalid comparison between Unknown and I4
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelFlowEnterMovieMode levelFlowEnterMovieMode = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c7;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017f;
				}
				CustomPromise borderAnimPromise = new CustomPromise();
				MovieModeController.Instance.EnterMovieMode(params_, (bool success) =>
				{
					borderAnimPromise.SetResult();
				});
				if (durationType != null)
				{
					UniTask val2;
					if ((int)durationType.Type == 0)
					{
						val2 = borderAnimPromise.Promise;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteEnterMovieMode_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_00c7;
					}
					if ((int)durationType.Type == 1)
					{
						IEnterMovieModeDurationType val3 = durationType;
						IWaitMovieModeFixedTime val4 = (IWaitMovieModeFixedTime)(object)((val3 is IWaitMovieModeFixedTime) ? val3 : null);
						if (val4 != null && val4.Duration * (float)TimeUtil.Instance.InverseMillisecond >= 20f)
						{
							val2 = TimerSystem.GameplayTimeInstance.Wait(val4.Duration * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteEnterMovieMode_003Ed__3>(ref val, ref this);
								return;
							}
							goto IL_017f;
						}
					}
					goto IL_0186;
				}
				levelFlowEnterMovieMode.FinishExecute(isSuccess: true);
				goto end_IL_000e;
				IL_017f:
				val.GetResult();
				goto IL_0186;
				IL_0186:
				levelFlowEnterMovieMode.FinishExecute(isSuccess: true);
				goto end_IL_000e;
				IL_00c7:
				val.GetResult();
				goto IL_0186;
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

	private EnterMovieMode? Params;

	public LevelFlowEnterMovieMode Init(EnterMovieMode params_)
	{
		Params = params_;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		if (Params == null)
		{
			FinishExecute(isSuccess: false);
			return;
		}
		float blendTime = Params.BorderAnimDuration ?? ((float)(ConfigCommonParamById.GetIntConfig("EnterMovieModeTimeThreshold") ?? 1));
		EnterMovieModeParams enterMovieModeParams = new EnterMovieModeParams
		{
			BlendTime = blendTime,
			MovieCameraConfig = Params.MovieCameraConfig
		};
		IEnableFuncConfig enableFuncConfig = Params.EnableFuncConfig;
		enterMovieModeParams.DelayDuration = ((enableFuncConfig != null) ? enableFuncConfig.DelayDuration : ((float?)null));
		IEnableFuncConfig enableFuncConfig2 = Params.EnableFuncConfig;
		enterMovieModeParams.IsEnableEsc = ((enableFuncConfig2 != null) ? enableFuncConfig2.IsEnableEsc : ((bool?)null));
		IEnableFuncConfig enableFuncConfig3 = Params.EnableFuncConfig;
		enterMovieModeParams.IsEnablePhoto = ((enableFuncConfig3 != null) ? enableFuncConfig3.IsEnablePhoto : ((bool?)null));
		enterMovieModeParams.IsAutoExitInFlowSequence = Params.AutoExitInFlow;
		EnterMovieModeParams params_ = enterMovieModeParams;
		ExecuteEnterMovieMode(params_, Params.DurationType);
	}

	[AsyncStateMachine(typeof(_003CExecuteEnterMovieMode_003Ed__3))]
	private UniTask ExecuteEnterMovieMode(IEnterMovieModeParams params_, IEnterMovieModeDurationType? durationType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteEnterMovieMode_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.params_ = params_;
		obj.durationType = durationType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteEnterMovieMode_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
