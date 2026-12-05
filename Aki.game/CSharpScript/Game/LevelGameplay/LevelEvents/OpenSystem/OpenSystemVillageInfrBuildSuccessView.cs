using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.VillageInfr;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;

public class OpenSystemVillageInfrBuildSuccessView : OpenSystemBase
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
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				int? num2;
				Awaiter<int?> val3;
				if (num != 0)
				{
					IVillageInfrBuildOption villageInfrBuildStage = inParams.VillageInfrBuildStage;
					num2 = null;
					IVillageInfrTreeProcess val = (IVillageInfrTreeProcess)(object)((villageInfrBuildStage is IVillageInfrTreeProcess) ? villageInfrBuildStage : null);
					if (val == null)
					{
						IVillageInfrVillageLevel val2 = (IVillageInfrVillageLevel)(object)((villageInfrBuildStage is IVillageInfrVillageLevel) ? villageInfrBuildStage : null);
						if (val2 != null)
						{
							UiManager.Instance.OpenView(EUiViewName.VillageInfrBuildFinishTipView, new VillageInfrBuildFinishTipParam
							{
								SelectType = EVillageInfrSelectType.Village,
								SelectId = val2.Level
							});
						}
						goto IL_00f2;
					}
					val3 = VillageInfrController.Instance.OpenVillageInfrMainView(new VillageInfrMainParam
					{
						BuildFinishParam = new VillageInfrBuildFinishTipParam
						{
							SelectType = EVillageInfrSelectType.Tree,
							SelectId = val.Id
						}
					}).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CExecuteOpenView_003Ed__1>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				num2 = val3.GetResult();
				goto IL_00f2;
				IL_00f2:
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

	public OpenSystemVillageInfrBuildSuccessView(LevelEventOpenSystem eventBase)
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
		//IL_001a: Invalid comparison between Unknown and I4
		if (inParams == null)
		{
			return EUiViewName.VillageInfrMainView;
		}
		return ((int)inParams.VillageInfrBuildStage.Type == 1) ? EUiViewName.VillageInfrMainView : EUiViewName.VillageInfrBuildFinishTipView;
	}
}
