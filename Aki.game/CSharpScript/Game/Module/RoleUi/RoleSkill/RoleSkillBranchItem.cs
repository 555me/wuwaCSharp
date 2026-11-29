using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleSkill;

public class RoleSkillBranchItem : UiPanelBase
{
	private enum EComponent
	{
		BranchToggle,
		StateSprite,
		BranchHelpButton,
		BranchTipsSlot,
		BranchLeftTagSprite,
		BranchRightTagSprite,
		CloseTipsButton,
		BranchLeftItem,
		BranchRightItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBranchTipsItem_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillBranchItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillBranchItem roleSkillBranchItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleSkillBranchItem.RoleSkillBranchTipsItem = new RoleSkillBranchTipsItem();
					UniTask val = roleSkillBranchItem.RoleSkillBranchTipsItem.CreateByResourceIdAsync("UiItem_RoleTagTip", roleSkillBranchItem.GetItem(3));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBranchTipsItem_003Ed__7>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillBranchItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillBranchItem roleSkillBranchItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roleSkillBranchItem.InitBranchTipsItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				roleSkillBranchItem.GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)roleSkillBranchItem.CanExecuteChange);
				((ULGUIBehaviour)roleSkillBranchItem.GetButton(6)).RootUIComp.Get().SetUIActive(false);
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

	private bool EnableSwitchBranch;

	private RoleSkillBranchTipsItem? RoleSkillBranchTipsItem;

	private HashSet<ESkillBranchInvisibleReason> InvisibleSet = new HashSet<ESkillBranchInvisibleReason>();

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnBranchToggleClick));
		num++;
		span2[num] = (2, new Action(OnBranchHelpButtonClick));
		num++;
		span2[num] = (6, new Action(OnCloseTipsButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBranchTipsItem_003Ed__7))]
	private UniTask InitBranchTipsItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBranchTipsItem_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBranchTipsItem_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool SetSkillBranchVisible(ESkillBranchInvisibleReason reason, bool visible)
	{
		if (visible)
		{
			InvisibleSet.Remove(reason);
		}
		else
		{
			InvisibleSet.Add(reason);
		}
		bool flag = CanShowSkillBranch();
		GetRootItem().SetUIActive(flag);
		return flag;
	}

	public void SetSkillBranchTipsVisible(bool visible)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		RoleSkillBranchTipsItem.SetTipsVisible(visible);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(visible);
	}

	private bool CanShowSkillBranch()
	{
		return InvisibleSet.Count == 0;
	}

	public void Refresh(int roleId, bool enableSwitchBranch)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		RoleId = roleId;
		EnableSwitchBranch = enableSwitchBranch;
		bool visible = RoleModel.Instance.IsRoleHasBranch(RoleId);
		if (SetSkillBranchVisible(ESkillBranchInvisibleReason.NotHaveSkillBranch, visible))
		{
			((UUIItem)GetSprite(1)).SetUIActive(!EnableSwitchBranch);
			int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(RoleId, 0);
			Nullable skillBranchConfigById = RoleConfig.Instance.GetSkillBranchConfigById(roleBranchIdByIndex);
			SkillBranch value = skillBranchConfigById.Value;
			SetSpriteByPath(value.Icon, GetSprite(4), setSize: false);
			int roleBranchIdByIndex2 = RoleModel.Instance.GetRoleBranchIdByIndex(RoleId, 1);
			Nullable skillBranchConfigById2 = RoleConfig.Instance.GetSkillBranchConfigById(roleBranchIdByIndex2);
			value = skillBranchConfigById2.Value;
			SetSpriteByPath(value.Icon, GetSprite(5), setSize: false);
			GetItem(7).SetUIActive(EnableSwitchBranch);
			GetItem(8).SetUIActive(EnableSwitchBranch);
			EToggleState val = (EToggleState)(RoleModel.Instance.GetRoleCurrentBranchIndex(RoleId) != 0);
			EToggleState val2 = (EToggleState)((!EnableSwitchBranch) ? 2 : ((int)val));
			GetExtendToggle(0).SetToggleStateForce(val2, false, false, false);
			if (RoleModel.Instance.IsRoleOwned(RoleId))
			{
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "OnShowOwnedRoleSkillBranch");
			}
		}
	}

	private void OnBranchToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		int index = (((int)state > 0) ? 1 : 0);
		int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(RoleId, index);
		int roleCurrentBranchId = RoleModel.Instance.GetRoleCurrentBranchId(RoleId);
		if (roleBranchIdByIndex != roleCurrentBranchId)
		{
			RoleController.Instance.RequestRoleSkillBranchModify(RoleId, roleBranchIdByIndex);
		}
	}

	private void OnBranchHelpButtonClick()
	{
		if (RoleSkillBranchTipsItem.IsTipsVisible)
		{
			RoleSkillBranchTipsItem.SetTipsVisible(isVisible: false);
			return;
		}
		RoleSkillBranchTipsItem.RefreshView(RoleId, EnableSwitchBranch);
		SetSkillBranchTipsVisible(visible: true);
	}

	private bool CanExecuteChange()
	{
		if (RoleModel.Instance.CheckCanSwitchRoleBranch(showTips: true))
		{
			return RoleModel.Instance.IsRoleHasBranch(RoleId);
		}
		return false;
	}

	private void OnCloseTipsButtonClick()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		RoleSkillBranchTipsItem.SetTipsVisible(isVisible: false);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(false);
	}
}
