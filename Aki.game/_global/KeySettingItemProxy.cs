using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.KeySetting;
using CSharpScript.Game.Module.Menu;
using UnrealEngine;

public class KeySettingItemProxy
{
	private KeySettingRowData? KeySettingRowData;

	private EInputControllerType InputControllerType;

	private LevelSequencePlayer? LoopSequencePlayer;

	private readonly IKeySettingItem Item;

	public KeySettingItemProxy(IKeySettingItem item)
	{
		Item = item;
	}

	public void OnStart()
	{
		Item.GetKeySetToggle().OnStateChange.Add((Action<EToggleState>)OnKeySetButtonClicked);
		UUIButtonComponent cancelButton = Item.GetCancelButton();
		if (cancelButton != null)
		{
			cancelButton.OnClickCallBack.Bind((Action)OnCancelButtonClicked);
		}
		LoopSequencePlayer = new LevelSequencePlayer(Item.GetCursorItem());
		KeySettingViewModel.AddOnKeySelectedDelegate(OnKeySelected);
		KeySettingViewModel.AddOnKeyChangeDelegate(OnKeyChange);
	}

	public void OnBeforeDestroy()
	{
		Item.GetKeySetToggle().OnStateChange.Remove((Action<EToggleState>)OnKeySetButtonClicked);
		UUIButtonComponent cancelButton = Item.GetCancelButton();
		if (cancelButton != null)
		{
			((FScriptDelegate)cancelButton.OnClickCallBack).Unbind();
		}
		KeySettingViewModel.RemoveOnKeySelectedDelegate(OnKeySelected);
		KeySettingViewModel.RemoveOnKeyChangeDelegate(OnKeyChange);
		LoopSequencePlayer?.Clear();
	}

	public void SetDetailItemVisible(bool bVisible)
	{
		UUIItem detailUiItem = Item.GetDetailUiItem();
		if (detailUiItem != null)
		{
			if (KeySettingRowData == null)
			{
				detailUiItem.SetUIActive(false);
				return;
			}
			if (StringUtils.IsEmpty(KeySettingRowData.DetailTextId))
			{
				detailUiItem.SetUIActive(false);
				return;
			}
			detailUiItem.SetUIActive(bVisible);
			KeySettingRowData.IsExpandDetail = bVisible;
		}
	}

	public void Refresh(KeySettingRowData data, EInputControllerType inputControllerType)
	{
		KeySettingRowData = data;
		InputControllerType = inputControllerType;
		RefreshTitleText();
		RefreshKeyNameText();
		RefreshDetailText();
		RefreshLock();
		RefreshDisableButton();
	}

	private void RefreshTitleText()
	{
		UUIText titleUiText = Item.GetTitleUiText();
		string settingName = KeySettingRowData.GetSettingName();
		if (StringUtils.IsEmpty(settingName))
		{
			titleUiText.SetText(KeySettingRowData.GetActionOrAxisName(), true);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(titleUiText, settingName);
		}
	}

	private void RefreshKeyNameText()
	{
		string buttonTextId = KeySettingRowData.ButtonTextId;
		if (buttonTextId != null && !StringUtils.IsBlank(buttonTextId))
		{
			LguiUtil.Instance.SetLocalTextNew(Item.GetKeyNameUiText(), buttonTextId);
			return;
		}
		string linkString = "+";
		List<string> bothActionName = KeySettingRowData.BothActionName;
		if (bothActionName != null && bothActionName.Count > 1)
		{
			linkString = "/";
		}
		string text = KeySettingRowData.GetCurrentKeyNameRichText(InputControllerType, linkString);
		if (text == null || text.Length <= 0)
		{
			InputCombinationActionBinding? inputCombinationActionBinding = KeySettingRowData.FindCombinationActionBinding();
			InputCombinationAxisBinding combinationAxisBinding = KeySettingRowData.CombinationAxisBinding;
			InputActionBinding? actionBinding = KeySettingRowData.ActionBinding;
			InputAxisBinding axisBinding = KeySettingRowData.AxisBinding;
			List<string> list = new List<string>();
			actionBinding?.GetKeyNameListByBindingType(list, KeySettingRowData.BindingType);
			List<string> list2 = new List<string>();
			axisBinding?.GetKeyNameListByBindingType(list2, KeySettingRowData.BindingType);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			inputCombinationActionBinding?.GetKeyMapByBindingType(dictionary, KeySettingRowData.BindingType);
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			combinationAxisBinding?.GetKeyMap(dictionary2, KeySettingRowData.BindingType);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("ActionOrAxisName", KeySettingRowData.GetActionOrAxisName());
			buffer[1] = ("IsActionOrAxis", KeySettingRowData.IsActionOrAxis);
			buffer[2] = ("ActionBindingKeys", list);
			buffer[3] = ("AxisBindingKeys", list2);
			buffer[4] = ("combinationActionBindingKeyMap", dictionary);
			buffer[5] = ("combinationAxisBindingKeyMap", dictionary2);
			instance.Info((ELogModule)32, (ELogAuthor)10, "刷新按键设置项时，按键名称为空", (ReadOnlySpan<(string, object)>)buffer);
			LguiUtil.Instance.SetLocalTextNew(Item.GetKeyNameUiText(), "NoneText");
		}
		else
		{
			if (KeySettingRowData.ShowLongPress)
			{
				text = ConfigMultiTextLang.GetLocalTextNew("KeySetting_LongPress", (string)null) + " " + text;
			}
			Item.GetKeyNameUiText().SetText(text, true);
		}
	}

