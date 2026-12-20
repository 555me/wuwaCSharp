using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class KeySettingRowKeyItem : UiPanelBase
{
	public class EChildType
	{
		public const int TitleText = 0;

		public const int KeySetToggle = 1;

		public const int KeyNameText = 2;

		public const int DetailItem = 3;

		public const int DetailText = 4;

		public const int DetailArrowSprite = 5;

		public const int LockSprite = 6;

		public const int SelectedSprite = 7;

		public const int CursorItem = 8;

		public const int DisableButton = 9;

		public const int SubKeySetToggle = 11;
	}

	private KeySettingRowData? KeySettingRowData;

	private EInputControllerType InputControllerType;

	private Action<KeySettingRowData, KeySettingRowKeyItem>? OnWaitInput;

	private Action<KeySettingRowData?>? OnHoverCallback;

	private Action<KeySettingRowData?>? OnUnHoverCallback;

	private KeySettingRowData? ActiveRowData;

	private bool IsEditing;

	private UUIItem? SubKeyRootItem;

	private UUIText? SubKeyNameText;

	private UUIItem? SubCursorItem;

	private LevelSequencePlayer? LoopSequencePlayer;

	private LevelSequencePlayer? SubLoopSequencePlayer;

	private KeySettingRowData? SubRowData
	{
		get
		{
			if (InputControllerType != EInputControllerType.Gamepad)
			{
				return null;
			}
			return KeySettingRowData?.SubRowData;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(11, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action<EToggleState>(OnKeySetButtonClicked)),
			(11, new Action<EToggleState>(OnSubKeySetButtonClicked)),
			(9, new Action(OnDisableButtonClicked))
		};
	}

	private void OnKeySetButtonClicked(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		BeginEditKey(KeySettingRowData, state);
	}

	private void OnSubKeySetButtonClicked(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		BeginEditKey(SubRowData, state);
	}

	private void BeginEditKey(KeySettingRowData? rowData, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && rowData != null && !IsEditing)
		{
			SetActiveRow(rowData);
			OnWaitInput?.Invoke(rowData, this);
		}
	}

	public void BindHoverCallbacks(Action<KeySettingRowData?> onHover, Action<KeySettingRowData?> onUnHover)
	{
		OnHoverCallback = onHover;
		OnUnHoverCallback = onUnHover;
	}

	public KeySettingRowData? GetActiveRowData()
	{
		return ActiveRowData ?? KeySettingRowData;
	}

	private void SetActiveRow(KeySettingRowData? rowData)
	{
		if (rowData != null && !IsEditing)
		{
			ActiveRowData = rowData;
		}
	}

	private void OnMainKeyHover()
	{
		SetActiveRow(KeySettingRowData);
		OnHoverCallback?.Invoke(GetActiveRowData());
	}

	private void OnSubKeyHover()
	{
		SetActiveRow(SubRowData);
		OnHoverCallback?.Invoke(GetActiveRowData());
	}

	private void OnMainKeyUnHover()
	{
		OnUnHoverCallback?.Invoke(KeySettingRowData);
	}

	private void OnSubKeyUnHover()
	{
		OnUnHoverCallback?.Invoke(SubRowData);
	}

	private void OnDisableButtonClicked()
	{
		KeySettingRowData keySettingRowData = KeySettingRowData;
		if (keySettingRowData != null && !IsEditing && !keySettingRowData.IsLock && keySettingRowData.CanDisable && !keySettingRowData.IsBothAction() && keySettingRowData.OpenViewType == EKeySettingOpenViewType.None)
		{
			Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "按下清空按键按钮，清空此输入按键", new ReadOnlySpan<(string, object)>(("ActionOrAxisName", (object)keySettingRowData.GetActionOrAxisName())));
			keySettingRowData.DisableKey(InputControllerType);
			RefreshKeyNameText();
			InputSettings.Instance.SaveKeyMappings();
		}
	}

	protected override void OnStart()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		LoopSequencePlayer = new LevelSequencePlayer(GetItem(8));
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.OnHover.Add((Action)OnMainKeyHover);
		}
		if (extendToggle != null)
		{
			extendToggle.OnUnHover.Add((Action)OnMainKeyUnHover);
		}
		UUIExtendToggle extendToggle2 = GetExtendToggle(11);
		if (extendToggle2 != null)
		{
			extendToggle2.OnHover.Add((Action)OnSubKeyHover);
		}
		if (extendToggle2 != null)
		{
			extendToggle2.OnUnHover.Add((Action)OnSubKeyUnHover);
		}
		SubKeyRootItem = ((extendToggle2 != null) ? ((ULGUIBehaviour)extendToggle2).RootUIComp.Get() : null);
		if (SubKeyRootItem == null)
		{
			return;
		}
		TArray<UUIItem> attachUIChildren = SubKeyRootItem.GetAttachUIChildren();
		for (int i = 0; i < attachUIChildren.Num(); i++)
		{
			UUIItem val = attachUIChildren.Get(i);
			if (((val != null) ? val.GetDisplayName() : null) == "TxtConfirm")
			{
				AActor owner = ((UActorComponent)val).GetOwner();
				UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass())) : null);
				SubKeyNameText = (UUIText?)(object)((obj is UUIText) ? obj : null);
			}
			else if (((val != null) ? val.GetDisplayName() : null) == "SprRevise")
			{
				SubCursorItem = val;
			}
		}
		if (SubCursorItem != null)
		{
			SubLoopSequencePlayer = new LevelSequencePlayer(SubCursorItem);
		}
		if (SubKeyNameText == null || SubCursorItem == null)
		{
			Log.Instance.Error((ELogModule)32, (ELogAuthor)96, "[KeySetting] 第二改键按钮缺少 TxtConfirm 或 SprRevise 节点", default(ReadOnlySpan<(string, object)>));
		}
		SubKeyRootItem.SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		ClearData();
		OnWaitInput = null;
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.OnHover.Remove((Action)OnMainKeyHover);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(1);
		if (extendToggle2 != null)
		{
			extendToggle2.OnUnHover.Remove((Action)OnMainKeyUnHover);
		}
		UUIExtendToggle? extendToggle3 = GetExtendToggle(11);
		if (extendToggle3 != null)
		{
			extendToggle3.OnHover.Remove((Action)OnSubKeyHover);
		}
		UUIExtendToggle? extendToggle4 = GetExtendToggle(11);
		if (extendToggle4 != null)
		{
			extendToggle4.OnUnHover.Remove((Action)OnSubKeyUnHover);
		}
		OnHoverCallback = null;
		OnUnHoverCallback = null;
		LoopSequencePlayer?.Clear();
		LoopSequencePlayer = null;
		SubLoopSequencePlayer?.Clear();
		SubLoopSequencePlayer = null;
		SubKeyRootItem = null;
		SubKeyNameText = null;
		SubCursorItem = null;
	}

	public void ClearData()
	{
		SetSelected(bSelected: false);
		UUIItem? subKeyRootItem = SubKeyRootItem;
		if (subKeyRootItem != null)
		{
			subKeyRootItem.SetUIActive(false);
		}
		ActiveRowData = null;
		KeySettingRowData = null;
		InputControllerType = EInputControllerType.None;
	}

	public void BindOnWaitInput(Action<KeySettingRowData, KeySettingRowKeyItem> onWaitInput)
	{
		OnWaitInput = onWaitInput;
	}

	public void Refresh(KeySettingRowData keySettingRowData, EInputControllerType inputControllerType)
	{
		if (keySettingRowData.GetRowType() == EKeySettingRowType.KeySetting)
		{
			if (KeySettingRowData != keySettingRowData || InputControllerType != inputControllerType)
			{
				SetSelected(bSelected: false);
				ActiveRowData = keySettingRowData;
			}
			KeySettingRowData = keySettingRowData;
			InputControllerType = inputControllerType;
			if (ActiveRowData != keySettingRowData && ActiveRowData != SubRowData)
			{
				ActiveRowData = keySettingRowData;
			}
			UUIItem? subKeyRootItem = SubKeyRootItem;
			if (subKeyRootItem != null)
			{
				subKeyRootItem.SetUIActive(SubRowData != null);
			}
			RefreshTitleText();
			RefreshKeyNameText();
			RefreshDetailText();
			RefreshLock();
			RefreshDisableButton();
			RefreshDetailItemVisible();
		}
	}

	private void RefreshTitleText()
	{
		UUIText text = GetText(0);
		string settingName = KeySettingRowData.GetSettingName();
		if (StringUtils.IsEmpty(settingName))
		{
			text.SetText(KeySettingRowData.GetActionOrAxisName(), true);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, settingName);
		}
	}

	private void RefreshKeyNameText()
	{
		RefreshKeyNameText(KeySettingRowData, GetText(2));
		if (SubRowData != null)
		{
			RefreshKeyNameText(SubRowData, SubKeyNameText);
		}
	}

	private void RefreshKeyNameText(KeySettingRowData rowData, UUIText? keyNameText)
	{
		if (keyNameText == null)
		{
			return;
		}
		string buttonTextId = rowData.ButtonTextId;
		if (buttonTextId != null && !StringUtils.IsBlank(buttonTextId))
		{
			LguiUtil.Instance.SetLocalTextNew(keyNameText, buttonTextId);
			return;
		}
		string linkString = "+";
		List<string> bothActionName = rowData.BothActionName;
		if (bothActionName != null && bothActionName.Count > 1)
		{
			linkString = "/";
		}
		string text = rowData.GetCurrentKeyNameRichText(InputControllerType, linkString);
		if (text.Length <= 0)
		{
			InputCombinationActionBinding? inputCombinationActionBinding = rowData.FindCombinationActionBinding();
			InputCombinationAxisBinding combinationAxisBinding = rowData.CombinationAxisBinding;
			InputActionBinding? actionBinding = rowData.ActionBinding;
			InputAxisBinding axisBinding = rowData.AxisBinding;
			List<string> list = new List<string>();
			actionBinding?.GetKeyNameListByBindingType(list, rowData.BindingType);
			List<string> list2 = new List<string>();
			axisBinding?.GetKeyNameListByBindingType(list2, rowData.BindingType);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			inputCombinationActionBinding?.GetKeyMapByBindingType(dictionary, rowData.BindingType);
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			combinationAxisBinding?.GetKeyMap(dictionary2, rowData.BindingType);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("ActionOrAxisName", rowData.GetActionOrAxisName());
			buffer[1] = ("IsActionOrAxis", rowData.IsActionOrAxis);
			buffer[2] = ("ActionBindingKeys", list);
			buffer[3] = ("AxisBindingKeys", list2);
			buffer[4] = ("combinationActionBindingKeyMap", dictionary);
			buffer[5] = ("combinationAxisBindingKeyMap", dictionary2);
			instance.Info((ELogModule)32, (ELogAuthor)10, "刷新按键设置项时，按键名称为空", (ReadOnlySpan<(string, object)>)buffer);
			LguiUtil.Instance.SetLocalTextNew(keyNameText, "NoneText");
		}
		else
		{
			if (rowData.ShowLongPress)
			{
				text = ConfigMultiTextLang.GetLocalTextNew("KeySetting_LongPress", (string)null) + " " + text;
			}
			keyNameText.SetText(text, true);
		}
	}

	private void RefreshDetailText()
	{
		KeySettingRowData keySettingRowData = KeySettingRowData;
		if (keySettingRowData == null || keySettingRowData.CanDisable)
		{
			UUISprite? sprite = GetSprite(5);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		string detailTextId = keySettingRowData.DetailTextId;
		if (StringUtils.IsEmpty(detailTextId))
		{
			UUISprite? sprite2 = GetSprite(5);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(false);
			}
			return;
		}
		UUISprite? sprite3 = GetSprite(5);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(4), detailTextId);
	}

	private void RefreshLock()
	{
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(KeySettingRowData?.IsLock ?? false);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			KeySettingRowData? keySettingRowData = KeySettingRowData;
			((UUISelectableComponent)extendToggle).SetSelfInteractive(keySettingRowData != null && !keySettingRowData.IsLock);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(11);
		if (extendToggle2 != null)
		{
			KeySettingRowData? subRowData = SubRowData;
			((UUISelectableComponent)extendToggle2).SetSelfInteractive(subRowData != null && !subRowData.IsLock);
		}
	}

	private void RefreshDisableButton()
	{
		KeySettingRowData keySettingRowData = KeySettingRowData;
		if (keySettingRowData == null)
		{
			return;
		}
		UUIButtonComponent? button = GetButton(9);
		AActor obj = ((button != null) ? ((UActorComponent)button).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		UUIItem val = ((obj2 != null) ? ((AUIBaseActor)obj2).GetUIItem() : null);
		if (val != null)
		{
			if (!keySettingRowData.CanDisable)
			{
				val.SetUIActive(false);
			}
			else if (keySettingRowData.IsLock)
			{
				val.SetUIActive(false);
			}
			else if (keySettingRowData.IsBothAction())
			{
				val.SetUIActive(false);
			}
			else if (keySettingRowData.OpenViewType != EKeySettingOpenViewType.None)
			{
				val.SetUIActive(false);
			}
			else
			{
				val.SetUIActive(true);
			}
		}
	}

	private void RefreshDetailItemVisible()
	{
		if (KeySettingRowData == null)
		{
			SetDetailItemVisible(bVisible: false);
		}
		else
		{
			SetDetailItemVisible(KeySettingRowData.IsExpandDetail);
		}
	}

	public void SetSelected(bool bSelected, KeySettingRowData? selectedData = null)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (bSelected && selectedData != null)
		{
			SetActiveRow(selectedData);
		}
		IsEditing = bSelected;
		bool flag = bSelected && SubRowData != null && ActiveRowData == SubRowData;
		bool flag2 = bSelected && !flag;
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(bSelected);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(flag2 ? 1 : 0), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(11);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!flag2);
		}
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIText? subKeyNameText = SubKeyNameText;
		if (subKeyNameText != null)
		{
			((UUIItem)subKeyNameText).SetUIActive(!flag);
		}
		UUIItem? subCursorItem = SubCursorItem;
		if (subCursorItem != null)
		{
			subCursorItem.SetUIActive(flag);
		}
		if (flag2)
		{
			LoopSequencePlayer?.PlayLevelSequenceByName("Loop");
		}
		else
		{
			LoopSequencePlayer?.StopCurrentSequence();
		}
		if (flag)
		{
			SubLoopSequencePlayer?.PlayLevelSequenceByName("Loop");
		}
		else
		{
			SubLoopSequencePlayer?.StopCurrentSequence();
		}
	}

	public void SetDetailItemVisible(bool bVisible)
	{
		UUIItem item = GetItem(3);
		if (KeySettingRowData == null)
		{
			item.SetUIActive(false);
			return;
		}
		KeySettingRowData keySettingRowData = KeySettingRowData;
		if (keySettingRowData == null || keySettingRowData.CanDisable || StringUtils.IsEmpty(keySettingRowData.DetailTextId))
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(bVisible);
		KeySettingRowData.IsExpandDetail = bVisible;
	}
}
