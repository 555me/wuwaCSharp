using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SwordControlGroundView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		BtnSkillNor,
		PnlIconList,
		PnlIconItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SwordControlGroundView _003C_003E4__this;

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
			SwordControlGroundView swordControlGroundView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					swordControlGroundView.GroundAttackButton = new SwordControlGroundAttackButton();
					UniTask val = swordControlGroundView.GroundAttackButton.CreateThenShowByActorAsync(((UActorComponent)swordControlGroundView.GetButton(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly int SwordUnlockStackTagId = GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.御剑剑意.解锁层数"];

	private const int SwordStackIconCount = 5;

	[StaticVariableRuleIgnore]
	private static readonly int SwordLockedTargetCountTagId = GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.御剑剑意.瞄准数量"];

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyList<EBattleUiChild> HideBattleUiChildernList = new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[5]
	{
		EBattleUiChild.Formation,
		EBattleUiChild.GamepadFormation,
		EBattleUiChild.SkillButton,
		EBattleUiChild.GamepadSkillButton,
		EBattleUiChild.RoleState
	});

	private BattleUiRoleData? RoleData;

	private ITagTask? SwordStackTagTask;

	private ITagTask? LockedTargetTagTask;

	private GenericLayout<GroundSwordStackItem, ESwordStackState>? SwordIconLayout;

	private SwordControlGroundAttackButton? GroundAttackButton;

	private int SwordUnlockCount = -1;

	private int LockedTargetCount = -1;

	private bool IsAttacking;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.Custom, HideBattleUiChildernList, bVisible: false);
	}

	protected override void OnAfterHide()
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.Custom, HideBattleUiChildernList, bVisible: true);
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		Func<GroundSwordStackItem> gridProxyCreateFunction = CreateSwordIconItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		SwordIconLayout = new GenericLayout<GroundSwordStackItem, ESwordStackState>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		RefreshRoleData();
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnBattleUiCurRoleDataChanged);
	}

	protected override void OnBeforeDestroy()
	{
		RemoveListenSwordStackTagCountChanged();
		RemoveListenLockedTargetTagChanged();
		EventSystem.Instance.Remove(EEventName.BattleUiCurRoleDataChanged, (Delegate)new Action<int, int>(OnBattleUiCurRoleDataChanged));
		GroundAttackButton?.Destroy();
		GroundAttackButton = null;
		RoleData = null;
		SwordIconLayout = null;
	}

	private void OnBattleUiCurRoleDataChanged(int newEntityId, int oldEntityId)
	{
		RefreshRoleData();
	}

	private void RefreshRoleData()
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (RoleData == curRoleData)
		{
			RefreshSwordStackCountUI(GetCurrentSwordUnlockStackCount(), GetCurrentLockedTargetCount(), isForced: true);
			RefreshAttackButtonUI(GetCurrentLockedTargetCount() > 0, isForced: true);
			return;
		}
		RemoveListenSwordStackTagCountChanged();
		RemoveListenLockedTargetTagChanged();
		RoleData = curRoleData;
		ListenForSwordStackTagCountChanged();
		ListenForLockedTargetTagChanged();
		RefreshSwordStackCountUI(GetCurrentSwordUnlockStackCount(), GetCurrentLockedTargetCount(), isForced: true);
		RefreshAttackButtonUI(GetCurrentLockedTargetCount() > 0, isForced: true);
	}

	private void ListenForSwordStackTagCountChanged()
	{
		BaseTagComponent baseTagComponent = RoleData?.GameplayTagComponent;
		if (baseTagComponent != null)
		{
			SwordStackTagTask = baseTagComponent.ListenForTagAnyCountChanged(SwordUnlockStackTagId, OnSwordStackTagCountChanged);
		}
	}

	private void RemoveListenSwordStackTagCountChanged()
	{
		SwordStackTagTask?.EndTask();
		SwordStackTagTask = null;
	}

	private void OnSwordStackTagCountChanged(int count, int tagId, int exactTagId, int oldCount)
	{
		RefreshSwordStackCountUI(count, GetCurrentLockedTargetCount());
	}

	private void ListenForLockedTargetTagChanged()
	{
		BaseTagComponent baseTagComponent = RoleData?.GameplayTagComponent;
		if (baseTagComponent != null)
		{
			LockedTargetTagTask = baseTagComponent.ListenForTagAnyCountChanged(SwordLockedTargetCountTagId, OnLockedTargetTagChanged);
		}
	}

	private void RemoveListenLockedTargetTagChanged()
	{
		LockedTargetTagTask?.EndTask();
		LockedTargetTagTask = null;
	}

	private void OnLockedTargetTagChanged(int count, int tagId, int exactTagId, int oldCount)
	{
		RefreshSwordStackCountUI(GetCurrentSwordUnlockStackCount(), count);
		RefreshAttackButtonUI(count > 0);
	}

	private int GetCurrentSwordUnlockStackCount()
	{
		return (RoleData?.GameplayTagComponent?.GetTagCount(SwordUnlockStackTagId)).GetValueOrDefault();
	}

	private int GetCurrentLockedTargetCount()
	{
		return (RoleData?.GameplayTagComponent?.GetTagCount(SwordLockedTargetCountTagId)).GetValueOrDefault();
	}

	private void RefreshSwordStackCountUI(int unlockStackCount, int lockedTargetCount, bool isForced = false)
	{
		int num = Math.Max(0, Math.Min(5, unlockStackCount));
		int num2 = Math.Max(0, Math.Min(num, lockedTargetCount));
		if (SwordUnlockCount == num && LockedTargetCount == num2 && !isForced)
		{
			return;
		}
		SwordUnlockCount = num;
		LockedTargetCount = num2;
		List<ESwordStackState> list = new List<ESwordStackState>();
		for (int i = 0; i < 5; i++)
		{
			if (i < num2)
			{
				list.Add(ESwordStackState.Aim);
			}
			else if (i < num)
			{
				list.Add(ESwordStackState.Normal);
			}
			else
			{
				list.Add(ESwordStackState.Lock);
			}
		}
		SwordIconLayout?.RefreshByData(list);
	}

	private void RefreshAttackButtonUI(bool isAttacking, bool isForced = false)
	{
		if (IsAttacking != isAttacking || isForced)
		{
			IsAttacking = isAttacking;
			GroundAttackButton?.SetInteractive(isAttacking);
		}
	}

	private GroundSwordStackItem CreateSwordIconItem()
	{
		return new GroundSwordStackItem();
	}
}
