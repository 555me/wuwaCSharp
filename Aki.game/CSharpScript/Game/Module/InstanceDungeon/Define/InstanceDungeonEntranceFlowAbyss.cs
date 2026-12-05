using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowAbyss : InstanceDungeonEntranceFlowBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTryEnterAbyss_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int insId;

		public List<int> roleIds;

		public int entranceId;

		public InstanceDungeonEntranceFlowAbyss _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceFlowAbyss instanceDungeonEntranceFlowAbyss = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = InstanceDungeonController.Instance.PrewarTeamFightRequest(insId, roleIds, entranceId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryEnterAbyss_003Ed__1>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					instanceDungeonEntranceFlowAbyss.RevertStep();
				}
				else
				{
					BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.UiControl, EBattleUiChild.Mission, bVisible: true);
					BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.UiControl, EBattleUiChild.Formation, bVisible: true);
					BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.UiControl, EBattleUiChild.GamepadFormation, bVisible: true);
					DangoAbyssModel.Instance.SaveFormationSelectRole(DangoAbyssModel.Instance.CurrentSelectChallengeId, roleIds);
					BattleTeamModel.Instance.Context.SetInstanceDungeonId(null);
				}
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

	protected override void OnCreate()
	{
		AddStep(() =>
		{
			DangoAbyssModel.Instance.InitCacheDangoOwnerMap();
			DangoAbyssModel.Instance.SetInAbyssFlow(value: true);
			FormationController.Instance.OpenBattleTeamView(InstanceDungeonEntranceModel.Instance.InstanceId);
		});
		AddStep(() =>
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			DangoAbyssModel.Instance.SetInAbyssFlow(value: false);
			List<int> item = BattleTeamModel.Instance.OwnRoleConfigIdList.Item1;
			int value = PlayerInfoModel.Instance.GetId().Value;
			MapField<int, int> val = new MapField<int, int>();
			foreach (int item2 in item)
			{
				val[item2] = DangoAbyssModel.Instance.GetPlayerRoleCfgOwnerData(value, item2)?.DangoId ?? 0;
			}
			AbyssInstCtx val2 = new AbyssInstCtx();
			val2.LittleRoleMap.MergeFrom((IDictionary<int, int>)val);
			DangoAbyssModel.Instance.SaveCacheDangoOwnerMap();
			InstanceDungeonModel.Instance.InstanceEnterContentText.AbyssInstCtx = val2;
			int currentSelectEntranceId = DangoAbyssModel.Instance.CurrentSelectEntranceId;
			int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
			TryEnterAbyss(instanceId, item, currentSelectEntranceId);
		});
	}

	[AsyncStateMachine(typeof(_003CTryEnterAbyss_003Ed__1))]
	private UniTask TryEnterAbyss(int insId, List<int> roleIds, int entranceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CTryEnterAbyss_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.insId = insId;
		obj.roleIds = roleIds;
		obj.entranceId = entranceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryEnterAbyss_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnEditBattleViewCloseCall()
	{
		DangoAbyssModel.Instance.SetInAbyssFlow(value: false);
	}
}