	private void RefreshDetailText()
	{
		if (Item.GetDetailUiItem() == null || Item.GetDetailUiText() == null || Item.GetDetailSprite() == null)
		{
			return;
		}
		if (KeySettingRowData.CanDisable)
		{
			((UUIItem)Item.GetDetailSprite()).SetUIActive(false);
			return;
		}
		string detailTextId = KeySettingRowData.DetailTextId;
		if (StringUtils.IsEmpty(detailTextId))
		{
			((UUIItem)Item.GetDetailSprite()).SetUIActive(false);
			return;
		}
		((UUIItem)Item.GetDetailSprite()).SetUIActive(true);
		LguiUtil.Instance.SetLocalTextNew(Item.GetDetailUiText(), detailTextId);
	}

	private void RefreshLock()
	{
		if (Item.GetLockSprite() != null)
		{
			bool isLock = KeySettingRowData.IsLock;
			((UUIItem)Item.GetLockSprite()).SetUIActive(isLock);
			((UUISelectableComponent)Item.GetKeySetToggle()).SetSelfInteractive(!isLock);
		}
	}

	private void RefreshDisableButton()
	{
		if (KeySettingRowData == null)
		{
			return;
		}
		UUIButtonComponent cancelButton = Item.GetCancelButton();
		if (cancelButton == null)
		{
			return;
		}
		AActor owner = ((UActorComponent)cancelButton).GetOwner();
		AActor obj = ((owner is AUIBaseActor) ? owner : null);
		UUIItem val = ((obj != null) ? ((AUIBaseActor)obj).GetUIItem() : null);
		if (val != null)
		{
			if (!KeySettingRowData.CanDisable)
			{
				val.SetUIActive(false);
			}
			else if (KeySettingRowData.IsLock)
			{
				val.SetUIActive(false);
			}
			else if (KeySettingRowData.IsBothAction())
			{
				val.SetUIActive(false);
			}
			else if (KeySettingRowData.OpenViewType != EKeySettingOpenViewType.None)
			{
				val.SetUIActive(false);
			}
			else
			{
				val.SetUIActive(true);
			}
		}
	}

	private void OnKeySetButtonClicked(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && KeySettingRowData != null)
		{
			KeySettingViewModel.WaitKeySetting(KeySettingRowData, Item);
		}
	}

	private void OnCancelButtonClicked()
	{
		if (KeySettingRowData != null && !KeySettingRowData.IsBothAction() && KeySettingRowData.OpenViewType == EKeySettingOpenViewType.None)
		{
			Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "按下清空按键按钮，清空此输入按键", new ReadOnlySpan<(string, object)>(("ActionOrAxisName", (object)KeySettingRowData.GetActionOrAxisName())));
			KeySettingRowData.DisableKey(InputControllerType);
			RefreshKeyNameText();
			InputSettings.Instance.SaveKeyMappings();
		}
	}

	private void OnKeySelected(KeySettingRowData? data)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		UUISprite selectSprite = Item.GetSelectSprite();
		if (KeySettingRowData != null && selectSprite != null)
		{
			bool flag = KeySettingRowData == data;
			((UUIItem)selectSprite).SetUIActive(flag);
			Item.GetKeySetToggle().SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
			((UUIItem)Item.GetKeyNameUiText()).SetUIActive(!flag);
			Item.GetCursorItem().SetUIActive(flag);
			if (flag)
			{
				LoopSequencePlayer?.PlayLevelSequenceByName("Loop".ToString());
			}
			else
			{
				LoopSequencePlayer?.StopCurrentSequence();
			}
		}
	}

	private void OnKeyChange(KeySettingRowData data, EInputControllerType inputControllerType)
	{
		if (data == KeySettingRowData)
		{
			Refresh(data, KeySettingViewModel.InputControllerType);
		}
	}
}
