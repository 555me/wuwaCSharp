using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;

public class OpenSystemInstanceEntrance : OpenSystemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteOpenView_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public OpenSystemBoard inParams;

		public GeneralContext context;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ef;
				}
				_ = inParams.BoardId;
				if (GameModeModel.Instance.WorldDoneAndLoadingClosed)
				{
					int? num2 = null;
					switch (context.Type)
					{
					case EGeneralContextType.Trigger:
						num2 = (context as TriggerContext).TriggerEntityId;
						break;
					case EGeneralContextType.Entity:
						num2 = (context as EntityContext).EntityId;
						break;
					}
					val = InstanceDungeonEntranceController.Instance.EnterEntrance(inParams.BoardId, num2.GetValueOrDefault()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteOpenView_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_00ef;
				}
				result = false;
				goto end_IL_0007;
				IL_00ef:
				result = val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	public OpenSystemInstanceEntrance(LevelEventOpenSystem eventBase)
		: base(eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteOpenView_003Ed__1))]
	public override UniTask<bool> ExecuteOpenView(OpenSystemBoard inParams, GeneralContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteOpenView_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.inParams = inParams;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteOpenView_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override EUiViewName? GetViewName(OpenSystemBoard? inParams = null, GeneralContext? context = null)
	{
		if (inParams == null)
		{
			return EUiViewName.InstanceDungeonEntranceView;
		}
		return (EInstanceEntranceFlowType)InstanceDungeonEntranceConfig.Instance.GetInstanceDungeonEntranceFlowId(inParams.BoardId) switch
		{
			EInstanceEntranceFlowType.SingleTimeTower => (EUiViewName?)EUiViewName.SingleTimeTowerView, 
			EInstanceEntranceFlowType.CycleTower => EUiViewName.CycleTowerView, 
			EInstanceEntranceFlowType.BossRush => EUiViewName.BossRushMainView, 
			EInstanceEntranceFlowType.NewTower => (TowerModel.Instance.GetMaxDifficulty() != 3) ? EUiViewName.TowerNormalView : EUiViewName.TowerVariationView, 
			EInstanceEntranceFlowType.Attached => EUiViewName.InstanceDungeonEntranceView, 
			EInstanceEntranceFlowType.FarmGold => EUiViewName.FarmGoldInstanceEntranceView, 
			EInstanceEntranceFlowType.LordGym => EUiViewName.LordGymThirdBossSelectView, 
			_ => EUiViewName.InstanceDungeonEntranceView, 
		};
	}
}
