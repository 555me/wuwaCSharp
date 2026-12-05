using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRankViewModelV2
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestRankData_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseRankViewModelV2 _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseRankViewModelV2 towerDefenseRankViewModelV = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Nullable towerDefenseInstanceByInstance = InstanceDungeonConfig.Instance.GetTowerDefenseInstanceByInstance(towerDefenseRankViewModelV.InstanceId);
					TowerDefenseController instance = TowerDefenseController.Instance;
					TowerDefenceInstance value = towerDefenseInstanceByInstance.Value;
					UniTask val = instance.RequestRankList(value.Id);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestRankData_003Ed__4>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				TowerDefenseModel.Instance.RankData.RefreshAllPassDataRank(towerDefenseRankViewModelV.InstanceId);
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

	public int InstanceId;

	private TowerDefenseRankViewV2 View;

	private TowerDefenceDefine.ETabType? CurrentType;

	public void RegisterView(TowerDefenseRankViewV2 view)
	{
		View = view;
	}

	[AsyncStateMachine(typeof(_003CRequestRankData_003Ed__4))]
	public UniTask RequestRankData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRankData_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRankData_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ToggleAnonymousClick(EToggleState state)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		bool isOpenAnonymousName = (int)state == 1;
		TowerDefenseController.Instance.RequestRankShowName(!isOpenAnonymousName, () =>
		{
			TowerDefenseModel.Instance.RankData.SetIsOpenAnonymousName(isOpenAnonymousName);
			TowerDefenseModel.Instance.RankData.RefreshSelfRankItemDataName(InstanceId);
			View.RefreshContentShowName();
		});
	}

	public void TabItemToggle(TowerDefenceDefine.ETabType tabType)
	{
		TowerDefenceDefine.ETabType? currentType = CurrentType;
		CurrentType = tabType;
		if (currentType.HasValue)
		{
			View.ResetLastTabItemSelected(currentType.Value);
		}
		View.RefreshContent(CurrentType.Value);
	}

	public bool TabItemCanExecuteChange(TowerDefenceDefine.ETabType tabType)
	{
		if (CurrentType == tabType)
		{
			return false;
		}
		return true;
	}
}
