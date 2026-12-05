using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerTeamSelectMainPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerTeamSelectMainPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerTeamSelectMainPanel wheelTowerTeamSelectMainPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerTeamSelectMainPanel.RoleSelectPanel = new WheelTowerRoleSelectPanel();
					wheelTowerTeamSelectMainPanel.TeamSelectPanel = new WheelTowerTeamSelectPanel();
					wheelTowerTeamSelectMainPanel.TemplateSelectPanel = new WheelTowerTemplateSelectPanel();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						wheelTowerTeamSelectMainPanel.RoleSelectPanel.CreateByActorAsync(((UActorComponent)wheelTowerTeamSelectMainPanel.GetItem(2)).GetOwner()),
						wheelTowerTeamSelectMainPanel.TeamSelectPanel.CreateByActorAsync(((UActorComponent)wheelTowerTeamSelectMainPanel.GetItem(3)).GetOwner()),
						wheelTowerTeamSelectMainPanel.TemplateSelectPanel.CreateByActorAsync(((UActorComponent)wheelTowerTeamSelectMainPanel.GetItem(4)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				RoleSelectModel.Instance.ClearData();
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

	public Action<ESelectMode, int>? OnSelectModeChange;

	public Action<int>? OnRoleSelect;

	public Action<int>? OnTeamSelect;

	private GenericLayout<TeamTabItem, string>? TabComponent;

	private WheelTowerRoleSelectPanel? RoleSelectPanel;

	private WheelTowerTeamSelectPanel? TeamSelectPanel;

	private WheelTowerTemplateSelectPanel? TemplateSelectPanel;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchChanged, OnRoleSkillBranchChanged);
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, OnRoleSkillBranchChanged);
	}

	protected override void OnAfterHide()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnRoleSkillBranchChanged, OnRoleSkillBranchChanged);
		EventSystem.Instance.Remove<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, OnRoleSkillBranchChanged);
	}

	protected override void OnStart()
	{
		TabComponent = new GenericLayout<TeamTabItem, string>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateTab);
		TabComponent.RefreshByData(new _003C_003Ez__ReadOnlyArray<string>(new string[3] { "WheelBattleSelect_Role", "WheelBattleSelect_Team", "WheelBattleSelect_Template" }), () =>
		{
			OnClickTab(0);
		});
		RoleSelectPanel.OnRoleSelect = (int roleId) =>
		{
			OnRoleSelect?.Invoke(roleId);
		};
		TeamSelectPanel.OnTeamSelectCallback = (int teamId) =>
		{
			OnTeamSelect?.Invoke(teamId);
		};
		TemplateSelectPanel.OnTemplateSelect = (int roleId) =>
		{
			OnRoleSelect?.Invoke(roleId);
		};
	}

	public void RefreshPanel()
	{
		switch (TabComponent?.GetSelectedGridIndex() ?? (-1))
		{
		case 0:
			RoleSelectPanel?.OnlyRefreshScroll();
			break;
		case 2:
			TemplateSelectPanel?.OnlyRefreshScroll();
			break;
		case 1:
			TeamSelectPanel?.Refresh();
			break;
		}
	}

	public UUIItem? GetTabItem(int index)
	{
		return TabComponent?.GetGridByDisplayIndex(index);
	}

	private void OnRoleSkillBranchChanged(int roleId)
	{
		switch (TabComponent?.GetSelectedGridIndex() ?? (-1))
		{
		case 0:
			RoleSelectPanel?.RefreshRoleSkillBranch(roleId);
			break;
		case 2:
			TemplateSelectPanel?.RefreshRoleSkillBranch(roleId);
			break;
		case 1:
			TeamSelectPanel?.Refresh();
			break;
		}
	}

	private TeamTabItem CreateTab()
	{
		TeamTabItem teamTabItem = new TeamTabItem();
		teamTabItem.SetToggleClickCallback(OnClickTab);
		return teamTabItem;
	}

	private void OnClickTab(int index)
	{
		TabComponent?.SelectGridProxy(index);
		RoleSelectPanel?.SetUiActive(index == 0);
		TeamSelectPanel?.SetUiActive(index == 1);
		TemplateSelectPanel?.SetUiActive(index == 2);
		int arg = 0;
		switch ((ESelectMode)index)
		{
		case ESelectMode.Role:
			RoleSelectPanel?.Refresh();
			arg = RoleSelectPanel?.GetFirstRoleId() ?? 0;
			break;
		case ESelectMode.Team:
			TeamSelectPanel?.Refresh();
			break;
		case ESelectMode.TemplateRole:
			TemplateSelectPanel?.Refresh();
			arg = TemplateSelectPanel?.GetFirstRoleId() ?? 0;
			break;
		}
		OnSelectModeChange?.Invoke((ESelectMode)index, arg);
	}
}
