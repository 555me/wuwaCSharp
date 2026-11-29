using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi.RoleSkill;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleSkillTreeView : UiTabViewBase
{
	private enum EComponent
	{
		RoleSkillTreeItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillTreeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillTreeView roleSkillTreeView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bf;
				}
				roleSkillTreeView.RoleViewAgent = roleSkillTreeView.ExtraParams as RoleViewAgent;
				if (roleSkillTreeView.RoleViewAgent != null)
				{
					roleSkillTreeView.RoleSkillTreeItem = new RoleSkillTreeItem();
					roleSkillTreeView.RoleSkillTreeItem.SetEnableSwitchBranch(roleSkillTreeView.RoleViewAgent.GetRoleSystemMode() != ERoleSystemMode.Preview);
					UniTask val2 = roleSkillTreeView.RoleSkillTreeItem.CreateThenShowByResourceIdAsync("UiItem_RoleSkillTree", roleSkillTreeView.GetItem(0));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_00bf;
				}
				goto end_IL_000e;
				IL_00bf:
				val.GetResult();
				end_IL_000e:;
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

	private RoleViewAgent? RoleViewAgent;

	private RoleSkillTreeItem? RoleSkillTreeItem;

	private int RoleId;

	private readonly RoleSkillTreeInfoViewData TreeInfoViewData = new RoleSkillTreeInfoViewData();

	private int TreeInfoViewId = -1;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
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

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, OnRoleChange);
		EventSystem.Instance.Add<RoleSkillTreeSkillItemBase>(EEventName.OnSkillTreeNodeToggleClick, OnNodeToggleClick);
		EventSystem.Instance.Add(EEventName.OnRoleInternalViewQuit, (Action)OnRoleInternalViewQuit);
		EventSystem.Instance.Add<EUiTabViewName, int>(EEventName.SelectRoleTabOutside, OnSelectRoleTabOutside);
		EventSystem.Instance.Add<int>(EEventName.SkillTreeNodeActive, OnAttributeNodeActive);
		EventSystem.Instance.Add<int>(EEventName.SkillTreeNodeLevelUp, OnSkillNodeLevelUp);
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchChanged, OnRoleSkillBranchChanged);
		EventSystem.Instance.Add(EEventName.OnRoleSkillInputPanelVisible, (Delegate)new Action<bool>(OnRoleSkillInputPanelVisible));
		EventSystem.Instance.Add<bool>(EEventName.OnSkillShowTagToggleChanged, OnSkillShowTagToggleChanged);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RoleSystemChangeRole, OnRoleChange);
		EventSystem.Instance.Remove<RoleSkillTreeSkillItemBase>(EEventName.OnSkillTreeNodeToggleClick, OnNodeToggleClick);
		EventSystem.Instance.Remove(EEventName.OnRoleInternalViewQuit, (Action)OnRoleInternalViewQuit);
		EventSystem.Instance.Remove<EUiTabViewName, int>(EEventName.SelectRoleTabOutside, OnSelectRoleTabOutside);
		EventSystem.Instance.Remove<int>(EEventName.SkillTreeNodeActive, OnAttributeNodeActive);
		EventSystem.Instance.Remove<int>(EEventName.SkillTreeNodeLevelUp, OnSkillNodeLevelUp);
		EventSystem.Instance.Remove<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
		EventSystem.Instance.Remove<int>(EEventName.OnRoleSkillBranchChanged, OnRoleSkillBranchChanged);
		EventSystem.Instance.Remove(EEventName.OnRoleSkillInputPanelVisible, (Delegate)new Action<bool>(OnRoleSkillInputPanelVisible));
		EventSystem.Instance.Remove<bool>(EEventName.OnSkillShowTagToggleChanged, OnSkillShowTagToggleChanged);
	}

	protected override void OnBeforeShow()
	{
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Skill, reLoop: false, reLoopFromLoopToStart: false, waitLaseStateEnd: true);
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		UpdateRole(curSelectRoleId);
		(UiSceneManager.Instance.GetRoleSystemRoleActor().Model?.CheckGetComponent<UiModelLoadingIconComponent>())?.SetLoadingOpen(isOpen: false);
	}

	protected override void OnBeforeHide()
	{
		if (UiSceneManager.Instance.HasRoleSystemRoleActor())
		{
			(UiSceneManager.Instance.GetRoleSystemRoleActor().Model?.CheckGetComponent<UiModelLoadingIconComponent>())?.SetLoadingOpen(isOpen: true);
		}
		RoleSkillTreeItem?.SetSkillBranchTipsVisible(visible: false);
	}

	protected override void OnAfterShow()
	{
		RoleSkillTreeLogEvent logData = new RoleSkillTreeLogEvent();
		LogReportController.Instance.LogReport(logData);
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		EUiTabViewName? preSelectTabName = RoleViewAgent.GetPreSelectTabName();
		if ((preSelectTabName.HasValue ? ((string)preSelectTabName.GetValueOrDefault()) : null) == GetViewName())
		{
			RoleSkillTreeItem?.PlayItemSequence("ChangeRole");
		}
		else
		{
			RoleSkillTreeItem?.PlayItemSequence("Sle");
		}
	}

	protected override void OnShowUiTabViewFromView()
	{
		RoleSkillTreeItem?.PlayItemSequence("Start");
	}

	private void OnRoleChange(int roleId)
	{
		RoleSkillTreeItem.PlayItemSequence("ChangeRole");
		UpdateRole(roleId);
		RoleSkillTreeItem?.SetSkillBranchTipsVisible(visible: false);
	}

	private void OnRoleInternalViewQuit()
	{
		RoleSkillTreeItem.PlayItemSequence("MoveLeft");
		RoleSkillTreeItem.CancelToggleSelect();
		SetSkillInputButtonVisible(bVisible: true);
		TreeInfoViewId = -1;
	}

	private void OnSelectRoleTabOutside(EUiTabViewName eUiTabViewName, int i)
	{
		RoleSkillTreeItem.PlayItemSequence("MoveLeft");
		RoleSkillTreeItem.CancelToggleSelect();
		SetSkillInputButtonVisible(bVisible: true);
	}

	private void OnAttributeNodeActive(int nodeId)
	{
		RoleSkillTreeItem?.OnAttributeNodeActive(nodeId);
		if (RoleViewAgent.RoleViewState == ERoleViewState.Internal)
		{
			UpdateSkillTreeInfoView();
		}
	}

	private void OnSkillNodeLevelUp(int nodeId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		RoleSkillTreeItem?.OnSkillNodeLevelUp(nodeId);
		if (RoleViewAgent.RoleViewState == ERoleViewState.Internal)
		{
			SkillTree value = RoleSkillConfig.Instance.GetSkillTreeNode(nodeId).Value;
			int skillId = value.SkillId;
			int upgradeSkillIdIfUpgraded = RoleModel.Instance.GetUpgradeSkillIdIfUpgraded(skillId, RoleId);
			int skillId2 = ((upgradeSkillIdIfUpgraded > 0) ? upgradeSkillIdIfUpgraded : skillId);
			RoleController.Instance.SendRoleSkillViewRequest(RoleId, skillId2, UpdateSkillTreeInfoView);
		}
	}

	private void OnNodeToggleClick(RoleSkillTreeSkillItemBase skillItem)
	{
		RoleSkillTreeItem?.SelectSkillItem(skillItem);
		ShowSkillTreeInfo();
	}

	private void OnAddCommonItemList(IReadOnlyList<IProto_NormalItem> _)
	{
		RoleSkillTreeItem?.OnAddCommonItemList();
	}

	private void UpdateRole(int roleId)
	{
		RoleId = roleId;
		Refresh();
	}

	public void Refresh()
	{
		RoleSkillTreeItem?.UpdateRole(RoleId);
	}

	private void ShowSkillTreeInfo()
	{
		RoleSkillTreeSkillItemBase roleSkillTreeSkillItemBase = RoleSkillTreeItem?.GetCurrentSelectedSkillItem();
		if (roleSkillTreeSkillItemBase != null)
		{
			int roleId = roleSkillTreeSkillItemBase.GetRoleId();
			ERoleViewState roleViewState = RoleViewAgent.RoleViewState;
			ESkillTreeNodeType? type = roleSkillTreeSkillItemBase.GetType();
			Action action = null;
			action = ((roleViewState != ERoleViewState.Internal) ? new Action(OpenSkillTreeInfoView) : new Action(UpdateSkillTreeInfoView));
			if (type == ESkillTreeNodeType.OuterAttribute || type == ESkillTreeNodeType.OuterPassiveSkill)
			{
				action();
				return;
			}
			int upgradeSkillId = roleSkillTreeSkillItemBase.GetUpgradeSkillId();
			int skillId = ((upgradeSkillId > 0) ? upgradeSkillId : roleSkillTreeSkillItemBase.GetSkillId());
			RoleController.Instance.SendRoleSkillViewRequest(roleId, skillId, action);
		}
	}

	private void UpdateSkillTreeInfoView()
	{
		UpdateSkillTreeInfoViewData();
		if (RoleViewAgent.RoleViewState != ERoleViewState.External && TreeInfoViewId != -1)
		{
			(UiManager.Instance.GetView(TreeInfoViewId) as RoleSkillTreeInfoView)?.Refresh();
		}
	}

	private void OpenSkillTreeInfoView()
	{
		if (RoleSkillTreeItem?.GetCurrentSelectedSkillItem() != null)
		{
			UpdateSkillTreeInfoViewData();
			UiManager.Instance.OpenView(EUiViewName.RoleSkillTreeInfoView, TreeInfoViewData, (bool success, int viewId) =>
			{
				TreeInfoViewId = viewId;
			});
			SetSkillInputButtonVisible(bVisible: false);
			RoleSkillTreeItem.PlayItemSequence("MoveRight");
			EventSystem.Instance.Emit(EEventName.OnRoleInternalViewEnter);
		}
	}

	private void UpdateSkillTreeInfoViewData()
	{
		RoleSkillTreeSkillItemBase roleSkillTreeSkillItemBase = RoleSkillTreeItem?.GetCurrentSelectedSkillItem();
		if (roleSkillTreeSkillItemBase != null)
		{
			int skillNodeId = roleSkillTreeSkillItemBase.GetSkillNodeId();
			TreeInfoViewData.RoleId = RoleId;
			TreeInfoViewData.SkillNodeId = skillNodeId;
			TreeInfoViewData.RoleViewAgent = RoleViewAgent;
		}
	}

	private void SetSkillInputButtonVisible(bool bVisible)
	{
		RoleSkillTreeItem?.SetSkillInputButtonVisible(bVisible);
	}

	private void OnRoleSkillBranchChanged(int i)
	{
		RoleSkillTreeItem?.OnRoleSkillBranchChanged();
	}

	private void OnRoleSkillInputPanelVisible(bool visible)
	{
		RoleSkillTreeItem?.SetSkillBranchVisible(ESkillBranchInvisibleReason.SkillInputPanel, !visible);
	}

	private void OnSkillShowTagToggleChanged(bool isVisible)
	{
		RoleSkillTreeItem?.RefreshAllShowTags();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "FirstDoubleTag")
		{
			return RoleSkillTreeItem?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}
