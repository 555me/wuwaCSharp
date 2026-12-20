using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.KeySetting;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.Menu.KeySettingsView;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonKeySettingPanel : KeySettingPanelBase
{
	private static class EChildType
	{
		public const int LeftButton = 0;

		public const int RightButton = 1;

		public const int DeviceNameText = 2;

		public const int GamepadItem = 3;

		public const int KeyboardItem = 4;

		public const int GamepadKeySettingItem = 5;

		public const int PcKeySettingItem = 6;

		public const int TipsItem = 7;

		public const int TipsText = 8;

		public const int ResetButton = 9;

		public const int GamepadPanelItem = 10;

		public const int SwitcherItem = 11;

		public const int GamepadLogoItem = 12;

		public const int PsAndBackBoneButtonsItem = 13;

		public const int PsAndBackBoneResetButton = 14;

		public const int GamepadOperationButton = 15;

		public const int PsAndBackBoneGamepadOperationButton = 16;

		public const int ExclusiveTypeTabRootItem = 17;

		public const int MechaTitleItem = 18;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonKeySettingPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonKeySettingPanel commonKeySettingPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					commonKeySettingPanel.PsGamepadItem = new PsGamepadItem();
					commonKeySettingPanel.XboxGamepadItem = new XboxGamepadItem();
					commonKeySettingPanel.PcPanel = new CommonKeySettingRowsPanel();
					commonKeySettingPanel.GamepadPanel = new CommonKeySettingRowsPanel();
					List<UniTask> list = new List<UniTask>
					{
						commonKeySettingPanel.PsGamepadItem.CreateByResourceIdAsync("UiItem_HandleSetPs", commonKeySettingPanel.GetItem(10)),
						commonKeySettingPanel.XboxGamepadItem.CreateByResourceIdAsync("UiItem_HandleSetXBox", commonKeySettingPanel.GetItem(10)),
						commonKeySettingPanel.PcPanel.CreateByActorAsync(((UActorComponent)commonKeySettingPanel.GetItem(6)).GetOwner()),
						commonKeySettingPanel.GamepadPanel.CreateByActorAsync(((UActorComponent)commonKeySettingPanel.GetItem(5)).GetOwner())
					};
					commonKeySettingPanel.TipsSequencePlayer = new LevelSequencePlayer(commonKeySettingPanel.GetItem(7));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private GamepadItemBase? GamepadItem;

	private PsGamepadItem? PsGamepadItem;

	private XboxGamepadItem? XboxGamepadItem;

	private KeySettingRowData? HoverKeySettingRowData;

	private CommonKeySettingRowsPanel? PcPanel;

	private CommonKeySettingRowsPanel? GamepadPanel;

	private LevelSequencePlayer? TipsSequencePlayer;

	public CommonKeySettingPanel(EKeySettingExclusiveType exclusiveType = EKeySettingExclusiveType.None)
		: base(exclusiveType)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIButtonComponent)),
			(16, typeof(UUIButtonComponent)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnLeftButtonClicked)),
			(1, new Action(OnRightButtonClicked)),
			(9, new Action(OnResetButtonClicked)),
			(14, new Action(OnResetButtonClicked)),
			(15, new Action(OnGamepadOperationButtonClicked)),
			(16, new Action(OnGamepadOperationButtonClicked))
		};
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
		Refresh();
		RefreshEditKeyTips();
		InitializePlatformInfo();
		EventSystem.Instance.Add(EEventName.OnDeviceLangChange, (Action)OnDeviceLangChange);
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(18);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnDeviceLangChange, (Action)OnDeviceLangChange);
	}

	protected override void OnWaitKeySetting()
	{
	}

	protected override void OnBeforeBeginEditKey()
	{
		PcPanel?.StopScroll();
		GamepadPanel?.StopScroll();
	}

	protected override void OnBeginEditKey()
	{
		GamepadItem?.SetAllKeyDisable();
		RefreshEditKeyTips("EditKey_Text");
	}

	protected override void OnFinishEditKey()
	{
		RefreshEditKeyTips();
	}

	protected override void OnKeyChange(KeySettingRowData data, EInputControllerType type)
	{
	}

	protected override void OnKeySelected(KeySettingRowData? data)
	{
	}

	protected override void OnKeyHover(KeySettingRowData? data)
	{
		if (KeySettingViewModel.InputControllerType == EInputControllerType.Keyboard)
		{
			GamepadItem?.SetAllKeyDisable();
			return;
		}
		HoverKeySettingRowData = data;
		if (data == null)
		{
			GamepadItem?.SetAllKeyDisable();
			return;
		}
		List<string> displayKeyName = data.GetDisplayKeyName(KeySettingViewModel.InputControllerType);
		if (displayKeyName == null)
		{
			GamepadItem?.SetAllKeyDisable();
		}
		else
		{
			GamepadItem?.SetKeysEnable(displayKeyName.ToArray());
		}
	}

	protected override void OnKeyUnHover(KeySettingRowData? data)
	{
		if (KeySettingViewModel.InputControllerType == EInputControllerType.Keyboard)
		{
			GamepadItem?.SetAllKeyDisable();
		}
		else if (HoverKeySettingRowData == null)
		{
			GamepadItem?.SetAllKeyDisable();
		}
		else if (HoverKeySettingRowData.ConfigId == data?.ConfigId)
		{
			GamepadItem?.SetAllKeyDisable();
		}
	}

	private void Refresh()
	{
		RefreshDeviceSwitcher();
		RefreshKeySettingPanel();
		RefreshGamepadPanel();
	}

	private void RefreshDeviceSwitcher()
	{
		if (!KeySettingDefine.keySettingDeviceInfoRecord.TryGetValue(KeySettingViewModel.CurrentDeviceType, out IKeySettingDeviceInfo value))
		{
			return;
		}
		string nameTextId = value.NameTextId;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), nameTextId);
		if (KeySettingViewModel.CurrentDeviceType == EKeySettingDeviceType.Keyboard)
		{
			UUIButtonComponent? button = GetButton(0);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			UUIButtonComponent? button2 = GetButton(1);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(true);
			}
		}
		else
		{
			UUIButtonComponent? button3 = GetButton(0);
			if (button3 != null)
			{
				((UUISelectableComponent)button3).SetSelfInteractive(true);
			}
			UUIButtonComponent? button4 = GetButton(1);
			if (button4 != null)
			{
				((UUISelectableComponent)button4).SetSelfInteractive(false);
			}
		}
	}

	private void RefreshKeySettingPanel()
	{
		switch (KeySettingViewModel.InputControllerType)
		{
		case EInputControllerType.Keyboard:
			RefreshKeyBoardTab();
			break;
		case EInputControllerType.Gamepad:
			RefreshGamepadTab();
			break;
		}
	}

	private void RefreshGamepadPanel()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (KeySettingViewModel.InputControllerType == EInputControllerType.Gamepad)
		{
			EInputControllerType lastGamepadEnum = InputKeyUtils.GetLastGamepadEnum();
			if (Info.Instance.CheckIsPsGamepad(lastGamepadEnum))
			{
				GamepadItem = PsGamepadItem;
				PsGamepadItem?.SetActive(visibility: true);
				XboxGamepadItem?.SetActive(visibility: false);
			}
			else
			{
				GamepadItem = XboxGamepadItem;
				XboxGamepadItem?.SetActive(visibility: true);
				PsGamepadItem?.SetActive(visibility: false);
			}
		}
		else
		{
			GamepadItem = null;
			PsGamepadItem?.SetActive(visibility: false);
			XboxGamepadItem?.SetActive(visibility: false);
		}
	}

	private void RefreshKeyBoardTab()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		PcPanel?.Refresh(KeySettingViewModel.GetKeySettingDataList(), KeySettingViewModel.InputControllerType);
		PcPanel?.SetActive(visibility: true);
		GamepadPanel?.SetActive(visibility: false);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(true);
			}
		}
		UUIButtonComponent? button2 = GetButton(15);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
		UUIButtonComponent? button3 = GetButton(16);
		if (button3 != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)button3).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(false);
			}
		}
		UUIItem? item3 = GetItem(13);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
	}

	private void RefreshGamepadTab()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		GamepadPanel?.Refresh(KeySettingViewModel.GetKeySettingDataList(), KeySettingViewModel.InputControllerType);
		GamepadPanel?.SetActive(visibility: true);
		PcPanel?.SetActive(visibility: false);
		bool flag = Info.Instance.IsHomeConsolePlatform();
		EInputControllerType lastGamepadEnum = InputKeyUtils.GetLastGamepadEnum();
		bool flag2 = Info.Instance.CheckIsBackBoneGamepad(lastGamepadEnum);
		bool flag3 = flag | flag2;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!flag3);
			}
		}
		UUIButtonComponent? button2 = GetButton(15);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
		UUIButtonComponent? button3 = GetButton(16);
		if (button3 != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)button3).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(false);
			}
		}
		UUIItem? item3 = GetItem(13);
		if (item3 != null)
		{
			item3.SetUIActive(flag3);
		}
	}

	private void RefreshEditKeyTips(string? textId = null)
	{
		if (StringUtils.IsEmpty(textId))
		{
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(11);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			TipsSequencePlayer.StopCurrentSequence();
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(8), textId);
		UUIItem? item3 = GetItem(7);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		UUIItem? item4 = GetItem(11);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		TipsSequencePlayer.PlayLevelSequenceByName("Start".ToString());
	}

	private void InitializePlatformInfo()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Info.Instance.IsHomeConsolePlatform();
		bool flag2 = Info.Instance.IsMobileInputModel() && Info.Instance.IsInGamepad();
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!flag && !flag2);
			}
		}
		UUIButtonComponent? button2 = GetButton(1);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(!flag && !flag2);
			}
		}
		EInputControllerType lastGamepadEnum = InputKeyUtils.GetLastGamepadEnum();
		bool flag3 = Info.Instance.IsInGamepad() && Info.Instance.CheckIsBackBoneGamepad(lastGamepadEnum);
		bool flag4 = flag | flag3;
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(!flag4);
		}
	}

	private void OnLeftButtonClicked()
	{
		if (KeySettingViewModel.InputControllerType == EInputControllerType.Keyboard)
		{
			KeySettingViewModel.InputControllerType = EInputControllerType.Gamepad;
		}
		else if (KeySettingViewModel.InputControllerType == EInputControllerType.Gamepad)
		{
			KeySettingViewModel.InputControllerType = EInputControllerType.Keyboard;
		}
		Refresh();
		EventSystem.Instance.Emit(EEventName.FinishGuideStepByEvent, "MenuView");
	}

	private void OnRightButtonClicked()
	{
		if (KeySettingViewModel.InputControllerType == EInputControllerType.Keyboard)
		{
			KeySettingViewModel.InputControllerType = EInputControllerType.Gamepad;
		}
		else if (KeySettingViewModel.InputControllerType == EInputControllerType.Gamepad)
		{
			KeySettingViewModel.InputControllerType = EInputControllerType.Keyboard;
		}
		Refresh();
		EventSystem.Instance.Emit(EEventName.FinishGuideStepByEvent, "MenuView");
	}

	private void OnResetButtonClicked()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ResetAllInput);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			KeySettingViewModel.ResetSettings();
			InputSettingsController.Instance.InputSettingUpdateRequest();
			Refresh();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnGamepadOperationButtonClicked()
	{
		UiManager.Instance.OpenView(EUiViewName.OperationPreferencesView);
	}

	private void OnDeviceLangChange()
	{
		if (KeySettingViewModel.CurrentDeviceType == EKeySettingDeviceType.Keyboard)
		{
			if (KeySettingViewModel.IsEditing)
			{
				KeySettingViewModel.ExternalFinishEditKey();
			}
			Refresh();
		}
	}
}
