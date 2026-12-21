using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.KeySetting;
using CSharpScript.Game.NewWorld.Character.Role.Mecha.Utils;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class PcAndGamepadKeySettingPanel : UiPanelBase
{
	public class EChildType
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

		public const int ExclusiveTypeToggleGroup = 17;

		public const int MechaTitleItem = 18;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateExclusiveTypeTabs_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PcAndGamepadKeySettingPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PcAndGamepadKeySettingPanel pcAndGamepadKeySettingPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					pcAndGamepadKeySettingPanel.ExclusiveTypeTabComponent = new TabComponent<KeySettingExclusiveTypeTabItem>(pcAndGamepadKeySettingPanel.GetItem(17), pcAndGamepadKeySettingPanel.CreateExclusiveTypeTab, pcAndGamepadKeySettingPanel.OnClickExclusiveTypeTab, null);
					List<CommonTabItemData> array = pcAndGamepadKeySettingPanel.LoadExclusiveTypeTabData();
					list.Add(pcAndGamepadKeySettingPanel.ExclusiveTypeTabComponent.RefreshTabItemAsync(array));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateExclusiveTypeTabs_003Ed__32>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PcAndGamepadKeySettingPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PcAndGamepadKeySettingPanel pcAndGamepadKeySettingPanel = _003C_003E4__this;
			try
			{
				Awaiter val8;
				if (num != 0)
				{
					pcAndGamepadKeySettingPanel.PcKeySettingPanel = new KeySettingPanel();
					pcAndGamepadKeySettingPanel.PcKeySettingPanel.BindOnWaitInput(pcAndGamepadKeySettingPanel.OnWaitPcKeyInput);
					pcAndGamepadKeySettingPanel.PcKeySettingPanel.BindOnHover(pcAndGamepadKeySettingPanel.OnKeySettingRowHover);
					pcAndGamepadKeySettingPanel.PcKeySettingPanel.BindOnUnHover(pcAndGamepadKeySettingPanel.OnKeySettingRowUnHover);
					UniTask val = pcAndGamepadKeySettingPanel.PcKeySettingPanel.CreateByActorAsync(((UActorComponent)pcAndGamepadKeySettingPanel.GetItem(6)).GetOwner());
					pcAndGamepadKeySettingPanel.GamepadKeySettingPanel = new KeySettingPanel();
					pcAndGamepadKeySettingPanel.GamepadKeySettingPanel.BindOnWaitInput(pcAndGamepadKeySettingPanel.OnWaitGamepadKeyInput);
					pcAndGamepadKeySettingPanel.GamepadKeySettingPanel.BindOnHover(pcAndGamepadKeySettingPanel.OnKeySettingRowHover);
					pcAndGamepadKeySettingPanel.GamepadKeySettingPanel.BindOnUnHover(pcAndGamepadKeySettingPanel.OnKeySettingRowUnHover);
					UniTask val2 = pcAndGamepadKeySettingPanel.GamepadKeySettingPanel.CreateByActorAsync(((UActorComponent)pcAndGamepadKeySettingPanel.GetItem(5)).GetOwner());
					pcAndGamepadKeySettingPanel.XboxGamepadItem = new XboxGamepadItem();
					UniTask val3 = pcAndGamepadKeySettingPanel.XboxGamepadItem.CreateByResourceIdAsync("UiItem_HandleSetXBox", pcAndGamepadKeySettingPanel.GetItem(10));
					pcAndGamepadKeySettingPanel.PsGamepadItem = new PsGamepadItem();
					UniTask val4 = pcAndGamepadKeySettingPanel.PsGamepadItem.CreateByResourceIdAsync("UiItem_HandleSetPs", pcAndGamepadKeySettingPanel.GetItem(10));
					pcAndGamepadKeySettingPanel.TipsSequencePlayer = new LevelSequencePlayer(pcAndGamepadKeySettingPanel.GetItem(7));
					pcAndGamepadKeySettingPanel.ResetButton = new KeySettingPanelResetButton();
					UniTask val5 = pcAndGamepadKeySettingPanel.ResetButton.CreateByActorAsync(((UActorComponent)pcAndGamepadKeySettingPanel.GetButton(9)).GetOwner());
					UniTask val6 = pcAndGamepadKeySettingPanel.CreateExclusiveTypeTabs();
					UniTask val7 = UniTask.WhenAll(new UniTask[6] { val, val2, val3, val4, val5, val6 });
					val8 = val7.GetAwaiter();
					if (!val8.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val8;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val8, ref this);
						return;
					}
				}
				else
				{
					val8 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val8.GetResult();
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

	private KeySettingPanel? PcKeySettingPanel;

	private KeySettingPanel? GamepadKeySettingPanel;

	private readonly List<List<List<List<KeySettingRowData>>>> KeySettingRowDataListMap = new List<List<List<List<KeySettingRowData>>>>();

	private readonly Dictionary<int, KeySettingRowData> KeySettingRowDataMap = new Dictionary<int, KeySettingRowData>();

	private readonly Dictionary<int, KeySettingRowData> HiddenKeySettingRowDataMap = new Dictionary<int, KeySettingRowData>();

	private readonly HashSet<int> SubKeySettingIds = new HashSet<int>();

	private EInputControllerType InputControllerType;

	private KeySettingRowData? WaitKeySettingRowData;

	private TimerHandle? EditKeyTimerHandle;

	private readonly Dictionary<EKeySettingDeviceType, IKeySettingDeviceInfo> KeySettingDeviceInfoMap = new Dictionary<EKeySettingDeviceType, IKeySettingDeviceInfo>();

	private EKeySettingDeviceType CurrentDeviceType;

	private readonly List<string> EditKeyNameList = new List<string>();

	private XboxGamepadItem? XboxGamepadItem;

	private PsGamepadItem? PsGamepadItem;

	public GamepadItemBase? GamepadItem;

	private KeySettingRowData? HoverKeySettingRowData;

	private LevelSequencePlayer? TipsSequencePlayer;

	private TabComponent<KeySettingExclusiveTypeTabItem>? ExclusiveTypeTabComponent;

	private EKeySettingExclusiveType CurrentExclusiveType;

	private int CurrentExclusiveTypeTabIndex;

	private KeySettingPanelResetButton? ResetButton;

	private readonly List<EKeySettingRowDataHiddenType> KeySettingRowDataHiddenTypeList = new List<EKeySettingRowDataHiddenType>
	{
		EKeySettingRowDataHiddenType.Normal,
		EKeySettingRowDataHiddenType.Hidden
	};

	private readonly List<EInputControllerType> KeySettingRowDataControllerTypeList = new List<EInputControllerType>
	{
		EInputControllerType.Keyboard,
		EInputControllerType.Gamepad
	};

	private readonly Dictionary<int, Dictionary<int, string>> ResetBtnTextMap = new Dictionary<int, Dictionary<int, string>>();

	public PcAndGamepadKeySettingPanel()
	{
		ResetBtnTextMap[1] = new Dictionary<int, string>();
		ResetBtnTextMap[2] = new Dictionary<int, string>();
		ResetBtnTextMap[1][0] = "KeyPositionReset_PC_Walk";
		ResetBtnTextMap[1][2] = "KeyPositionReset_PC_Drive";
		ResetBtnTextMap[1][4] = "KeyPositionReset_PC_Mecha";
		ResetBtnTextMap[2][0] = "KeyPositionReset_Handle_Walk";
		ResetBtnTextMap[2][2] = "KeyPositionReset_Handle_Drive";
		ResetBtnTextMap[2][4] = "KeyPositionReset_Handle_Mecha";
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

	private void OnLeftButtonClicked()
	{
		EInputControllerType inputControllerType = InputControllerType;
		inputControllerType = ((CurrentDeviceType != EKeySettingDeviceType.Keyboard) ? GetInputControllerTypeByDeviceType(EKeySettingDeviceType.Keyboard) : GetInputControllerTypeByDeviceType(EKeySettingDeviceType.Gamepad));
		Refresh(inputControllerType);
		EventSystem.Instance.Emit(EEventName.FinishGuideStepByEvent, "MenuView");
	}

	private void OnRightButtonClicked()
	{
		EInputControllerType inputControllerType = InputControllerType;
		inputControllerType = ((CurrentDeviceType != EKeySettingDeviceType.Keyboard) ? GetInputControllerTypeByDeviceType(EKeySettingDeviceType.Keyboard) : GetInputControllerTypeByDeviceType(EKeySettingDeviceType.Gamepad));
		Refresh(inputControllerType);
		EventSystem.Instance.Emit(EEventName.FinishGuideStepByEvent, "MenuView");
	}

	private void OnResetButtonClicked()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.KeySettingResetConfirm);
		string value = null;
		if (ResetBtnTextMap.TryGetValue((int)InputControllerType, out Dictionary<int, string> value2))
		{
			value2.TryGetValue((int)CurrentExclusiveType, out value);
		}
		if (value != null)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value, (string)null);
			if (localTextNew != null)
			{
				confirmBoxDataNew.SetTextArgs(localTextNew);
			}
		}
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			HashSet<EKeySettingExclusiveType> hashSet = new HashSet<EKeySettingExclusiveType> { CurrentExclusiveType };
			foreach (KeySettingRowData keySettingRowData in GetKeySettingRowDataList(EInputControllerType.Gamepad, CurrentExclusiveType, 0))
			{
				if (keySettingRowData.SubRowData != null)
				{
					hashSet.Add(keySettingRowData.SubRowData.ExclusiveType);
				}
			}
			foreach (EKeySettingExclusiveType item in hashSet)
			{
				foreach (EKeySettingRowDataHiddenType keySettingRowDataHiddenType in KeySettingRowDataHiddenTypeList)
				{
					foreach (EInputControllerType keySettingRowDataControllerType in KeySettingRowDataControllerTypeList)
					{
						foreach (KeySettingRowData keySettingRowData2 in GetKeySettingRowDataList(keySettingRowDataControllerType, item, (int)keySettingRowDataHiddenType))
						{
							keySettingRowData2.ResetKey(keySettingRowDataControllerType);
						}
					}
				}
			}
			InputSettingsManager.Instance.RebuildCurrentCombinationRuntimeMappings();
			InputSettingsController.Instance.InputSettingUpdateRequest();
			Refresh(InputControllerType);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnGamepadOperationButtonClicked()
	{
		UiManager.Instance.OpenView(EUiViewName.OperationPreferencesView);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__31))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateExclusiveTypeTabs_003Ed__32))]
	private UniTask CreateExclusiveTypeTabs()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateExclusiveTypeTabs_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateExclusiveTypeTabs_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SelectExclusiveTypeTabByIndex(int index)
	{
		EKeySettingExclusiveType eKeySettingExclusiveType = KeySettingDefine.menuKeySettingExclusiveTypeList[index];
		if (eKeySettingExclusiveType != CurrentExclusiveType)
		{
			HoverKeySettingRowData = null;
			GamepadItem?.SetAllKeyDisable();
			CurrentExclusiveType = eKeySettingExclusiveType;
			CurrentExclusiveTypeTabIndex = index;
			Refresh(InputControllerType);
		}
	}

	private KeySettingExclusiveTypeTabItem CreateExclusiveTypeTab(UUIItem? iitem, int? index)
	{
		return new KeySettingExclusiveTypeTabItem();
	}

	private void OnClickExclusiveTypeTab(int index)
	{
		SelectExclusiveTypeTabByIndex(index);
	}

	private List<CommonTabItemData> LoadExclusiveTypeTabData()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		List<CommonTabItemData> list = new List<CommonTabItemData>();
		EKeySettingExclusiveType[] menuKeySettingExclusiveTypeList = KeySettingDefine.menuKeySettingExclusiveTypeList;
		foreach (EKeySettingExclusiveType typeId in menuKeySettingExclusiveTypeList)
		{
			Nullable exclusiveTypeConfigById = MenuBaseConfig.Instance.GetExclusiveTypeConfigById((int)typeId);
			if (exclusiveTypeConfigById.HasValue)
			{
				CommonTabItemData commonTabItemData = new CommonTabItemData();
				KeyExclusiveType value = exclusiveTypeConfigById.Value;
				string iconSpritePath = value.IconSpritePath;
				value = exclusiveTypeConfigById.Value;
				CommonTabData data = new CommonTabData(iconSpritePath, new CommonTabTitleData(value.Name));
				commonTabItemData.Data = data;
				list.Add(commonTabItemData);
			}
		}
		return list;
	}

	private void SetExclusiveTypeTabCanInteract(bool canInteract)
	{
		if (!canInteract)
		{
			ExclusiveTypeTabComponent.ResetSelectIndex();
			{
				foreach (KeySettingExclusiveTypeTabItem value in ExclusiveTypeTabComponent.GetTabItemMap().Values)
				{
					value.SetForceSwitch((EToggleState)2);
				}
				return;
			}
		}
		foreach (KeySettingExclusiveTypeTabItem value2 in ExclusiveTypeTabComponent.GetTabItemMap().Values)
		{
			value2.SetForceSwitch((EToggleState)0);
		}
		ExclusiveTypeTabComponent.SelectToggleByIndex(CurrentExclusiveTypeTabIndex, bIgnored: true);
	}

	private int GetInitialExclusiveTypeTabIndex()
	{
		EKeySettingExclusiveType eKeySettingExclusiveType = EKeySettingExclusiveType.None;
		if (MechaFunctionUtils.CurrentIsOnMecha())
		{
			eKeySettingExclusiveType = EKeySettingExclusiveType.MeleeMecha;
		}
		else
		{
			BattleUiModel instance = BattleUiModel.Instance;
			if (instance != null && instance.MotorcycleData?.IsDriving == true)
			{
				eKeySettingExclusiveType = EKeySettingExclusiveType.Motor;
			}
		}
		return ListExtensions.IndexOf<EKeySettingExclusiveType>((IReadOnlyList<EKeySettingExclusiveType>)KeySettingDefine.menuKeySettingExclusiveTypeList, eKeySettingExclusiveType);
	}

	private void OnWaitPcKeyInput(KeySettingRowData keySettingRowData, KeySettingRowKeyItem keySettingRowKeyItem, KeySettingRowContainerItem keySettingRowContainerItem)
	{
		PcKeySettingPanel?.SelectKeySettingRow(keySettingRowContainerItem, keySettingRowData);
		EKeySettingOpenViewType openViewType = keySettingRowData.OpenViewType;
		if (openViewType != EKeySettingOpenViewType.None)
		{
			switch (openViewType)
			{
			case EKeySettingOpenViewType.OpenAssemblyView:
				RouletteController.Instance.OpenAssemblyView(ERouletteType.Function);
				break;
			case EKeySettingOpenViewType.OpenChangeLockView:
				MenuController.Instance.OpenChangeLockView();
				break;
			}
			FinishEditKey();
			return;
		}
		if (keySettingRowData.IsLock)
		{
			GenericPromptController.Instance.ShowPromptByCode("KeyLock");
			FinishEditKey();
			return;
		}
		WaitKeySettingRowData = keySettingRowData;
		if (keySettingRowData.BothActionName != null && keySettingRowData.BothActionName.Count == 2)
		{
			ChangeActionInfo param = new ChangeActionInfo
			{
				InputControllerType = InputControllerType,
				KeySettingRowData = keySettingRowData,
				OnConfirmCallback = OnConfirmChangeBothAction
			};
			UiManager.Instance.OpenView(EUiViewName.ChangeActionTipsView, param);
			FinishEditKey();
		}
		else
		{
			BeginEditKey();
		}
	}

	private void OnKeySettingRowHover(KeySettingRowData? keySettingRowData)
	{
		if (InputControllerType == EInputControllerType.Keyboard)
		{
			GamepadItem?.SetAllKeyDisable();
			return;
		}
		HoverKeySettingRowData = keySettingRowData;
		if (keySettingRowData == null)
		{
			GamepadItem?.SetAllKeyDisable();
			return;
		}
		List<string> displayKeyName = keySettingRowData.GetDisplayKeyName(InputControllerType);
		if (displayKeyName == null || displayKeyName.Count == 0)
		{
			GamepadItem?.SetAllKeyDisable();
		}
		else
		{
			GamepadItem?.SetKeysEnable(displayKeyName.ToArray());
		}
	}

	private void OnKeySettingRowUnHover(KeySettingRowData? keySettingRowData)
	{
		if (InputControllerType == EInputControllerType.Keyboard)
		{
			GamepadItem?.SetAllKeyDisable();
		}
		else if (HoverKeySettingRowData == null)
		{
			GamepadItem?.SetAllKeyDisable();
		}
		else if (HoverKeySettingRowData.ConfigId == keySettingRowData?.ConfigId)
		{
			GamepadItem?.SetAllKeyDisable();
		}
	}

	private void OnWaitGamepadKeyInput(KeySettingRowData keySettingRowData, KeySettingRowKeyItem keySettingRowKeyItem, KeySettingRowContainerItem keySettingRowContainerItem)
	{
		GamepadKeySettingPanel?.SelectKeySettingRow(keySettingRowContainerItem, keySettingRowData);
		EKeySettingOpenViewType openViewType = keySettingRowData.OpenViewType;
		if (openViewType != EKeySettingOpenViewType.None)
		{
			switch (openViewType)
			{
			case EKeySettingOpenViewType.OpenAssemblyView:
				RouletteController.Instance.OpenAssemblyView(ERouletteType.Function);
				break;
			case EKeySettingOpenViewType.OpenChangeLockView:
				MenuController.Instance.OpenChangeLockView();
				break;
			}
			FinishEditKey();
			return;
		}
		if (keySettingRowData.IsLock)
		{
			GenericPromptController.Instance.ShowPromptByCode("KeyLock");
			FinishEditKey();
			return;
		}
		WaitKeySettingRowData = keySettingRowData;
		if (keySettingRowData.BothActionName != null && keySettingRowData.BothActionName.Count == 2)
		{
			ChangeActionInfo param = new ChangeActionInfo
			{
				InputControllerType = InputControllerType,
				KeySettingRowData = keySettingRowData,
				OnConfirmCallback = OnConfirmChangeBothAction
			};
			UiManager.Instance.OpenView(EUiViewName.ChangeActionTipsView, param);
			FinishEditKey();
		}
		else
		{
			BeginEditKey();
		}
	}

	private void OnConfirmChangeBothAction(bool bRevert)
	{
		if (WaitKeySettingRowData == null)
		{
			FinishEditKey();
			return;
		}
		if (bRevert)
		{
			WaitKeySettingRowData.ChangeBothAction(InputControllerType);
			GetCurrentKeySettingPanel()?.RefreshRow(WaitKeySettingRowData);
			InputSettingsController.Instance.InputSettingUpdateRequest();
			InputSettings.Instance.SaveKeyMappings();
		}
		FinishEditKey();
	}

	private void FillSettingRowDataLists(IReadOnlyList<KeyType> keyTypeConfigList)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		HashSet<EKeySettingExclusiveType> hashSet = new HashSet<EKeySettingExclusiveType>(KeySettingDefine.menuKeySettingExclusiveTypeList);
		IReadOnlyList<KeySetting> configList = ConfigKeySettingAll.GetConfigList(true);
		if (configList != null)
		{
			foreach (KeySetting item in configList)
			{
				KeySetting current = item;
				if (current.SubKeySetting != 0 && current.InputControllerType != 1 && Array.IndexOf(KeySettingDefine.menuKeySettingExclusiveTypeList, (EKeySettingExclusiveType)current.ExclusiveType) >= 0)
				{
					Nullable config = ConfigKeySettingById.GetConfig(current.SubKeySetting, true);
					if (config.HasValue)
					{
						KeySetting value = config.Value;
						hashSet.Add((EKeySettingExclusiveType)value.ExclusiveType);
					}
				}
			}
		}
		foreach (EInputControllerType keySettingRowDataControllerType in KeySettingRowDataControllerTypeList)
		{
			foreach (EKeySettingExclusiveType item2 in hashSet)
			{
				List<KeySettingRowData> keySettingRowDataList = GetKeySettingRowDataList(keySettingRowDataControllerType, item2, 0);
				List<KeySettingRowData> keySettingRowDataList2 = GetKeySettingRowDataList(keySettingRowDataControllerType, item2, 1);
				FillSettingRowDataList(keySettingRowDataList, keySettingRowDataList2, keyTypeConfigList, keySettingRowDataControllerType, item2);
			}
		}
		InitializeSubKeySettings();
	}

	private void InitializeSubKeySettings()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		SubKeySettingIds.Clear();
		foreach (KeySettingRowData value2 in KeySettingRowDataMap.Values)
		{
			Nullable keySettingConfig = value2.GetKeySettingConfig();
			if (!keySettingConfig.HasValue)
			{
				continue;
			}
			KeySetting value = keySettingConfig.Value;
			if (value.SubKeySetting == 0)
			{
				continue;
			}
			value = keySettingConfig.Value;
			if (value.InputControllerType == 1)
			{
				continue;
			}
			value = keySettingConfig.Value;
			int subKeySetting = value.SubKeySetting;
			KeySettingRowData keySettingRowData = GetKeySettingDataByConfigId(subKeySetting) ?? GetHiddenKeySettingDataByConfigId(subKeySetting);
			Nullable val = keySettingRowData?.GetKeySettingConfig();
			if (keySettingRowData != null && keySettingRowData != value2 && val.HasValue)
			{
				value = val.Value;
				if (value.SubKeySetting == 0)
				{
					value = val.Value;
					if (value.InputControllerType != 1 && SubKeySettingIds.Add(subKeySetting))
					{
						value2.SubRowData = keySettingRowData;
						continue;
					}
				}
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("主配置ID", value2.ConfigId);
			buffer[1] = ("子配置ID", subKeySetting);
			instance.Error((ELogModule)32, (ELogAuthor)96, "[KeySetting] 第二改键配置无效或重复引用", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	protected override void OnStart()
	{
		IReadOnlyList<KeyType> allKeyTypeConfig = MenuBaseConfig.Instance.GetAllKeyTypeConfig();
		if (allKeyTypeConfig != null)
		{
			KeySettingRowDataMap.Clear();
			HiddenKeySettingRowDataMap.Clear();
			KeySettingRowDataListMap.Clear();
			InitializeKeySettingDeviceInfo();
			FillSettingRowDataLists(allKeyTypeConfig);
			InitializePlatformInfo();
			RefreshEditKeyTips();
			AddEvents();
			int initialExclusiveTypeTabIndex = GetInitialExclusiveTypeTabIndex();
			ExclusiveTypeTabComponent.SelectToggleByIndex(initialExclusiveTypeTabIndex, bIgnored: true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvents();
		RemoveEditKeyTimerHandle();
		TipsSequencePlayer?.Clear();
		TipsSequencePlayer = null;
		PcKeySettingPanel = null;
		GamepadKeySettingPanel = null;
		WaitKeySettingRowData = null;
		SubKeySettingIds.Clear();
		KeySettingRowDataMap.Clear();
		HiddenKeySettingRowDataMap.Clear();
		KeySettingRowDataListMap.Clear();
		XboxGamepadItem = null;
		PsGamepadItem = null;
		GamepadItem = null;
		HoverKeySettingRowData = null;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
		EventSystem.Instance.Add(EEventName.OnDeviceLangChange, (Action)OnDeviceLangChange);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
		EventSystem.Instance.Remove(EEventName.OnDeviceLangChange, (Action)OnDeviceLangChange);
	}

	private void OnInputAnyKey(bool bPress, FKey key)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (UiManager.Instance.IsViewOpen(EUiViewName.RepeatKeyTipsView) || MenuModel.Instance == null || !MenuModel.Instance.IsWaitForKeyInput)
		{
			return;
		}
		Log.Instance.Info((ELogModule)32, (ELogAuthor)96, "[KeySetting] 输入", default(ReadOnlySpan<(string, object)>));
		string keyName = ((object)key.KeyName/*cast due to constrained. prefix*/).ToString();
		InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding("放弃改键");
		if (actionBinding != null && actionBinding.HasKey(keyName))
		{
			FinishEditKey();
		}
		else if (WaitKeySettingRowData == null)
		{
			FinishEditKey();
		}
		else if (WaitKeySettingRowData.IsLock)
		{
			GenericPromptController.Instance.ShowPromptByCode("KeyLock");
			FinishEditKey();
		}
		else if (bPress)
		{
			RecordEditKey(keyName);
		}
		else
		{
			if (EditKeyNameList.Count <= 0)
			{
				return;
			}
			if (!CheckRowAllowKeys(WaitKeySettingRowData, EditKeyNameList))
			{
				ClearEditKeyNameList();
				return;
			}
			List<KeySettingRowData> keySettingRowDataList = GetKeySettingRowDataList(EInputControllerType.Gamepad, WaitKeySettingRowData.ExclusiveType, 0);
			if (InputSettings.Instance.IsKeyboardKey(keyName) || InputSettings.Instance.IsMouseButton(keyName))
			{
				keySettingRowDataList = GetKeySettingRowDataList(EInputControllerType.Keyboard, WaitKeySettingRowData.ExclusiveType, 0);
			}
			KeySettingRowData sameKeySettingRowData = GetSameKeySettingRowData(keySettingRowDataList, EditKeyNameList, WaitKeySettingRowData);
			if (sameKeySettingRowData == null && InputControllerType == EInputControllerType.Gamepad)
			{
				List<KeySettingRowData> keySettingRowDataList2 = GetKeySettingRowDataList(InputControllerType, WaitKeySettingRowData.ExclusiveType, 1);
				sameKeySettingRowData = GetSameKeySettingRowData(keySettingRowDataList2, EditKeyNameList, WaitKeySettingRowData, onlySubRows: true);
			}
			if (sameKeySettingRowData != null)
			{
				List<string> currentKeyName = WaitKeySettingRowData.GetCurrentKeyName(InputControllerType);
				if (currentKeyName == null)
				{
					return;
				}
				if (WaitKeySettingRowData.CanDisable)
				{
					FinishEditKey();
					ScrollingTipsController.Instance.ShowTipsByTextId("KeyUnalterable_Text");
					return;
				}
				if (!CheckRowAllowKeys(sameKeySettingRowData, currentKeyName, showCombineDisableTips: true))
				{
					ClearEditKeyNameList();
					return;
				}
				List<string> editKeyNameList = new List<string> { EditKeyNameList[0] };
				if (EditKeyNameList.Count > 1)
				{
					string text = EditKeyNameList[1];
					if (text != null)
					{
						editKeyNameList.Add(text);
					}
				}
				RepeatKeyInfo param = new RepeatKeyInfo
				{
					InputControllerType = InputControllerType,
					CurrentKeySettingRowData = WaitKeySettingRowData,
					RepeatKeySettingRowData = sameKeySettingRowData,
					OnCloseCallback = (bool bConfirm) =>
					{
						if (!bConfirm)
						{
							SetInputDisable(isDisable: true);
						}
						else
						{
							FinishEditKey();
							List<string> currentKeyName2 = WaitKeySettingRowData.GetCurrentKeyName(InputControllerType);
							if (currentKeyName2 != null)
							{
								if (!sameKeySettingRowData.IsActionOrAxis && !WaitKeySettingRowData.IsActionOrAxis && sameKeySettingRowData.BindingType == WaitKeySettingRowData.BindingType && sameKeySettingRowData.GetActionOrAxisName() == WaitKeySettingRowData.GetActionOrAxisName() && !sameKeySettingRowData.IsCombination(InputControllerType) && !WaitKeySettingRowData.IsCombination(InputControllerType))
								{
									Dictionary<string, float> axisKeyScaleMap = WaitKeySettingRowData.GetAxisKeyScaleMap();
									string key2 = WaitKeySettingRowData.ConvertKeyToActionOrAxis(editKeyNameList[0]);
									string key3 = WaitKeySettingRowData.ConvertKeyToActionOrAxis(currentKeyName2[0]);
									float value3;
									if (axisKeyScaleMap.TryGetValue(key2, out var value))
									{
										if (axisKeyScaleMap.TryGetValue(key3, out var value2))
										{
											axisKeyScaleMap[key2] = value2;
										}
										axisKeyScaleMap[key3] = value;
									}
									else if (axisKeyScaleMap.TryGetValue(key3, out value3))
									{
										axisKeyScaleMap[key2] = value3;
									}
									WaitKeySettingRowData.SetAxisBindingKeys(axisKeyScaleMap, WaitKeySettingRowData.BindingType);
								}
								else
								{
									sameKeySettingRowData.SetKey(currentKeyName2, InputControllerType);
									WaitKeySettingRowData.SetKey(editKeyNameList, InputControllerType);
								}
								KeySettingPanel? currentKeySettingPanel = GetCurrentKeySettingPanel();
								currentKeySettingPanel?.RefreshRow(WaitKeySettingRowData);
								currentKeySettingPanel?.RefreshRow(sameKeySettingRowData);
								SetAndRefreshConnectedKey(WaitKeySettingRowData, editKeyNameList);
								SetAndRefreshConnectedKey(sameKeySettingRowData, currentKeyName2);
								InputSettingsController.Instance.InputSettingUpdateRequest();
								InputSettings.Instance.SaveKeyMappings();
							}
						}
					}
				};
				SetInputDisable(isDisable: false);
				UiManager.Instance.OpenView(EUiViewName.RepeatKeyTipsView, param);
			}
			else if (EditKeyNameList.Count > 0)
			{
				WaitKeySettingRowData.SetKey(EditKeyNameList, InputControllerType);
				GetCurrentKeySettingPanel()?.RefreshRow(WaitKeySettingRowData);
				SetAndRefreshConnectedKey(WaitKeySettingRowData, EditKeyNameList);
				InputSettingsController.Instance.InputSettingUpdateRequest();
				InputSettings.Instance.SaveKeyMappings();
				FinishEditKey();
			}
		}
	}

	private bool CheckRowAllowKeys(KeySettingRowData rowData, List<string> keyNameList, bool showCombineDisableTips = false)
	{
		if (keyNameList.Count <= 0)
		{
			return false;
		}
		if (keyNameList.Count > 1)
		{
			if (!rowData.CanCombination)
			{
				if (showCombineDisableTips)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("CombineKeyDisable");
				}
				else
				{
					Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]改键失败，原因：该输入在配置上不允许修改成组合键", new ReadOnlySpan<(string, object)>(("ActionOrAxisName", (object)rowData.GetActionOrAxisName())));
					GenericPromptController.Instance.ShowPromptByCode("ErrorKey");
				}
				return false;
			}
			string text = InputKeyUtils.ConvertKeyToActionOrAxis(keyNameList[0], isActionOrAxis: true);
			string text2 = InputKeyUtils.ConvertKeyToActionOrAxis(keyNameList[1], isActionOrAxis: true);
			if (!rowData.IsAllowCombinationKey(text, text2))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("ActionOrAxisName", rowData.GetActionOrAxisName());
				buffer[1] = ("MainKey", text);
				buffer[2] = ("SecondKey", text2);
				instance.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]改键失败，原因：尝试修改为组合输入，但不在允许设置的组合按键范围配置里内", (ReadOnlySpan<(string, object)>)buffer);
				GenericPromptController.Instance.ShowPromptByCode("ErrorKey");
				return false;
			}
			return true;
		}
		string text3 = InputKeyUtils.ConvertKeyToActionOrAxis(keyNameList[0], isActionOrAxis: true);
		if (!rowData.IsAllowKey(text3))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("ActionOrAxisName", rowData.GetActionOrAxisName());
			buffer2[1] = ("KeyName", text3);
			instance2.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]改键失败，原因：不在允许设置的按键范围配置内", (ReadOnlySpan<(string, object)>)buffer2);
			GenericPromptController.Instance.ShowPromptByCode("ErrorKey");
			return false;
		}
		if (!MenuController.Instance.IsInputControllerTypeIncludeKey(InputControllerType, text3))
		{
			GenericPromptController.Instance.ShowPromptByCode("ErrorKey");
			return false;
		}
		return true;
	}

	private void OnDeviceLangChange()
	{
		if (CurrentDeviceType == EKeySettingDeviceType.Keyboard)
		{
			UUIItem? item = GetItem(7);
			if (item != null && item.bIsUIActive)
			{
				FinishEditKey();
			}
			Refresh(EInputControllerType.Keyboard);
		}
	}

	private List<KeySettingRowData> SetConnectedKey(KeySettingRowData keySettingRawData, List<string> keyNameList)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		List<KeySettingRowData> list = new List<KeySettingRowData>();
		foreach (int linkedTarget in InputSettingsManager.Instance.GetLinkedTargets(keySettingRawData.ConfigId))
		{
			KeySettingRowData keySettingRowData = null;
			Nullable config = ConfigKeySettingById.GetConfig(linkedTarget, true);
			if (!config.HasValue)
			{
				continue;
			}
			KeySetting value = config.Value;
			if (value.InputControllerType != 0)
			{
				value = config.Value;
				if (value.InputControllerType != (int)InputControllerType)
				{
					continue;
				}
			}
			value = config.Value;
			keySettingRowData = ((!value.OnlyWorkNotShow) ? GetKeySettingDataByConfigId(linkedTarget) : GetHiddenKeySettingDataByConfigId(linkedTarget));
			bool flag = keySettingRowData != null;
			if (keySettingRowData == null)
			{
				keySettingRowData = new KeySettingRowData();
				keySettingRowData.InitializeKeySetting(config.Value);
			}
			if (keySettingRowData.SetKey(keyNameList, InputControllerType) & flag)
			{
				list.Add(keySettingRowData);
			}
		}
		return list;
	}

	private void SetAndRefreshConnectedKey(KeySettingRowData keySettingRawData, List<string> keyNameList)
	{
		List<KeySettingRowData> list = SetConnectedKey(keySettingRawData, keyNameList);
		KeySettingPanel currentKeySettingPanel = GetCurrentKeySettingPanel();
		foreach (KeySettingRowData item in list)
		{
			currentKeySettingPanel?.RefreshRow(item);
		}
	}

	private void InitializeKeySettingDeviceInfo()
	{
		KeySettingDeviceInfo value = new KeySettingDeviceInfo
		{
			DeviceType = EKeySettingDeviceType.Keyboard,
			NameTextId = "Text_KeyBoard_Text"
		};
		KeySettingDeviceInfo value2 = new KeySettingDeviceInfo
		{
			DeviceType = EKeySettingDeviceType.Gamepad,
			NameTextId = "Text_Handle_Text"
		};
		KeySettingDeviceInfoMap.Add(EKeySettingDeviceType.Keyboard, value);
		KeySettingDeviceInfoMap.Add(EKeySettingDeviceType.Gamepad, value2);
	}

	private List<KeySettingRowData> GetKeySettingRowDataList(EInputControllerType controllerType, EKeySettingExclusiveType exclusiveType, int hiddenType)
	{
		while (KeySettingRowDataListMap.Count <= (int)controllerType)
		{
			KeySettingRowDataListMap.Add(new List<List<List<KeySettingRowData>>>());
		}
		List<List<List<KeySettingRowData>>> list = KeySettingRowDataListMap[(int)controllerType];
		while (list.Count <= (int)exclusiveType)
		{
			list.Add(new List<List<KeySettingRowData>>());
		}
		List<List<KeySettingRowData>> list2 = list[(int)exclusiveType];
		while (list2.Count <= hiddenType)
		{
			list2.Add(new List<KeySettingRowData>());
		}
		return list2[hiddenType];
	}

	private void FillSettingRowDataList(List<KeySettingRowData> outputRowDataList, List<KeySettingRowData> outputHiddenRowDataList, IReadOnlyList<KeyType> keyTypeConfigList, EInputControllerType controllerType, EKeySettingExclusiveType exclusiveType)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		outputRowDataList.Clear();
		outputHiddenRowDataList.Clear();
		MenuBaseConfig instance = MenuBaseConfig.Instance;
		foreach (KeyType keyTypeConfig in keyTypeConfigList)
		{
			KeyType current = keyTypeConfig;
			int typeId = current.TypeId;
			IReadOnlyList<KeySetting> collection = instance.GetExclusiveKeySettingConfigByTypeIdAndInputControllerType(typeId, (int)controllerType, exclusiveType) ?? new List<KeySetting>();
			IReadOnlyList<KeySetting> collection2 = instance.GetExclusiveKeySettingConfigByTypeIdAndInputControllerType(typeId, 0, exclusiveType) ?? new List<KeySetting>();
			List<KeySetting> list = new List<KeySetting>();
			list.AddRange(collection);
			list.AddRange(collection2);
			if (list.Count <= 0)
			{
				continue;
			}
			bool flag = false;
			foreach (KeySetting item in list)
			{
				KeySetting current2 = item;
				if (!current2.OnlyWorkNotShow)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				KeySettingRowData keySettingRowData = new KeySettingRowData();
				keySettingRowData.InitializeKeyType(current);
				outputRowDataList.Add(keySettingRowData);
			}
			list.Sort((KeySetting aConfig, KeySetting bConfig) => (aConfig.SortId == bConfig.SortId) ? (aConfig.Id - bConfig.Id) : (aConfig.SortId - bConfig.SortId));
			foreach (KeySetting item2 in list)
			{
				KeySetting current3 = item2;
				Dictionary<int, KeySettingRowData> dictionary = (current3.OnlyWorkNotShow ? HiddenKeySettingRowDataMap : KeySettingRowDataMap);
				if (!dictionary.TryGetValue(current3.Id, out var value))
				{
					value = new KeySettingRowData();
					value.InitializeKeySetting(current3);
					dictionary.Add(current3.Id, value);
				}
				if (current3.OnlyWorkNotShow)
				{
					outputHiddenRowDataList.Add(value);
				}
				else
				{
					outputRowDataList.Add(value);
				}
			}
		}
	}

	private void InitializePlatformInfo()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Info.Instance.IsPs5Platform() || Info.Instance.IsXboxPlatform();
		bool flag2 = Info.Instance.IsMobileInputModel() && Info.Instance.IsInGamepad();
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!flag && !flag2);
		}
		UUIButtonComponent? button2 = GetButton(1);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(!flag && !flag2);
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

	public void Refresh(EInputControllerType inputControllerType)
	{
		InputControllerType = inputControllerType;
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(CurrentExclusiveType == EKeySettingExclusiveType.MeleeMecha);
		}
		EKeySettingDeviceType deviceType = InputControllerTypeConvertToDeviceType(inputControllerType);
		RefreshDeviceSwitcher(deviceType);
		RefreshKeySettingPanel(inputControllerType, CurrentExclusiveType);
		RefreshGamepadPanel(inputControllerType);
		RefreshResetButtonText(inputControllerType);
	}

	private void RefreshDeviceSwitcher(EKeySettingDeviceType deviceType)
	{
		CurrentDeviceType = deviceType;
		if (!KeySettingDeviceInfoMap.TryGetValue(deviceType, out IKeySettingDeviceInfo value))
		{
			return;
		}
		string nameTextId = value.NameTextId;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), nameTextId);
		if (CurrentDeviceType == EKeySettingDeviceType.Keyboard)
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

	private void RefreshKeyBoardTab(EInputControllerType inputControllerType, EKeySettingExclusiveType exclusiveType)
	{
		PcKeySettingPanel?.Refresh(GetKeySettingRowDataList(EInputControllerType.Keyboard, exclusiveType, 0), inputControllerType);
		PcKeySettingPanel?.SetActive(visibility: true);
		GamepadKeySettingPanel?.SetActive(visibility: false);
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
		RefreshButtons(inputControllerType);
	}

	private void RefreshGamepadTab(EInputControllerType inputControllerType, EKeySettingExclusiveType exclusiveType)
	{
		GamepadKeySettingPanel?.Refresh(GetKeySettingRowDataList(EInputControllerType.Gamepad, exclusiveType, 0), inputControllerType);
		GamepadKeySettingPanel?.SetActive(visibility: true);
		PcKeySettingPanel?.SetActive(visibility: false);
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
		RefreshButtons(inputControllerType);
	}

	private void RefreshButtons(EInputControllerType inputControllerType)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		switch (inputControllerType)
		{
		case EInputControllerType.Keyboard:
		{
			UUIButtonComponent? button4 = GetButton(9);
			if (button4 != null)
			{
				((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(true);
			}
			UUIButtonComponent? button5 = GetButton(15);
			if (button5 != null)
			{
				((ULGUIBehaviour)button5).RootUIComp.Get().SetUIActive(false);
			}
			UUIButtonComponent? button6 = GetButton(16);
			if (button6 != null)
			{
				((ULGUIBehaviour)button6).RootUIComp.Get().SetUIActive(false);
			}
			UUIItem? item2 = GetItem(13);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			break;
		}
		case EInputControllerType.Gamepad:
		{
			bool flag = Info.Instance.IsHomeConsolePlatform();
			EInputControllerType lastGamepadEnum = InputKeyUtils.GetLastGamepadEnum();
			bool flag2 = Info.Instance.CheckIsBackBoneGamepad(lastGamepadEnum);
			bool flag3 = flag | flag2;
			UUIButtonComponent? button = GetButton(9);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!flag3);
			}
			UUIButtonComponent? button2 = GetButton(15);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(!flag3);
			}
			UUIButtonComponent? button3 = GetButton(16);
			if (button3 != null)
			{
				((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(flag3);
			}
			UUIItem? item = GetItem(13);
			if (item != null)
			{
				item.SetUIActive(flag3);
			}
			break;
		}
		}
	}

	private void RefreshKeySettingPanel(EInputControllerType inputControllerType, EKeySettingExclusiveType exclusiveType)
	{
		switch (inputControllerType)
		{
		case EInputControllerType.Keyboard:
			RefreshKeyBoardTab(inputControllerType, exclusiveType);
			break;
		case EInputControllerType.Gamepad:
			RefreshGamepadTab(inputControllerType, exclusiveType);
			break;
		}
	}

	private void RefreshGamepadPanel(EInputControllerType inputControllerType)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (inputControllerType == EInputControllerType.Gamepad)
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

	private void RefreshResetButtonText(EInputControllerType inputControllerType)
	{
		switch (inputControllerType)
		{
		case EInputControllerType.Keyboard:
			ResetButton?.SetConfirmText("PlayerController_ResetButton");
			break;
		case EInputControllerType.Gamepad:
			ResetButton?.SetConfirmText("PlayerController_ResetButton_Controller");
			break;
		}
	}

	private EKeySettingDeviceType InputControllerTypeConvertToDeviceType(EInputControllerType inputControllerType)
	{
		return inputControllerType switch
		{
			EInputControllerType.Keyboard => EKeySettingDeviceType.Keyboard, 
			EInputControllerType.Gamepad => EKeySettingDeviceType.Gamepad, 
			_ => EKeySettingDeviceType.None, 
		};
	}

	private EInputControllerType GetInputControllerTypeByDeviceType(EKeySettingDeviceType deviceType)
	{
		if (deviceType == EKeySettingDeviceType.Keyboard)
		{
			return EInputControllerType.Keyboard;
		}
		return EInputControllerType.Gamepad;
	}

	private KeySettingRowData? GetSameKeySettingRowData(List<KeySettingRowData> keySettingRowDataList, List<string> checkKeyNameList, KeySettingRowData? filterKeyRowData, bool onlySubRows = false)
	{
		if (checkKeyNameList.Count <= 0)
		{
			return null;
		}
		foreach (KeySettingRowData keySettingRowData in keySettingRowDataList)
		{
			if (keySettingRowData != filterKeyRowData && keySettingRowData.GetRowType() == EKeySettingRowType.KeySetting && keySettingRowData.IsCheckSameKey && keySettingRowData.ExclusiveType == filterKeyRowData?.ExclusiveType && (!onlySubRows || SubKeySettingIds.Contains(keySettingRowData.ConfigId)) && keySettingRowData.HasKey(checkKeyNameList, InputControllerType))
			{
				return keySettingRowData;
			}
		}
		return null;
	}

	private void BeginEditKey()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		PcKeySettingPanel?.StopScroll();
		GamepadKeySettingPanel?.StopScroll();
		SetExclusiveTypeTabCanInteract(canInteract: false);
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		EditKeyTimerHandle = TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]当等待键盘输入改键时26", default(ReadOnlySpan<(string, object)>));
			GamepadItem?.SetAllKeyDisable();
			HoverKeySettingRowData = null;
			RemoveEditKeyTimerHandle();
			SetInputDisable(isDisable: true);
			RefreshEditKeyTips("EditKey_Text");
		}), (Stat)null, (string)null);
		foreach (KeySettingExclusiveTypeTabItem value in ExclusiveTypeTabComponent.GetTabItemMap().Values)
		{
			value.SetForceSwitch((EToggleState)2);
		}
	}

	private void FinishEditKey()
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]当输入改键结束时", default(ReadOnlySpan<(string, object)>));
		SetInputDisable(isDisable: false);
		RemoveEditKeyTimerHandle();
		RefreshEditKeyTips();
		GetCurrentKeySettingPanel()?.SelectKeySettingRow();
		UiLayer.Instance.SetShowMaskLayer("KeySettingMask", show: false);
		SetExclusiveTypeTabCanInteract(canInteract: true);
		RefreshButtons(InputControllerType);
	}

	private void RecordEditKey(string keyName)
	{
		EditKeyNameList.Add(keyName);
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]记录要设置的按键", new ReadOnlySpan<(string, object)>(("EditKeyNameList", (object)EditKeyNameList)));
	}

	private void SetInputDisable(bool isDisable)
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]设置是否允许输入", new ReadOnlySpan<(string, object)>(("isWait", (object)isDisable)));
		ClearEditKeyNameList();
		MenuModel.Instance.IsWaitForKeyInput = isDisable;
		InputDistributeController.Instance.RefreshInputTag();
		UiLayer.Instance.SetShowMaskLayer("KeySettingMask", isDisable);
	}

	private void ClearEditKeyNameList()
	{
		EditKeyNameList.Clear();
	}

	private void RemoveEditKeyTimerHandle()
	{
		if (EditKeyTimerHandle != null && TimerSystem.GameplayTimeInstance.Has(EditKeyTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(EditKeyTimerHandle);
			EditKeyTimerHandle = null;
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
		TipsSequencePlayer.PlayLevelSequenceByName("Start");
	}

	private KeySettingRowData? GetKeySettingDataByConfigId(int configId)
	{
		if (KeySettingRowDataMap.TryGetValue(configId, out KeySettingRowData value))
		{
			return value;
		}
		return null;
	}

	private KeySettingRowData? GetHiddenKeySettingDataByConfigId(int configId)
	{
		if (HiddenKeySettingRowDataMap.TryGetValue(configId, out KeySettingRowData value))
		{
			return value;
		}
		return null;
	}

	private KeySettingPanel? GetCurrentKeySettingPanel()
	{
		return InputControllerType switch
		{
			EInputControllerType.Keyboard => PcKeySettingPanel, 
			EInputControllerType.Gamepad => GamepadKeySettingPanel, 
			_ => null, 
		};
	}

	public UUIItem? GetGuideItemByKeySettingId(int configId, bool? needScrollTo = false)
	{
		KeySettingPanel currentKeySettingPanel = GetCurrentKeySettingPanel();
		KeySettingRowData keySettingRowData = GetKeySettingDataByConfigId(configId);
		if (keySettingRowData == null && InputControllerType == EInputControllerType.Gamepad && SubKeySettingIds.Contains(configId))
		{
			keySettingRowData = GetHiddenKeySettingDataByConfigId(configId);
		}
		if (currentKeySettingPanel == null || keySettingRowData == null)
		{
			return null;
		}
		return currentKeySettingPanel.GetRowByData(keySettingRowData, needScrollTo == true)?.GetRootItem();
	}
}
