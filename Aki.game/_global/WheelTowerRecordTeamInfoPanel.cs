using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerRecordTeamInfoPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerRecordTeamInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerRecordTeamInfoPanel wheelTowerRecordTeamInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e6;
					}
					val2 = ((UiPanelBase)wheelTowerRecordTeamInfoPanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				wheelTowerRecordTeamInfoPanel._buffItem = new WheelTowerBuffGridItem();
				val2 = wheelTowerRecordTeamInfoPanel._buffItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerRecordTeamInfoPanel.GetItem(3)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
					return;
				}
				goto IL_00e6;
				IL_00e6:
				val.GetResult();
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

	private GenericLayout<WheelTowerRecordRoleGridItem, RoleDataWithBranch>? _roleLayout;

	private WheelTowerBuffGridItem? _buffItem;

	private GenericLayout<WheelTowerAssistanceAvatarItem, RoleDataWithBranch>? _burnRoleLayout;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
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
		_roleLayout = new GenericLayout<WheelTowerRecordRoleGridItem, RoleDataWithBranch>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateRoleItem);
		InitBurnRoleLayout();
	}

	private void InitBurnRoleLayout()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(6);
		if (horizontalLayout == null)
		{
			return;
		}
		UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
		if (val != null)
		{
			int num = val.GetAttachUIChildren().Num();
			for (int i = 0; i < num; i++)
			{
				UUIItem attachUIChild = val.GetAttachUIChild(i);
				if (attachUIChild != null)
				{
					attachUIChild.SetUIActive(false);
				}
			}
		}
		Func<WheelTowerAssistanceAvatarItem> gridProxyCreateFunction = CreateBurnRoleItem;
		AActor owner = ((UActorComponent)GetItem(7)).GetOwner();
		_burnRoleLayout = new GenericLayout<WheelTowerAssistanceAvatarItem, RoleDataWithBranch>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public void Refresh()
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		NewTowerClimbingLevelRecord currentLevelRecord = instance.GetCurrentLevelRecord();
		int selectedRound = instance.SelectedRound;
		List<RoleDataWithBranch> list = new List<RoleDataWithBranch>();
		foreach (RoleSaveInfo roleSaveInfo in currentLevelRecord.TeamChallengeInfos[selectedRound].RoleSaveInfos)
		{
			list.Add(new RoleDataWithBranch(roleSaveInfo.RoleId, roleSaveInfo.SkillBranchId));
		}
		_roleLayout?.RefreshByData(list);
		List<int> roundSelectBuffList = instance.GetRoundSelectBuffList(selectedRound);
		_buffItem?.Refresh((roundSelectBuffList.Count > 0) ? roundSelectBuffList[0] : 0, isSelected: false, 0);
		RefreshAssistanceInfo(selectedRound);
	}

	private void RefreshAssistanceInfo(int round)
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		bool flag = instance.IsRoundUsingSpecialBuff(round);
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			List<int> roundBurnRoleIdList = instance.GetRoundBurnRoleIdList(round);
			List<RoleDataWithBranch> list = new List<RoleDataWithBranch>();
			for (int i = 0; i < 3; i++)
			{
				int roleId = ((i < roundBurnRoleIdList.Count) ? roundBurnRoleIdList[i] : 0);
				list.Add(new RoleDataWithBranch(roleId, 0));
			}
			_burnRoleLayout?.RefreshByData(list);
		}
	}

	private WheelTowerRecordRoleGridItem CreateRoleItem()
	{
		return new WheelTowerRecordRoleGridItem();
	}

	private WheelTowerAssistanceAvatarItem CreateBurnRoleItem()
	{
		return new WheelTowerAssistanceAvatarItem
		{
			IsOnlyShowIcon = true,
			CanClick = false
		};
	}
}
