using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopDetailItem : UiPanelBase
{
	private class EDefine
	{
		public const int BuildingItemInfo = 0;

		public const int PanelSelectLayout = 1;

		public const int BtnBranchSelect = 2;

		public const int PanelBtnLayout = 3;

		public const int BtnFuncA1 = 4;

		public const int BtnUpgrade = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBuildingDevelopDetailItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBuildingDevelopDetailItem trapDefenseBuildingDevelopDetailItem = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					trapDefenseBuildingDevelopDetailItem.InfoItem = new TrapDefenseBuildingDevelopDetailInfoItem(!trapDefenseBuildingDevelopDetailItem.IsInDungeon);
					val2 = trapDefenseBuildingDevelopDetailItem.InfoItem.CreateThenShowByActorAsync(((UActorComponent)trapDefenseBuildingDevelopDetailItem.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_009e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009e;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011a;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_011a:
					val.GetResult();
					trapDefenseBuildingDevelopDetailItem.BtnUpgrade.OnClickCb = trapDefenseBuildingDevelopDetailItem.OnClickedUpgrade;
					trapDefenseBuildingDevelopDetailItem.BtnSelect = new TrapDefenseBuildingBranchSelectBtnItem();
					trapDefenseBuildingDevelopDetailItem.BtnSelect.OnClickCb = trapDefenseBuildingDevelopDetailItem.OnClickedBranchSelect;
					val2 = trapDefenseBuildingDevelopDetailItem.BtnSelect.CreateThenShowByActorAsync(((UActorComponent)trapDefenseBuildingDevelopDetailItem.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_009e:
					val.GetResult();
					trapDefenseBuildingDevelopDetailItem.BtnUpgrade = new TrapDefenseBuildingUpgradeItem();
					val2 = trapDefenseBuildingDevelopDetailItem.BtnUpgrade.CreateThenShowByActorAsync(((UActorComponent)trapDefenseBuildingDevelopDetailItem.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_011a;
				}
				val.GetResult();
				trapDefenseBuildingDevelopDetailItem.BtnSelect.SetUiActive(visibility: true);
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

	protected TrapDefenseBuildingDevelopDetailInfoItem InfoItem;

	protected TrapDefenseBuildingUpgradeItem BtnUpgrade;

	protected TrapDefenseBuildingBranchSelectBtnItem BtnSelect;

	protected TrapDefenseBuildingDevelopItemData CurData;

	protected bool CanLevelUp = true;

	protected bool IsInDungeon;

	protected UiViewBase ParentView;

	public TrapDefenseBuildingDevelopDetailItem(bool IsInDungeon, UiViewBase ParentView)
	{
		this.IsInDungeon = IsInDungeon;
		this.ParentView = ParentView;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickedCheckBranch));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!IsInDungeon);
		}
	}

	protected override void OnBeforeDestroy()
	{
		InfoItem = null;
		BtnUpgrade = null;
		BtnSelect = null;
	}

	public void UpdateDetail(TrapDefenseBuildingDevelopItemData data)
	{
		CurData = data;
		InfoItem.UpdateDetail(data);
		bool flag = data.GetHasBranch() && data.GetIsUnlock();
		if (!IsInDungeon)
		{
			CanLevelUp = BtnUpgrade.RefreshButton(data);
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			if (flag)
			{
				BtnSelect?.RefreshButton(data);
			}
		}
		else
		{
			CanLevelUp = false;
			ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(data.Id);
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(flag && trapDefenseMachineIdInfo.Branch > 0);
			}
			if (flag && trapDefenseMachineIdInfo.Branch > 0)
			{
				BtnSelect?.RefreshButton(data);
			}
		}
		EventSystem.Instance.Emit(EEventName.TrapDefenseBuildingDevelopDetailUpdate, data);
	}

	private void OnClickedBranchSelect()
	{
		ITrapDefenseSelectBranchData param = new TrapDefenseSelectBranchData
		{
			IsInDungeon = IsInDungeon,
			Data = CurData
		};
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseBuildingDevelopBranchSelectView, param);
	}

	private void OnClickedCheckBranch()
	{
		ITrapDefenseSelectBranchData param = new TrapDefenseSelectBranchData
		{
			IsInDungeon = IsInDungeon,
			Data = CurData
		};
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseBuildingDevelopPreviewView, param, (bool success, int viewId) =>
		{
			ParentView.AddChildViewById(viewId);
		});
	}

	private void OnClickedUpgrade()
	{
		if (CurData != null)
		{
			if (!CanLevelUp)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("TrapDefense_Develop_NoEnoughGold");
			}
			else
			{
				TrapDefenseController.Instance.RequestTrapDefenseDevelopLevelUp(CurData.Id);
			}
		}
	}
}
