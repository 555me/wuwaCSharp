using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabMachineCaptionPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabMachineCaptionPanel _003C_003E4__this;

		private CommonCurrencyItem _003CcurrencyItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabMachineCaptionPanel dollGrabMachineCaptionPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				if (!DollGrabMachineController.Instance.IsEndlessMode)
				{
					_003CcurrencyItem_003E5__2 = new CommonCurrencyItem();
					UniTask val2 = _003CcurrencyItem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_Cost", dollGrabMachineCaptionPanel.GetItem(4));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
				val.GetResult();
				_003CcurrencyItem_003E5__2.RefreshTemp(2);
				_003CcurrencyItem_003E5__2.SetButtonActive(bActive: false);
				_003CcurrencyItem_003E5__2 = null;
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

	private UUIButtonComponent? BtnHelpInfo;

	private UUIButtonComponent? BtnBack;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnBackButtonClick));
		num++;
		span2[num] = (2, new Action(OnHelpInfoButtonClick));
		BtnBindInfo = list2;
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

	protected override void OnBeforeCreate()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		BtnBack = GetButton(3);
		BtnHelpInfo = GetButton(2);
		UUIButtonComponent? btnBack = BtnBack;
		if (btnBack != null)
		{
			((UUISelectableComponent)btnBack).SetSelfInteractive(true);
		}
		UUIButtonComponent? btnHelpInfo = BtnHelpInfo;
		if (btnHelpInfo != null)
		{
			((UUISelectableComponent)btnHelpInfo).SetSelfInteractive(true);
		}
		EventSystem.Instance.Add<EDollGrabMachineEndReason>(EEventName.OnDollGrabMachineEnd, OnDollGrabMachineEnd);
		EventSystem.Instance.Add(EEventName.OnDollGrabMachineRestart, (Action)OnDollGrabMachineRestart);
		EventSystem.Instance.Add<Action>(EEventName.OnDollGrabMachineStartCoolDown, OnDollGrabMachineStartCoolDown);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<EDollGrabMachineEndReason>(EEventName.OnDollGrabMachineEnd, OnDollGrabMachineEnd);
		EventSystem.Instance.Remove(EEventName.OnDollGrabMachineRestart, (Action)OnDollGrabMachineRestart);
		EventSystem.Instance.Remove<Action>(EEventName.OnDollGrabMachineStartCoolDown, OnDollGrabMachineStartCoolDown);
		if (EventSystem.Instance.Has(EEventName.OnDollGrabMachineEndCoolDown, OnDollGrabMachineEndCoolDown))
		{
			EventSystem.Instance.Remove(EEventName.OnDollGrabMachineEndCoolDown, (Action)OnDollGrabMachineEndCoolDown);
		}
	}

	private void OnBackButtonClick()
	{
		DollGrabMachineController.Instance.PauseDollGrabMachine();
	}

	private void OnHelpInfoButtonClick()
	{
		DollGrabMachineController.Instance.PauseDollGrabMachine(isHelp: true);
	}

	private void RefreashButton(bool toggle)
	{
		UUIButtonComponent? btnBack = BtnBack;
		if (btnBack != null)
		{
			((UUISelectableComponent)btnBack).SetSelfInteractive(toggle);
		}
		UUIButtonComponent? btnHelpInfo = BtnHelpInfo;
		if (btnHelpInfo != null)
		{
			((UUISelectableComponent)btnHelpInfo).SetSelfInteractive(toggle);
		}
	}

	private void OnDollGrabMachineEnd(EDollGrabMachineEndReason endReason)
	{
		RefreashButton(toggle: false);
	}

	private void OnDollGrabMachineRestart()
	{
		RefreashButton(toggle: true);
		if (!DollGrabMachineController.Instance.IsEndlessMode)
		{
			GetItem(4).SetUIActive(true);
		}
	}

	private void OnDollGrabMachineStartCoolDown(Action? callback)
	{
		RefreashButton(toggle: false);
		EventSystem.Instance.Once(EEventName.OnDollGrabMachineEndCoolDown, OnDollGrabMachineEndCoolDown);
		if (!DollGrabMachineController.Instance.IsEndlessMode)
		{
			GetItem(4).SetUIActive(false);
		}
	}

	private void OnDollGrabMachineEndCoolDown()
	{
		RefreashButton(toggle: true);
	}
}
