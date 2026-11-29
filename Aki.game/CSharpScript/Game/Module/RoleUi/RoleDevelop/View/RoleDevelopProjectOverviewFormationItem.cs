using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectOverviewFormationItem : GridProxyAbstract<RoleDevelopOverviewFormationData>
{
	private enum EComponentType
	{
		FirstPositionItem,
		SecondPositionItem,
		SecondPositionBackupPanel,
		SecondPositionBackupItem1,
		SecondPositionBackupItem2,
		ThirdPositionItem,
		ThirdPositionBackupPanel,
		ThirdPositionBackupItem1,
		ThirdPositionBackupItem2
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectOverviewFormationItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectOverviewFormationItem roleDevelopProjectOverviewFormationItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					roleDevelopProjectOverviewFormationItem.FirstRoleItem = roleDevelopProjectOverviewFormationItem.CreateRoleItem(0, list);
					roleDevelopProjectOverviewFormationItem.SecondRoleItem = roleDevelopProjectOverviewFormationItem.CreateRoleItem(1, list);
					roleDevelopProjectOverviewFormationItem.ThirdRoleItem = roleDevelopProjectOverviewFormationItem.CreateRoleItem(5, list);
					int[] array = new int[2] { 3, 4 };
					foreach (int slot in array)
					{
						roleDevelopProjectOverviewFormationItem.SecondBackupItems.Add(roleDevelopProjectOverviewFormationItem.CreateRoleItem(slot, list));
					}
					array = new int[2] { 7, 8 };
					foreach (int slot2 in array)
					{
						roleDevelopProjectOverviewFormationItem.ThirdBackupItems.Add(roleDevelopProjectOverviewFormationItem.CreateRoleItem(slot2, list));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private RoleDevelopProjectOverviewFormationRoleItem FirstRoleItem;

	private RoleDevelopProjectOverviewFormationRoleItem SecondRoleItem;

	private RoleDevelopProjectOverviewFormationRoleItem ThirdRoleItem;

	private readonly List<RoleDevelopProjectOverviewFormationRoleItem> SecondBackupItems = new List<RoleDevelopProjectOverviewFormationRoleItem>();

	private readonly List<RoleDevelopProjectOverviewFormationRoleItem> ThirdBackupItems = new List<RoleDevelopProjectOverviewFormationRoleItem>();

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private RoleDevelopProjectOverviewFormationRoleItem CreateRoleItem(int slot, List<UniTask> promiseList)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopProjectOverviewFormationRoleItem roleDevelopProjectOverviewFormationRoleItem = new RoleDevelopProjectOverviewFormationRoleItem();
		promiseList.Add(roleDevelopProjectOverviewFormationRoleItem.CreateThenShowByActorAsync(((UActorComponent)GetItem(slot)).GetOwner()));
		return roleDevelopProjectOverviewFormationRoleItem;
	}

	public override void Refresh(RoleDevelopOverviewFormationData data, bool isSelected, int gridIndex)
	{
		RoleDevelopTeamRecommendInfo teamInfo = data.TeamInfo;
		FirstRoleItem.Refresh(data.RoleId, teamInfo.SkillBranchId);
		RefreshTeammate(0, SecondRoleItem, 2, SecondBackupItems, teamInfo);
		RefreshTeammate(1, ThirdRoleItem, 6, ThirdBackupItems, teamInfo);
	}

	private void RefreshTeammate(int teammateIndex, RoleDevelopProjectOverviewFormationRoleItem mainItem, int backupPanelSlot, List<RoleDevelopProjectOverviewFormationRoleItem> backupItems, RoleDevelopTeamRecommendInfo teamInfo)
	{
		RoleDevelopTeamRecommendTeammate roleDevelopTeamRecommendTeammate = ((teammateIndex < teamInfo.Teammates.Count) ? teamInfo.Teammates[teammateIndex] : null);
		mainItem.Refresh((roleDevelopTeamRecommendTeammate?.Main?.RoleId).GetValueOrDefault(), (roleDevelopTeamRecommendTeammate?.Main?.SkillBranchId).GetValueOrDefault());
		List<RoleDevelopTeamRecommendRoleInfo> list = roleDevelopTeamRecommendTeammate?.Spares;
		int num = list?.Count ?? 0;
		GetItem(backupPanelSlot).SetUIActive(num > 0);
		for (int i = 0; i < backupItems.Count; i++)
		{
			RoleDevelopTeamRecommendRoleInfo roleDevelopTeamRecommendRoleInfo = ((i < num) ? list[i] : null);
			backupItems[i].Refresh(roleDevelopTeamRecommendRoleInfo?.RoleId ?? 0, roleDevelopTeamRecommendRoleInfo?.SkillBranchId ?? 0, isSmallIcon: true);
		}
	}
}
