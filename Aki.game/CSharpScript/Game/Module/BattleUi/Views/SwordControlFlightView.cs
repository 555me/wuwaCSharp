using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SwordControlFlightView : UiViewBase
{
	private enum EChildType
	{
		BtnLeft,
		BtnRight,
		BtnSkillNor
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SwordControlFlightView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SwordControlFlightView swordControlFlightView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					swordControlFlightView.BtnLeftButton = new SwordControlFlightDirectionButton();
					val2 = swordControlFlightView.BtnLeftButton.CreateThenShowByActorAsync(((UActorComponent)swordControlFlightView.GetButton(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0095;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0111;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0111:
					val.GetResult();
					swordControlFlightView.FlightAttackButton = new SwordControlGroundAttackButton();
					val2 = swordControlFlightView.FlightAttackButton.CreateThenShowByActorAsync(((UActorComponent)swordControlFlightView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_0095:
					val.GetResult();
					swordControlFlightView.BtnRightButton = new SwordControlFlightDirectionButton();
					val2 = swordControlFlightView.BtnRightButton.CreateThenShowByActorAsync(((UActorComponent)swordControlFlightView.GetButton(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0111;
				}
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

	private static readonly int HideAttackBtnTagId = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏普攻按键"];

	private static readonly IReadOnlyList<EBattleUiChild> HideBattleUiChildernList = new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[3]
	{
		EBattleUiChild.SkillButton,
		EBattleUiChild.GamepadSkillButton,
		EBattleUiChild.Joystick
	});

	private SwordControlFlightDirectionButton? BtnLeftButton;

	private SwordControlFlightDirectionButton? BtnRightButton;

	private SwordControlGroundAttackButton? FlightAttackButton;

	private BattleUiRoleData? RoleData;

	private ITagTask? HideSkillNorTagTask;

	public SwordControlFlightView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		BtnLeftButton.OnPressCallback = UpdateMoveRightAxis;
		BtnLeftButton.OnReleaseCallback = UpdateMoveRightAxis;
		BtnRightButton.OnPressCallback = UpdateMoveRightAxis;
		BtnRightButton.OnReleaseCallback = UpdateMoveRightAxis;
		FlightAttackButton?.SetInteractive(interactive: true);
		RefreshRoleData();
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnBattleUiCurRoleDataChanged);
	}

	protected override void OnBeforeDestroy()
	{
		BtnLeftButton?.Destroy();
		BtnLeftButton = null;
		BtnRightButton?.Destroy();
		BtnRightButton = null;
		FlightAttackButton?.Destroy();
		FlightAttackButton = null;
		RemoveListenHideAttackBtnTagChanged();
		EventSystem.Instance.Remove(EEventName.BattleUiCurRoleDataChanged, (Delegate)new Action<int, int>(OnBattleUiCurRoleDataChanged));
		RoleData = null;
	}

	protected override void OnBeforeShow()
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.Custom, HideBattleUiChildernList, bVisible: false);
	}

	protected override void OnAfterHide()
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.Custom, HideBattleUiChildernList, bVisible: true);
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
			RefreshAttackBtnVisible();
			return;
		}
		RemoveListenHideAttackBtnTagChanged();
		RoleData = curRoleData;
		ListenForHideAttackBtnTagChanged();
		RefreshAttackBtnVisible();
	}

	private void ListenForHideAttackBtnTagChanged()
	{
		BaseTagComponent baseTagComponent = RoleData?.GameplayTagComponent;
		if (baseTagComponent != null)
		{
			HideSkillNorTagTask = baseTagComponent.ListenForTagAddOrRemove(HideAttackBtnTagId, OnHideAttackBtnTagChanged);
		}
	}

	private void RemoveListenHideAttackBtnTagChanged()
	{
		HideSkillNorTagTask?.EndTask();
		HideSkillNorTagTask = null;
	}

	private void OnHideAttackBtnTagChanged(int tagId, bool tagExists)
	{
		SetAttackBtnVisible(!tagExists);
	}

	private void RefreshAttackBtnVisible()
	{
		bool valueOrDefault = RoleData?.GameplayTagComponent?.HasTag(HideAttackBtnTagId) == true;
		SetAttackBtnVisible(!valueOrDefault);
	}

	private void SetAttackBtnVisible(bool visible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	private void UpdateMoveRightAxis()
	{
		bool flag = BtnLeftButton?.IsPressed ?? false;
		bool flag2 = BtnRightButton?.IsPressed ?? false;
		float value = 0f;
		if (flag && !flag2)
		{
			value = -1f;
		}
		else if (flag2 && !flag)
		{
			value = 1f;
		}
		InputController.Instance.InputAxis(EInputAxis.MoveRight, value, autoClear: false);
	}
}
