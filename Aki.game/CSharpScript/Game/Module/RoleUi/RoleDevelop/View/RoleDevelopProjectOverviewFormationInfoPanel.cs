using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectOverviewFormationInfoPanel : RoleDevelopProjectOverviewBaseInfoPanel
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
		ThirdPositionBackupItem2,
		RecommendPanel,
		EmptyPanel,
		JumpButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectOverviewFormationInfoPanel _003C_003E4__this;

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
			RoleDevelopProjectOverviewFormationInfoPanel roleDevelopProjectOverviewFormationInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					roleDevelopProjectOverviewFormationInfoPanel.FirstRoleItem = roleDevelopProjectOverviewFormationInfoPanel.CreateFormationItem(0, list);
					roleDevelopProjectOverviewFormationInfoPanel.SecondRoleItem = roleDevelopProjectOverviewFormationInfoPanel.CreateFormationItem(1, list);
					roleDevelopProjectOverviewFormationInfoPanel.ThirdRoleItem = roleDevelopProjectOverviewFormationInfoPanel.CreateFormationItem(5, list);
					int[] array = new int[2] { 3, 4 };
					foreach (int slot in array)
					{
						roleDevelopProjectOverviewFormationInfoPanel.SecondBackupItems.Add(roleDevelopProjectOverviewFormationInfoPanel.CreateFormationItem(slot, list));
					}
					array = new int[2] { 7, 8 };
					foreach (int slot2 in array)
					{
						roleDevelopProjectOverviewFormationInfoPanel.ThirdBackupItems.Add(roleDevelopProjectOverviewFormationInfoPanel.CreateFormationItem(slot2, list));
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

	private RoleDevelopProjectOverviewFormationItem FirstRoleItem;

	private RoleDevelopProjectOverviewFormationItem SecondRoleItem;

	private RoleDevelopProjectOverviewFormationItem ThirdRoleItem;

	private readonly List<RoleDevelopProjectOverviewFormationItem> SecondBackupItems = new List<RoleDevelopProjectOverviewFormationItem>();

	private readonly List<RoleDevelopProjectOverviewFormationItem> ThirdBackupItems = new List<RoleDevelopProjectOverviewFormationItem>();

	protected override void OnRegisterComponent()
	{
		int num = 12;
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
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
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

	private RoleDevelopProjectOverviewFormationItem CreateFormationItem(int slot, List<UniTask> promiseList)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopProjectOverviewFormationItem roleDevelopProjectOverviewFormationItem = new RoleDevelopProjectOverviewFormationItem();
		promiseList.Add(roleDevelopProjectOverviewFormationItem.CreateThenShowByActorAsync(((UActorComponent)GetItem(slot)).GetOwner()));
		return roleDevelopProjectOverviewFormationItem;
	}

	protected override void OnRefreshPanel(bool forceRefresh)
	{
		List<RoleDevelopTeamRecommendInfo> teamRecommendData = RoleDevelopModel.Instance.GetTeamRecommendData(Data.GetId());
		RoleDevelopTeamRecommendInfo roleDevelopTeamRecommendInfo = ((teamRecommendData != null && teamRecommendData.Count > 0) ? teamRecommendData[0] : null);
		GetItem(9).SetUIActive(roleDevelopTeamRecommendInfo != null);
		GetItem(10).SetUIActive(roleDevelopTeamRecommendInfo == null);
		if (roleDevelopTeamRecommendInfo != null)
		{
			FirstRoleItem.Refresh(Data.GetId());
			RefreshTeammate(0, SecondRoleItem, 2, SecondBackupItems, roleDevelopTeamRecommendInfo);
			RefreshTeammate(1, ThirdRoleItem, 6, ThirdBackupItems, roleDevelopTeamRecommendInfo);
		}
	}

	private void RefreshTeammate(int teammateIndex, RoleDevelopProjectOverviewFormationItem mainItem, int backupPanelSlot, List<RoleDevelopProjectOverviewFormationItem> backupItems, RoleDevelopTeamRecommendInfo teamInfo)
	{
		RoleDevelopTeamRecommendTeammate roleDevelopTeamRecommendTeammate = ((teammateIndex < teamInfo.Teammates.Count) ? teamInfo.Teammates[teammateIndex] : null);
		mainItem.Refresh((roleDevelopTeamRecommendTeammate?.Main?.RoleId).GetValueOrDefault());
		List<RoleDevelopTeamRecommendRoleInfo> list = roleDevelopTeamRecommendTeammate?.Spares;
		int num = list?.Count ?? 0;
		GetItem(backupPanelSlot).SetUIActive(num > 0);
		for (int i = 0; i < backupItems.Count; i++)
		{
			backupItems[i].Refresh((i < num) ? list[i].RoleId : 0, isSmallIcon: true);
		}
	}
}
