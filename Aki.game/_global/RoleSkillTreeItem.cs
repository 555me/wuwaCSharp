using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi.RoleSkill;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleSkillTreeItem : UiPanelBase
{
	private enum EComponent
	{
		InnerPassiveSkillAndOuterPassiveSkillItem,
		InnerSkillAndOuterAttributeItem1,
		InnerSkillAndOuterAttributeItem2,
		InnerSkillAndOuterAttributeItem3,
		InnerSkillAndOuterAttributeItem4,
		OuterPassiveSkillItem,
		SkillInputButton,
		WeakBreakSkillItem,
		BranchItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBranchItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillTreeItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillTreeItem roleSkillTreeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleSkillTreeItem.RoleSkillBranchItem = new RoleSkillBranchItem();
					UniTask val = roleSkillTreeItem.RoleSkillBranchItem.CreateByActorAsync(((UActorComponent)roleSkillTreeItem.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBranchItem_003Ed__15>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitChildComponents_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillTreeItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillTreeItem roleSkillTreeItem = _003C_003E4__this;
			try
			{
				Awaiter val7;
				if (num != 0)
				{
					roleSkillTreeItem.InnerPassiveSkillAndOuterPassiveSkillItem = new RoleSkillInnerPassiveSkillAndOuterPassiveSkillItem();
					roleSkillTreeItem.InnerPassiveSkillAndOuterPassiveSkillItem.SetSkillBranchEnable(roleSkillTreeItem.EnableSwitchBranch);
					UniTask val = roleSkillTreeItem.InnerPassiveSkillAndOuterPassiveSkillItem.CreateThenShowByActorAsync(((UActorComponent)roleSkillTreeItem.GetItem(0)).GetOwner());
					roleSkillTreeItem.OuterPassiveSkillItem = new RoleSkillOuterPassiveSkillItem();
					roleSkillTreeItem.OuterPassiveSkillItem.SetSkillBranchEnable(roleSkillTreeItem.EnableSwitchBranch);
					UniTask val2 = roleSkillTreeItem.OuterPassiveSkillItem.CreateThenShowByActorAsync(((UActorComponent)roleSkillTreeItem.GetItem(5)).GetOwner());
					roleSkillTreeItem.WeakBreakSkillItem = new RoleSkillOuterPassiveSkillItem();
					roleSkillTreeItem.WeakBreakSkillItem.SetSkillBranchEnable(roleSkillTreeItem.EnableSwitchBranch);
					UniTask val3 = roleSkillTreeItem.WeakBreakSkillItem.CreateThenShowByActorAsync(((UActorComponent)roleSkillTreeItem.GetItem(7)).GetOwner());
					UniTask val4 = roleSkillTreeItem.InitInnerSkillAndOuterAttributeItemList();
					UniTask val5 = roleSkillTreeItem.InitBranchItem();
					UniTask val6 = UniTask.WhenAll(new UniTask[5] { val, val2, val3, val4, val5 });
					val7 = val6.GetAwaiter();
					if (!val7.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val7;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitChildComponents_003Ed__12>(ref val7, ref this);
						return;
					}
				}
				else
				{
					val7 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val7.GetResult();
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
	private struct _003CInitInnerSkillAndOuterAttributeItemList_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillTreeItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillTreeItem roleSkillTreeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<EComponent> list = new List<EComponent>
					{
						EComponent.InnerSkillAndOuterAttributeItem1,
						EComponent.InnerSkillAndOuterAttributeItem2,
						EComponent.InnerSkillAndOuterAttributeItem3,
						EComponent.InnerSkillAndOuterAttributeItem4
					};
					roleSkillTreeItem.InnerSkillAndOuterAttributeItemList = new RoleSkillInnerSkillAndOuterAttributeItem[list.Count];
					List<UniTask> list2 = new List<UniTask>();
					for (int i = 0; i < list.Count; i++)
					{
						EComponent name = list[i];
						RoleSkillInnerSkillAndOuterAttributeItem roleSkillInnerSkillAndOuterAttributeItem = new RoleSkillInnerSkillAndOuterAttributeItem();
						roleSkillInnerSkillAndOuterAttributeItem.SetSkillBranchEnable(roleSkillTreeItem.EnableSwitchBranch);
						UniTask item = roleSkillInnerSkillAndOuterAttributeItem.CreateThenShowByActorAsync(((UActorComponent)roleSkillTreeItem.GetItem((int)name)).GetOwner());
						roleSkillTreeItem.InnerSkillAndOuterAttributeItemList[i] = roleSkillInnerSkillAndOuterAttributeItem;
						list2.Add(item);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitInnerSkillAndOuterAttributeItemList_003Ed__14>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillTreeItem _003C_003E4__this;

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
			RoleSkillTreeItem roleSkillTreeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roleSkillTreeItem.InitChildComponents();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				roleSkillTreeItem.SequencePlayer = new LevelSequencePlayer(roleSkillTreeItem.GetRootItem());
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
	private struct _003CPlayItemSequenceAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillTreeItem _003C_003E4__this;

		public string seq;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillTreeItem roleSkillTreeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roleSkillTreeItem.SequencePlayer.PlaySequenceAsync(seq, new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayItemSequenceAsync_003Ed__27>(ref val2, ref this);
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

	private int RoleId;

	private RoleSkillInnerPassiveSkillAndOuterPassiveSkillItem? InnerPassiveSkillAndOuterPassiveSkillItem;

	private RoleSkillInnerSkillAndOuterAttributeItem[]? InnerSkillAndOuterAttributeItemList;

	private RoleSkillOuterPassiveSkillItem? OuterPassiveSkillItem;

	private RoleSkillTreeSkillItemBase? CurSelectedSkillItem;

	private LevelSequencePlayer? SequencePlayer;

	private RoleSkillOuterPassiveSkillItem? WeakBreakSkillItem;

	private RoleSkillBranchItem? RoleSkillBranchItem;

	private bool EnableSwitchBranch;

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
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnSkillInputButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitChildComponents_003Ed__12))]
	private UniTask InitChildComponents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitChildComponents_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitChildComponents_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh()
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(RoleId);
		RefreshRole(roleDataById.GetRoleSkillTreeConfig());
		RefreshSkillBranch();
	}

	[AsyncStateMachine(typeof(_003CInitInnerSkillAndOuterAttributeItemList_003Ed__14))]
	private UniTask InitInnerSkillAndOuterAttributeItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitInnerSkillAndOuterAttributeItemList_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitInnerSkillAndOuterAttributeItemList_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBranchItem_003Ed__15))]
	private UniTask InitBranchItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBranchItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBranchItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSkillInputButtonClick()
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(RoleId);
		UiManager.Instance.OpenView(EUiViewName.RoleSkillInputView, roleDataById);
	}

	public void UpdateRole(int roleId)
	{
		RoleId = roleId;
		Refresh();
	}

	public void SelectSkillItem(RoleSkillTreeSkillItemBase skillItem, bool bFireEvent = false)
	{
		if (skillItem == CurSelectedSkillItem)
		{
			CurSelectedSkillItem.SetToggleState((EToggleState)1);
			return;
		}
		CurSelectedSkillItem?.SetToggleState((EToggleState)0);
		CurSelectedSkillItem = skillItem;
		CurSelectedSkillItem.SetToggleState((EToggleState)1, bFireEvent);
	}

	public void CancelToggleSelect()
	{
		CurSelectedSkillItem?.SetToggleState((EToggleState)0);
		CurSelectedSkillItem = null;
	}

	public void OnSkillNodeLevelUp(int nodeId)
	{
		OnNodeLevelChange(nodeId);
	}

	public void OnAddCommonItemList()
	{
		Refresh();
	}

	private void OnNodeLevelChange(int nodeId)
	{
		InnerPassiveSkillAndOuterPassiveSkillItem.OnNodeLevelChange(nodeId);
		RoleSkillInnerSkillAndOuterAttributeItem[] innerSkillAndOuterAttributeItemList = InnerSkillAndOuterAttributeItemList;
		for (int i = 0; i < innerSkillAndOuterAttributeItemList.Length; i++)
		{
			innerSkillAndOuterAttributeItemList[i].OnNodeLevelChange(nodeId);
		}
		OuterPassiveSkillItem.OnNodeLevelChange(nodeId);
		WeakBreakSkillItem?.OnNodeLevelChange(nodeId);
	}

	public void OnAttributeNodeActive(int nodeId)
	{
		OnNodeLevelChange(nodeId);
	}

	public void SetSkillInputButtonVisible(bool bVisible)
	{
		((ULGUIBehaviour)GetButton(6)).GetRootComponent().SetUIActive(bVisible);
	}

	public void RefreshRole(IReadOnlyList<SkillTree> configList)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		foreach (SkillTree config in configList)
		{
			SkillTree current = config;
			switch (current.NodeType)
			{
			case 1:
				InnerPassiveSkillAndOuterPassiveSkillItem.Update(RoleId, current.Id);
				break;
			case 2:
				if (current.Coordinate <= InnerSkillAndOuterAttributeItemList.Length)
				{
					InnerSkillAndOuterAttributeItemList[current.Coordinate - 1]?.Update(RoleId, current.Id);
				}
				break;
			case 3:
				if (current.NodeIndex == 8)
				{
					OuterPassiveSkillItem?.Update(RoleId, current.Id);
				}
				else if (current.NodeIndex == 17)
				{
					WeakBreakSkillItem?.Update(RoleId, current.Id);
				}
				break;
			}
		}
	}

	public void PlayItemSequence(string seq)
	{
		SequencePlayer.PlayOrReplaySequenceByName(seq);
	}

	[AsyncStateMachine(typeof(_003CPlayItemSequenceAsync_003Ed__27))]
	public UniTask PlayItemSequenceAsync(string seq)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayItemSequenceAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.seq = seq;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayItemSequenceAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public RoleSkillTreeSkillItemBase? GetSkillItemByIndex(int index)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		SkillTree value;
		if (WeakBreakSkillItem != null)
		{
			Nullable skillTreeNodeConfig = WeakBreakSkillItem.GetSkillTreeNodeConfig();
			if (skillTreeNodeConfig.HasValue)
			{
				value = skillTreeNodeConfig.Value;
				if (index == value.NodeIndex)
				{
					return WeakBreakSkillItem;
				}
			}
		}
		if (OuterPassiveSkillItem != null)
		{
			Nullable skillTreeNodeConfig2 = OuterPassiveSkillItem.GetSkillTreeNodeConfig();
			if (skillTreeNodeConfig2.HasValue)
			{
				value = skillTreeNodeConfig2.Value;
				if (index == value.NodeIndex)
				{
					return OuterPassiveSkillItem;
				}
			}
		}
		RoleSkillInnerSkillAndOuterAttributeItem[] innerSkillAndOuterAttributeItemList = InnerSkillAndOuterAttributeItemList;
		for (int i = 0; i < innerSkillAndOuterAttributeItemList.Length; i++)
		{
			foreach (RoleSkillTreeSkillItemBase skillNodeItem in innerSkillAndOuterAttributeItemList[i].GetSkillNodeItems())
			{
				if (skillNodeItem == null)
				{
					continue;
				}
				Nullable skillTreeNodeConfig3 = skillNodeItem.GetSkillTreeNodeConfig();
				if (skillTreeNodeConfig3.HasValue)
				{
					value = skillTreeNodeConfig3.Value;
					if (index == value.NodeIndex)
					{
						return skillNodeItem;
					}
				}
			}
		}
		foreach (RoleSkillTreeSkillItemBase skillNodeItem2 in InnerPassiveSkillAndOuterPassiveSkillItem.GetSkillNodeItems())
		{
			if (skillNodeItem2 == null)
			{
				continue;
			}
			Nullable skillTreeNodeConfig4 = skillNodeItem2.GetSkillTreeNodeConfig();
			if (skillTreeNodeConfig4.HasValue)
			{
				value = skillTreeNodeConfig4.Value;
				if (index == value.NodeIndex)
				{
					return skillNodeItem2;
				}
			}
		}
		return null;
	}

	public RoleSkillTreeSkillItemBase? GetCurrentSelectedSkillItem()
	{
		return CurSelectedSkillItem;
	}

	private void RefreshSkillBranch()
	{
		RoleSkillBranchItem.Refresh(RoleId, EnableSwitchBranch);
	}

	public void OnRoleSkillBranchChanged()
	{
		RefreshSkillBranch();
		InnerPassiveSkillAndOuterPassiveSkillItem?.OnSkillBranchChanged();
		OuterPassiveSkillItem?.OnSkillBranchChanged();
		WeakBreakSkillItem?.OnSkillBranchChanged();
		if (InnerSkillAndOuterAttributeItemList != null)
		{
			RoleSkillInnerSkillAndOuterAttributeItem[] innerSkillAndOuterAttributeItemList = InnerSkillAndOuterAttributeItemList;
			for (int i = 0; i < innerSkillAndOuterAttributeItemList.Length; i++)
			{
				innerSkillAndOuterAttributeItemList[i].OnSkillBranchChanged();
			}
		}
	}

	public void SetEnableSwitchBranch(bool isEnable)
	{
		EnableSwitchBranch = isEnable;
	}

	public void RefreshAllShowTags()
	{
		foreach (RoleSkillTreeSkillItemBase skillNodeItem in InnerPassiveSkillAndOuterPassiveSkillItem.GetSkillNodeItems())
		{
			skillNodeItem?.RefreshShowTag();
		}
		RoleSkillInnerSkillAndOuterAttributeItem[] innerSkillAndOuterAttributeItemList = InnerSkillAndOuterAttributeItemList;
		for (int i = 0; i < innerSkillAndOuterAttributeItemList.Length; i++)
		{
			foreach (RoleSkillTreeSkillItemBase skillNodeItem2 in innerSkillAndOuterAttributeItemList[i].GetSkillNodeItems())
			{
				skillNodeItem2?.RefreshShowTag();
			}
		}
		OuterPassiveSkillItem?.RefreshShowTag();
		WeakBreakSkillItem?.RefreshShowTag();
	}

	public void SetSkillBranchVisible(ESkillBranchInvisibleReason reason, bool visible)
	{
		RoleSkillBranchItem?.SetSkillBranchVisible(reason, visible);
	}

	public void SetSkillBranchTipsVisible(bool visible)
	{
		RoleSkillBranchItem?.SetSkillBranchTipsVisible(visible);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "FirstDoubleTag")
		{
			UUIItem val = null;
			val = InnerPassiveSkillAndOuterPassiveSkillItem?.FindDoubleTagSkillTog();
			if (val == null)
			{
				RoleSkillInnerSkillAndOuterAttributeItem[] innerSkillAndOuterAttributeItemList = InnerSkillAndOuterAttributeItemList;
				for (int i = 0; i < innerSkillAndOuterAttributeItemList.Length; i++)
				{
					val = innerSkillAndOuterAttributeItemList[i].FindDoubleTagSkillTog();
					if (val != null)
					{
						break;
					}
				}
			}
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
