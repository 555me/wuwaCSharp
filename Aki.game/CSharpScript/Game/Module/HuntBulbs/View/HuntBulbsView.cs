using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.HuntBulbs.View;

public class HuntBulbsView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	protected class HuntBulbsJoystick : Joystick
	{
		public override void SetVisible(EBattleUiVisibleReason visibleReason, bool bVisible)
		{
			JoystickVisible = bVisible;
			RefreshContextAreaVisible(JoystickVisible);
		}

		protected override void UpdateJoystickVisible()
		{
			RefreshContextAreaVisible(JoystickVisible);
		}

		protected override void SetNormalInputAxis(Vector targetVector)
		{
			TempVector2D.X = targetVector.X / 200.0;
			TempVector2D.Y = targetVector.Y / 200.0;
			if (TempVector2D.SizeSquared() > 1.0)
			{
				TempVector2D.Normalize(9.99999993922529E-09);
			}
			double x = TempVector2D.X;
			double y = TempVector2D.Y;
			if (Math.Max(Math.Abs(x), Math.Abs(y)) > (double)WalkRunRate)
			{
				OnRun();
			}
			else
			{
				OnWalk();
			}
			InputController.Instance.InputAxis(EInputAxis.MoveRight, (float)x);
		}
	}

	private enum EChildType
	{
		SkillButton,
		JoyStick
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HuntBulbsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HuntBulbsView huntBulbsView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val3;
				if (num != 0)
				{
					if (num != 1)
					{
						if (Info.Instance.IsInTouch())
						{
							UUIDraggableComponent? draggable = huntBulbsView.GetDraggable(1);
							AActor val = ((draggable != null) ? ((UActorComponent)draggable).GetOwner() : null);
							if (val != null)
							{
								huntBulbsView.JoystickItem = new HuntBulbsJoystick();
								val2 = huntBulbsView.JoystickItem.NewByRootActorAsync(val, huntBulbsView.RootItem);
								val3 = val2.GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val3, ref this);
									return;
								}
								goto IL_00b6;
							}
						}
						goto IL_00d4;
					}
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015f;
				}
				val3 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00b6;
				IL_015f:
				val3.GetResult();
				huntBulbsView.RefreshSkillItem();
				goto end_IL_000e;
				IL_00d4:
				UUIButtonComponent? button = huntBulbsView.GetButton(0);
				AActor val4 = ((button != null) ? ((UActorComponent)button).GetOwner() : null);
				if (val4 != null)
				{
					huntBulbsView.SkillItem = new BattleSkillItem();
					val2 = huntBulbsView.SkillItem.NewByRootActorAsync(val4, 0);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val3, ref this);
						return;
					}
					goto IL_015f;
				}
				goto end_IL_000e;
				IL_00b6:
				val3.GetResult();
				huntBulbsView.JoystickItem.SetEnable(bEnable: true);
				huntBulbsView.JoystickItem.ShowBattleVisibleChildView();
				goto IL_00d4;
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

	private static readonly int MAX_OFFSET_X = 40;

	private BattleSkillItem? SkillItem;

	private HuntBulbsJoystick? JoystickItem;

	private readonly string[] ActionNameList = new string[1] { "跳跃" };

	protected List<ULGUIPointerEventData> EventDataList = new List<ULGUIPointerEventData>();

	private static readonly IReadOnlyList<EBattleUiChild> HideBattleUiChildrenList = new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[6]
	{
		EBattleUiChild.Formation,
		EBattleUiChild.GamepadFormation,
		EBattleUiChild.SkillButton,
		EBattleUiChild.GamepadSkillButton,
		EBattleUiChild.RoleState,
		EBattleUiChild.Joystick
	});

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		if (Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((1, typeof(UUIDraggableComponent)));
		}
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
	}

	protected override void OnAfterCreateImplement()
	{
		base.OnAfterCreateImplement();
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.Custom, HideBattleUiChildrenList, bVisible: false);
	}

	protected override void OnBeforeDestroyImplement()
	{
		base.OnBeforeDestroyImplement();
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.Custom, HideBattleUiChildrenList, bVisible: true);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<ESkillButtonRefreshReason>(EEventName.OnSkillButtonDataRefresh, OnSkillButtonDataRefresh);
		EventSystem.Instance.Add(EEventName.OnSkillButtonDataClear, (Action)OnSkillButtonDataClear);
		EventSystem.Instance.Add(EEventName.OnSkillButtonIndexRefresh, (Action)OnSkillButtonIndexRefresh);
		EventSystem.Instance.Add<ESkillButtonType, int>(EEventName.OnSkillButtonEnableRefresh, OnSkillButtonEnableRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonVisibleRefresh, OnSkillButtonVisibleRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonDynamicEffectRefresh, OnSkillButtonDynamicEffectRefresh);
		EventSystem.Instance.Add<ESkillButtonType, int, int>(EEventName.OnSkillButtonCustomRefresh, OnSkillButtonCustomRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonSkillIdRefresh, OnSkillButtonSkillIdRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonAttributeRefresh, OnSkillButtonAttributeRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonIconPathRefresh, OnSkillButtonIconPathRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonCdRefresh, OnSkillButtonCdRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonLongPressRefresh, OnSkillButtonLongPressRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonExtraEffectRefresh, OnSkillButtonExtraEffectRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonSlideControlRefresh, OnSkillButtonSlideControlRefresh);
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.BindActions(ActionNameList, OnInputAction);
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDataRefresh, (Delegate)new Action<ESkillButtonRefreshReason>(OnSkillButtonDataRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDataClear, (Action)OnSkillButtonDataClear);
		EventSystem.Instance.Remove(EEventName.OnSkillButtonIndexRefresh, (Action)OnSkillButtonIndexRefresh);
		EventSystem.Instance.Remove(EEventName.OnSkillButtonEnableRefresh, (Delegate)new Action<ESkillButtonType, int>(OnSkillButtonEnableRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonVisibleRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonVisibleRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDynamicEffectRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonDynamicEffectRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCustomRefresh, (Delegate)new Action<ESkillButtonType, int, int>(OnSkillButtonCustomRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonSkillIdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonSkillIdRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonAttributeRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonAttributeRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonIconPathRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonIconPathRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonCdRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonLongPressRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonLongPressRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonExtraEffectRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonExtraEffectRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonSlideControlRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonSlideControlRefresh));
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.UnBindActions(ActionNameList, OnInputAction);
		}
	}

	protected override void OnAfterShow()
	{
		JoystickItem?.ShowBattleVisibleChildView();
		SkillItem?.RefreshEnable(bForce: true);
		SkillItem?.RefreshSkillCoolDownOnShow();
	}

	protected override void OnBeforeHide()
	{
		SkillItem?.TryReleaseButton();
	}

	protected override void OnBeforeDestroy()
	{
		JoystickItem?.Destroy();
		JoystickItem = null;
		SkillItem?.Destroy();
		SkillItem = null;
		EventDataList.Clear();
	}

	protected override void OnTick(float delta)
	{
		JoystickItem?.Tick(delta);
		SkillItem?.Tick(delta);
	}

	private void RefreshSkillItem()
	{
		SkillButtonData skillButtonDataByButton = SkillButtonUiModel.Instance.GetSkillButtonDataByButton(ESkillButtonType.跳跃);
		if (skillButtonDataByButton == null || skillButtonDataByButton.GetSkillId() == 0)
		{
			SkillItem?.Deactivate();
		}
		else
		{
			SkillItem?.Refresh(skillButtonDataByButton);
		}
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (actionType == InputDistributeDefine.EActionType.Press && actionName == "跳跃")
		{
			SkillItem?.OnInputAction();
		}
	}

	private static bool IsJumpButton(ESkillButtonType buttonType)
	{
		return buttonType == ESkillButtonType.跳跃;
	}

	private void OnSkillButtonDataRefresh(ESkillButtonRefreshReason refreshReason)
	{
		RefreshSkillItem();
	}

	private void OnSkillButtonDataClear()
	{
		SkillItem?.Deactivate();
	}

	private void OnSkillButtonIndexRefresh()
	{
		RefreshSkillItem();
	}

	private void OnSkillButtonEnableRefresh(ESkillButtonType buttonType, int extendCoolDown)
	{
		if (IsJumpButton(buttonType) && SkillItem?.GetSkillButtonData() != null)
		{
			SkillItem.RefreshEnable();
		}
	}

	private void OnSkillButtonVisibleRefresh(ESkillButtonType buttonType)
	{
		if (IsJumpButton(buttonType) && SkillItem?.GetSkillButtonData() != null)
		{
			SkillItem.RefreshVisible();
			SkillItem.RefreshKey();
		}
	}

	private void OnSkillButtonDynamicEffectRefresh(ESkillButtonType buttonType)
	{
		if (IsJumpButton(buttonType) && SkillItem?.GetSkillButtonData() != null)
		{
			SkillItem.RefreshDynamicEffect();
		}
	}

	private void OnSkillButtonCustomRefresh(ESkillButtonType buttonType, int from, int param)
	{
		if (IsJumpButton(buttonType) && SkillItem?.GetSkillButtonData() != null)
		{
			SkillItem.RefreshCustomHdData(from, param);
		}
	}

	private void OnSkillButtonSkillIdRefresh(ESkillButtonType buttonType)
	{
		if (IsJumpButton(buttonType))
		{
			RefreshSkillItem();
		}
	}

	private void OnSkillButtonAttributeRefresh(ESkillButtonType buttonType)
	{
		if (IsJumpButton(buttonType))
		{
			SkillItem?.RefreshAttribute();
		}
	}

	private void OnSkillButtonIconPathRefresh(ESkillButtonType buttonType)
	{
		if (IsJumpButton(buttonType))
		{
			SkillItem?.RefreshSkillIcon();
			SkillItem?.RefreshSkillName();
		}
	}

	private void OnSkillButtonCdRefresh(ESkillButtonType buttonType)
	{
		if (IsJumpButton(buttonType))
		{
			SkillItem?.RefreshSkillCoolDown();
		}
	}

	private void OnSkillButtonLongPressRefresh(ESkillButtonType buttonType)
	{
		if (IsJumpButton(buttonType))
		{
			SkillItem?.RefreshSkillButtonLongPress();
			SkillItem?.RefreshConfigLongPress();
		}
	}

	private void OnSkillButtonExtraEffectRefresh(ESkillButtonType buttonType)
	{
		if (IsJumpButton(buttonType))
		{
			SkillItem?.RefreshExtraEffect();
		}
	}

	private void OnSkillButtonSlideControlRefresh(ESkillButtonType buttonType)
	{
		if (IsJumpButton(buttonType))
		{
			SkillItem?.RefreshSlideControl();
		}
	}
}
