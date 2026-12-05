using System;
using System.Collections.Generic;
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
	}

	private KeySettingRowData? KeySettingRowData;

	private EInputControllerType InputControllerType;

	private Action<KeySettingRowData, KeySettingRowKeyItem>? OnWaitInput;

	private LevelSequencePlayer? LoopSequencePlayer;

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
			(9, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action<EToggleState>(OnKeySetButtonClicked)),
			(9, new Action(OnDisableButtonClicked))
		};
	}

	private void OnKeySetButtonClicked(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && KeySettingRowData != null)
		{
			OnWaitInput?.Invoke(KeySettingRowData, this);
		}
	}

	private void OnDisableButtonClicked()
	{
		if (KeySettingRowData != null && !KeySettingRowData.IsBothAction() && KeySettingRowData.OpenViewType == EKeySettingOpenViewType.None)
		{
			Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "按下清空按键按钮，清空此输入按键", new ReadOnlySpan<(string, object)>(("ActionOrAxisName", (object)KeySettingRowData.GetActionOrAxisName())));
			KeySettingRowData.DisableKey(InputControllerType);
			RefreshKeyNameText();
			InputSettings.Instance.SaveKeyMappings();
		}
	}

	protected override void OnStart()
	{
		LoopSequencePlayer = new LevelSequencePlayer(GetItem(8));
	}

	protected override void OnBeforeDestroy()
	{
		ClearData();
		OnWaitInput = null;
		LoopSequencePlayer?.Clear();
		LoopSequencePlayer = null;
	}

	public void ClearData()
	{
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
			KeySettingRowData = keySettingRowData;
			InputControllerType = inputControllerType;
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
		string buttonTextId = KeySettingRowData.ButtonTextId;
		if (buttonTextId != null && !StringUtils.IsBlank(buttonTextId))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), buttonTextId);
			return;
		}
		string linkString = "+";
		List<string> bothActionName = KeySettingRowData.BothActionName;
		if (bothActionName != null && bothActionName.Count > 1)
		{
			linkString = "/";
		}
		string currentKeyNameRichText = KeySettingRowData.GetCurrentKeyNameRichText(InputControllerType, linkString);
		if (currentKeyNameRichText.Length <= 0)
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
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "NoneText");
		}
		else
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(currentKeyNameRichText, true);
			}
		}
	}

	private void RefreshDetailText()
	{
		if (KeySettingRowData.CanDisable)
		{
			UUISprite? sprite = GetSprite(5);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		string detailTextId = KeySettingRowData.DetailTextId;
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
		bool isLock = KeySettingRowData.IsLock;
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isLock);
		}
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!isLock);
		}
	}

	private void RefreshDisableButton()
	{
		if (KeySettingRowData == null)
		{
			return;
		}
		UUIButtonComponent? button = GetButton(9);
		AActor obj = ((button != null) ? ((UActorComponent)button).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		UUIItem val = ((obj2 != null) ? ((AUIBaseActor)obj2).GetUIItem() : null);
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

	public void SetSelected(bool bSelected)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(bSelected);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(bSelected ? 1 : 0), false, false, false);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!bSelected);
		}
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(bSelected);
		}
		if (bSelected)
		{
			LoopSequencePlayer.PlayLevelSequenceByName("Loop");
		}
		else
		{
			LoopSequencePlayer.StopCurrentSequence();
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
		if (StringUtils.IsEmpty(KeySettingRowData.DetailTextId))
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(bVisible);
		KeySettingRowData.IsExpandDetail = bVisible;
	}
}
