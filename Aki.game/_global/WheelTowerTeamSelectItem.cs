using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal class WheelTowerTeamSelectItem : GridProxyAbstract<int>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerTeamSelectItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerTeamSelectItem wheelTowerTeamSelectItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					WheelTowerRoleGridItem wheelTowerRoleGridItem = new WheelTowerRoleGridItem();
					WheelTowerRoleGridItem wheelTowerRoleGridItem2 = new WheelTowerRoleGridItem();
					WheelTowerRoleGridItem wheelTowerRoleGridItem3 = new WheelTowerRoleGridItem();
					wheelTowerTeamSelectItem.SlotList.Add(wheelTowerRoleGridItem);
					wheelTowerTeamSelectItem.SlotList.Add(wheelTowerRoleGridItem2);
					wheelTowerTeamSelectItem.SlotList.Add(wheelTowerRoleGridItem3);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						wheelTowerRoleGridItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerTeamSelectItem.GetItem(2)).GetOwner()),
						wheelTowerRoleGridItem2.CreateThenShowByActorAsync(((UActorComponent)wheelTowerTeamSelectItem.GetItem(3)).GetOwner()),
						wheelTowerRoleGridItem3.CreateThenShowByActorAsync(((UActorComponent)wheelTowerTeamSelectItem.GetItem(4)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	public Action<int, int>? OnToggleClickCallback;

	private int TeamId = -1;

	private readonly List<WheelTowerRoleGridItem> SlotList = new List<WheelTowerRoleGridItem>();

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIExtendToggle toggle = GetExtendToggle(0);
		if (toggle != null)
		{
			toggle.CanExecuteChange.Bind((Func<bool>)(() =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Invalid comparison between Unknown and I4
				return (int)toggle.ToggleState == 0;
			}));
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		TeamId = data;
		List<RoleDataWithBranch> list = new List<RoleDataWithBranch>();
		for (int i = 0; i < WheelTowerModel.Instance.GetTeamMaxRoleCount(); i++)
		{
			list.Add(new RoleDataWithBranch(0, 0));
		}
		Dictionary<int, FormationRoleData> dictionary = FormationModel.Instance.GetFormationData(data)?.GetRoleDataMapWithTrial(includeTrial: false);
		if (dictionary != null)
		{
			int num = 0;
			foreach (KeyValuePair<int, FormationRoleData> item in dictionary)
			{
				int configId = item.Value.ConfigId;
				int roleCurrentBranchId = RoleModel.Instance.GetRoleCurrentBranchId(configId);
				list[num] = new RoleDataWithBranch(configId, roleCurrentBranchId);
				num++;
			}
		}
		for (int j = 0; j < list.Count && j < SlotList.Count; j++)
		{
			SlotList[j].Refresh(list[j], isSelected: false, j);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText((data > 9) ? data.ToString() : $"0{data}", true);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleForce(selected: false);
	}

	private void OnToggleClick(EToggleState state)
	{
		OnToggleClickCallback?.Invoke(TeamId, GridIndex);
	}

	public void SetToggleForce(bool selected, bool skipAnim = false)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, skipAnim);
		}
	}
}
