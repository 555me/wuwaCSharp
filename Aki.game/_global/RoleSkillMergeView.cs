using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.RoleUi.RoleSkill;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleSkillMergeView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		RoleSkillTreeItem,
		RoleSkillTreeInfoItem,
		CaptionItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeItems_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillMergeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillMergeView roleSkillMergeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleSkillMergeView.RoleSkillTreeItem = new RoleSkillTreeItem();
					roleSkillMergeView.RoleSkillTreeItem.SetEnableSwitchBranch(isEnable: true);
					roleSkillMergeView.RoleSkillTreeInfoItem = new RoleSkillTreeInfoItem();
					roleSkillMergeView.RoleSkillTreeInfoItem.SetSkillBranchEnable(isEnable: true);
					roleSkillMergeView.RoleSkillTreeInfoItem.SetParentView(roleSkillMergeView);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						roleSkillMergeView.RoleSkillTreeItem.CreateThenShowByResourceIdAsync("UiItem_RoleSkillTree", roleSkillMergeView.GetItem(0)),
						roleSkillMergeView.RoleSkillTreeInfoItem.CreateThenShowByResourceIdAsync("UiItem_RoleSkillTreeDetail", roleSkillMergeView.GetItem(1))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeItems_003Ed__12>(ref val2, ref this);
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
				roleSkillMergeView.RoleSkillTreeInfoItem.OnBackBtnCallBack = roleSkillMergeView.OnBackButtonClick;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillMergeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillMergeView roleSkillMergeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roleSkillMergeView.InitializeItems();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				roleSkillMergeView.Init();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingCloseSequenceAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillMergeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillMergeView roleSkillMergeView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b0;
				}
				if (roleSkillMergeView.RoleSkillTreeInfoItem != null && roleSkillMergeView.RoleSkillTreeItem != null)
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						roleSkillMergeView.RoleSkillTreeInfoItem.PlayItemSequenceAsync("Close"),
						roleSkillMergeView.RoleSkillTreeItem.PlayItemSequenceAsync("Close")
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00b0;
				}
				goto end_IL_000e;
				IL_00b0:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingStartSequenceAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillMergeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillMergeView roleSkillMergeView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0077;
				}
				if (roleSkillMergeView.RoleSkillTreeInfoItem != null)
				{
					UniTask val2 = roleSkillMergeView.RoleSkillTreeInfoItem.PlayItemSequenceAsync("Start");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0077;
				}
				goto end_IL_000e;
				IL_0077:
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

	private RoleSkillTreeItem? RoleSkillTreeItem;

	private RoleSkillTreeInfoItem? RoleSkillTreeInfoItem;

	private readonly RoleSkillTreeItemData RoleSkillTreeItemData = new RoleSkillTreeItemData();

	private readonly IRoleSkillTreeInfoItemData RoleSkillTreeInfoItemData = new RoleSkillTreeInfoItemData();

	private int WaitToSelectNodeIndex = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<RoleSkillTreeSkillItemBase>(EEventName.OnSkillTreeNodeToggleClick, OnNodeToggleClick);
		EventSystem.Instance.Add<int>(EEventName.SkillTreeNodeActive, OnSkillNodeLevelUp);
		EventSystem.Instance.Add<int>(EEventName.SkillTreeNodeLevelUp, OnSkillNodeLevelUp);
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchChanged, OnRoleSkillBranchChanged);
		EventSystem.Instance.Add(EEventName.OnRoleSkillInputPanelVisible, (Delegate)new Action<bool>(OnRoleSkillInputPanelVisible));
		EventSystem.Instance.Add<bool>(EEventName.OnSkillShowTagToggleChanged, OnSkillShowTagToggleChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<RoleSkillTreeSkillItemBase>(EEventName.OnSkillTreeNodeToggleClick, OnNodeToggleClick);
		EventSystem.Instance.Remove<int>(EEventName.SkillTreeNodeActive, OnSkillNodeLevelUp);
		EventSystem.Instance.Remove<int>(EEventName.SkillTreeNodeLevelUp, OnSkillNodeLevelUp);
		EventSystem.Instance.Remove<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
		EventSystem.Instance.Remove<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		EventSystem.Instance.Remove<int>(EEventName.OnRoleSkillBranchChanged, OnRoleSkillBranchChanged);
		EventSystem.Instance.Remove(EEventName.OnRoleSkillInputPanelVisible, (Delegate)new Action<bool>(OnRoleSkillInputPanelVisible));
		EventSystem.Instance.Remove<bool>(EEventName.OnSkillShowTagToggleChanged, OnSkillShowTagToggleChanged);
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

	protected override void OnBeforeShow()
	{
		Refresh();
		if (WaitToSelectNodeIndex >= 0)
		{
			SelectNodeByNodeIndex(WaitToSelectNodeIndex);
			WaitToSelectNodeIndex = -1;
		}
		RoleSkillTreeItem?.PlayItemSequence("MoveRight");
		RoleSkillTreeInfoItem?.PlayItemSequence("Start");
	}

	[AsyncStateMachine(typeof(_003CInitializeItems_003Ed__12))]
	private UniTask InitializeItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeItems_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeItems_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__13))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__14))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBackButtonClick()
	{
		CloseMe();
	}

	private void Init()
	{
		IRoleDevSkillMergeViewParams roleDevSkillMergeViewParams = OpenParam as IRoleDevSkillMergeViewParams;
		RoleSkillTreeItemData.RoleId = roleDevSkillMergeViewParams.RoleId;
		RoleSkillTreeInfoItemData.RoleId = roleDevSkillMergeViewParams.RoleId;
		WaitToSelectNodeIndex = roleDevSkillMergeViewParams.SkillNodeIndex;
	}

	private void SelectNodeByNodeIndex(int nodeIndex)
	{
		RoleSkillTreeSkillItemBase skillItemByIndex = RoleSkillTreeItem.GetSkillItemByIndex(nodeIndex);
		if (skillItemByIndex != null)
		{
			RoleSkillTreeItem.SelectSkillItem(skillItemByIndex, bFireEvent: true);
			UpdateSkillTreeInfo();
		}
	}

	private void Refresh()
	{
		RoleSkillTreeItem?.UpdateRole(RoleSkillTreeItemData.RoleId);
		RoleSkillTreeItem?.SetSkillInputButtonVisible(bVisible: false);
		UpdateSkillTreeInfo();
	}

	private void OnNodeToggleClick(RoleSkillTreeSkillItemBase skillItem)
	{
		RoleSkillTreeItem?.SelectSkillItem(skillItem);
		UpdateSkillTreeInfo();
	}

	private void UpdateSkillTreeInfo()
	{
		RoleSkillTreeSkillItemBase roleSkillTreeSkillItemBase = RoleSkillTreeItem?.GetCurrentSelectedSkillItem();
		if (roleSkillTreeSkillItemBase != null)
		{
			ESkillTreeNodeType value = roleSkillTreeSkillItemBase.GetType().Value;
			if (value == ESkillTreeNodeType.OuterAttribute || value == ESkillTreeNodeType.OuterPassiveSkill)
			{
				UpdateTreeInfoItem();
				return;
			}
			int roleId = roleSkillTreeSkillItemBase.GetRoleId();
			int upgradeSkillId = roleSkillTreeSkillItemBase.GetUpgradeSkillId();
			int skillId = ((upgradeSkillId > 0) ? upgradeSkillId : roleSkillTreeSkillItemBase.GetSkillId());
			RoleController.Instance.SendRoleSkillViewRequest(roleId, skillId, UpdateTreeInfoItem);
		}
	}

	private void UpdateTreeInfoItem()
	{
		RoleSkillTreeSkillItemBase roleSkillTreeSkillItemBase = RoleSkillTreeItem?.GetCurrentSelectedSkillItem();
		if (roleSkillTreeSkillItemBase != null)
		{
			int skillNodeId = roleSkillTreeSkillItemBase.GetSkillNodeId();
			RoleSkillTreeInfoItemData.SkillNodeId = skillNodeId;
			RoleSkillTreeInfoItem.Update(RoleSkillTreeInfoItemData);
			RoleSkillTreeInfoItem.ShowLeftPanelByTabType(RoleSkillTreeInfoItem.GetCurSkillTabShowType());
		}
	}

	private void OnSkillNodeLevelUp(int nodeId)
	{
		RoleSkillTreeItem?.OnSkillNodeLevelUp(nodeId);
		UpdateSkillTreeInfo();
	}

	private void OnAddCommonItemList(IReadOnlyList<IProto_NormalItem> _)
	{
		RoleSkillTreeItem?.OnAddCommonItemList();
	}

	private void OnCommonItemCountAnyChange(int i, int i1)
	{
		RoleSkillTreeInfoItem?.OnCommonItemCountAnyChange();
	}

	private void OnRoleSkillBranchChanged(int i)
	{
		RoleSkillTreeItem?.OnRoleSkillBranchChanged();
		UpdateSkillTreeInfo();
	}

	private void OnRoleSkillInputPanelVisible(bool visible)
	{
		RoleSkillTreeItem?.SetSkillBranchVisible(ESkillBranchInvisibleReason.SkillInputPanel, !visible);
	}

	private void OnSkillShowTagToggleChanged(bool isVisible)
	{
		RoleSkillTreeItem?.RefreshAllShowTags();
	}
}
