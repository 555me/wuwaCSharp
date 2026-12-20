using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerRecommendView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerRecommendView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerRecommendView wheelTowerRecommendView = _003C_003E4__this;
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
						goto IL_0184;
					}
					wheelTowerRecommendView.TeamScrollView = new GenericScrollViewNew<WheelTowerRecommendTeam, NewTowerRecommendTeam>(wheelTowerRecommendView.GetScrollViewWithScrollbar(0), wheelTowerRecommendView.CreateTeamItem);
					val2 = WheelTowerController.Instance.RequestRecommendInfo();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val, ref this);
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
				int levelId = WheelTowerModel.Instance.GetCurrentLevelRecord().LevelId;
				int selectedBossId = WheelTowerModel.Instance.SelectedBossId;
				Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(selectedBossId);
				int num2;
				if (!waveConfigById.HasValue)
				{
					num2 = 0;
				}
				else
				{
					NewTowerWave valueOrDefault = waveConfigById.GetValueOrDefault();
					num2 = valueOrDefault.RecommendId;
				}
				int recommendId = num2;
				IList<NewTowerRecommendTeam> levelRecommendTeam = WheelTowerModel.Instance.ActivityData.GetLevelRecommendTeam(levelId, recommendId);
				UUIText? text = wheelTowerRecommendView.GetText(1);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(levelRecommendTeam.Count == 0);
				}
				val2 = wheelTowerRecommendView.TeamScrollView.RefreshByDataAsync(new List<NewTowerRecommendTeam>(levelRecommendTeam));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val, ref this);
					return;
				}
				goto IL_0184;
				IL_0184:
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

	private GenericScrollViewNew<WheelTowerRecommendTeam, NewTowerRecommendTeam>? TeamScrollView;

	public WheelTowerRecommendView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private WheelTowerRecommendTeam CreateTeamItem()
	{
		return new WheelTowerRecommendTeam
		{
			OnApplyBtnClick = OnApplyBtnClick
		};
	}

	private void OnApplyBtnClick(NewTowerRecommendTeam data)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (int roleId in data.RoleIds)
		{
			Nullable correctMainRoleConfig = RoleModel.Instance.GetCorrectMainRoleConfig(roleId);
			int item;
			if (!correctMainRoleConfig.HasValue)
			{
				item = roleId;
			}
			else
			{
				MainRoleConfig value = correctMainRoleConfig.Value;
				item = value.Id;
			}
			list.Add(item);
		}
		WheelTowerModel.Instance.SelectedRoleList = list;
		WheelTowerModel.Instance.SelectedBuff = ((data.BuffIds.Count > 0) ? data.BuffIds[0] : 0);
		if (!WheelTowerModel.Instance.IsSpecialBuff(WheelTowerModel.Instance.SelectedBuff))
		{
			WheelTowerModel.Instance.SetTmpAssistanceBurnRoles(new List<int>());
			WheelTowerModel.Instance.SelectedBuffTab = EWheelTowerBuffTab.Normal;
		}
		for (int i = 0; i < data.SkillBranchIds.Count && i < list.Count; i++)
		{
			RoleModel.Instance.SetRoleSkillBranchGamePlayCache(list[i], data.SkillBranchIds[i], ESkillBranchCacheType.WheelTower);
		}
		CloseMe();
	}
}
