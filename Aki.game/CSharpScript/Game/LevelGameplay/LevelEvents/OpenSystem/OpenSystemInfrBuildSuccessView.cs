using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;

public class OpenSystemInfrBuildSuccessView : OpenSystemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteOpenView_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public OpenSystemBoard inParams;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				int? num2;
				if (num != 0)
				{
					if (num != 1)
					{
						IInfrActivityBuildStageOption infrActivityBuildStage = inParams.InfrActivityBuildStage;
						num2 = null;
						if ((int)infrActivityBuildStage.Type == 0)
						{
							InfrastructureDefine.InfrMainViewOpenParam param = new InfrastructureDefine.InfrMainViewOpenParam
							{
								NeedFocusBuildQuest = false,
								NeedPlayBuildSuccessSeq = true,
								SettleInfo = new InfrastructureDefine.InfrSettleViewOpenParam
								{
									DeliveryType = (ActionInfrastructureItemDeliveryType)0,
									RoadId = ((IInfrActivityInfrastructureStage)((infrActivityBuildStage is IInfrActivityInfrastructureStage) ? infrActivityBuildStage : null)).Stage
								}
							};
							val = InfrastructureController.Instance.OpenInfrastructureMainView(param).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CExecuteOpenView_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_00d1;
						}
						InfrastructureDefine.InfrRoadNetworkOpenParam param2 = new InfrastructureDefine.InfrRoadNetworkOpenParam
						{
							DeliveryType = (ActionInfrastructureItemDeliveryType)1,
							RoadId = ((IInfrActivityRoadProcess)((infrActivityBuildStage is IInfrActivityRoadProcess) ? infrActivityBuildStage : null)).Id,
							NeedPlayFinishSeq = true
						};
						val = UiManager.Instance.OpenViewAsync(EUiViewName.InfrRoadNetworkMainView, param2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CExecuteOpenView_003Ed__1>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					num2 = val.GetResult();
					goto IL_017e;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00d1;
				IL_00d1:
				num2 = val.GetResult();
				goto IL_017e;
				IL_017e:
				hasValue = num2.HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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

	public OpenSystemInfrBuildSuccessView(LevelEventOpenSystem eventBase)
		: base(eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteOpenView_003Ed__1))]
	public override UniTask<bool> ExecuteOpenView(OpenSystemBoard inParams, GeneralContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteOpenView_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.inParams = inParams;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteOpenView_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override EUiViewName? GetViewName(OpenSystemBoard? inParams = null, GeneralContext? context = null)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (inParams == null)
		{
			return EUiViewName.InfrastructureMainView;
		}
		return ((int)inParams.InfrActivityBuildStage.Type == 0) ? EUiViewName.InfrastructureMainView : EUiViewName.InfrRoadNetworkMainView;
	}
}
