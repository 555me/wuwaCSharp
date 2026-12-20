using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot.Flow;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Plot;

public class PlotFormation
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckFormationPromise_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ba;
				}
				if (!AutoRunModel.Instance.IsInLogicTreeGmMode())
				{
					if (SceneTeamModel.Instance.LoadTeamPromise != null)
					{
						LevelLoadingController.Instance.OpenLoading(ELoadingReason.WaitFormation, ELoadingPerform.CameraFade, "Plot_CheckFormation", null, 0);
						val = SceneTeamModel.Instance.LoadTeamPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckFormationPromise_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_00ba;
					}
					goto IL_00c2;
				}
				PlotModel.Instance.InSeamlessFormation = false;
				goto end_IL_0007;
				IL_00ba:
				val.GetResult();
				goto IL_00c2;
				IL_0129:
				PlotModel.Instance.InSeamlessFormation = false;
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.WaitFormation, "Plot_CheckFormation");
				goto end_IL_0007;
				IL_00c2:
				EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
				if (getCurrentEntity != null)
				{
					WorldEntity? entity = getCurrentEntity.Entity;
					if (((entity != null) ? new bool?(((Entity)entity).IsInit) : ((bool?)null)) == true)
					{
						((Entity)getCurrentEntity.Entity).EnableByKey((EEntityDisableKey)1, true);
						goto IL_0129;
					}
				}
				FlowController.Instance.LogError("编队准备好了，但当前出战角色却没了", default(ReadOnlySpan<(string, object)>));
				goto IL_0129;
				end_IL_0007:;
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

	public void ChangeFormation()
	{
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[剧情加载等待] 剧情切编队-开始", default(ReadOnlySpan<(string, object)>));
		PlotModel.Instance.InSeamlessFormation = true;
	}

	[AsyncStateMachine(typeof(_003CCheckFormationPromise_003Ed__1))]
	public UniTask CheckFormationPromise()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckFormationPromise_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckFormationPromise_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
