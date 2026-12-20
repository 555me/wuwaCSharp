using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.SkillButtonUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class CombineKeyItem : KeyItemBase
{
	private enum EChildType
	{
		KeyTextureMain,
		AddText,
		KeyTextureSub
	}

	private string SubKeyName = string.Empty;

	private string? SubKeyTexturePath;

	private bool IsHideMainKey;

	private bool IsCombineKey;

	private bool IsIdleAction;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public override void Reset()
	{
		base.Reset();
		SubKeyTexturePath = null;
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		EventSystem.Instance.Add(EEventName.BattleUiSwitchInteractStateChanged, (Action)OnSwitchInteractStateChanged);
		EventSystem.Instance.Add(EEventName.OnActionKeyChanged, (Delegate)new Action<string>(OnSwitchInteractActionKeyChanged));
	}

	protected override void RemoveEvents()
	{
		base.RemoveEvents();
		EventSystem.Instance.Remove(EEventName.BattleUiSwitchInteractStateChanged, (Action)OnSwitchInteractStateChanged);
		EventSystem.Instance.Remove(EEventName.OnActionKeyChanged, (Delegate)new Action<string>(OnSwitchInteractActionKeyChanged));
	}

	private void OnSwitchInteractActionKeyChanged(string actionName)
	{
		if (actionName == "通用交互" && RootItem != null && ((UnrealObject)RootItem).IsValid())
		{
			OnSwitchInteractStateChanged();
		}
	}

	private void OnSwitchInteractStateChanged()
	{
		if (Info.Instance.IsInGamepad() && (ActionName == "幻象1" || ActionName == "载具探索工具"))
		{
			RefreshAction(ActionName);
		}
	}

	protected override UUIText? GetKeyText()
	{
		return null;
	}

	protected override UUITexture? GetKeyTexture()
	{
		return GetTexture(0);
	}

	public override void RefreshAction(string actionName)
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		if (ActionName != actionName)
		{
			UnBindAction();
			ActionName = actionName;
			AxisName = null;
			BindAction();
		}
		if (CheckGamepadSwitchInteract())
		{
			return;
		}
		InputCombinationActionBinding combinationActionBindingByActionName = InputSettingsManager.Instance.GetCombinationActionBindingByActionName(ActionName);
		if (combinationActionBindingByActionName != null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			combinationActionBindingByActionName.GetCurrentPlatformKeyNameMap(dictionary);
			using Dictionary<string, string>.Enumerator enumerator = dictionary.GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<string, string> current = enumerator.Current;
				string key = current.Key;
				string value = current.Value;
				RefreshKey(InputSettings.Instance.GetKey(key));
				RefreshSubKey(InputSettings.Instance.GetKey(value));
				((UUIItem)GetTexture(2)).SetUIActive(true);
				((UUIItem)GetText(1)).SetUIActive(!IsHideMainKey);
				((UUIItem)GetKeyTexture()).SetUIActive(!IsHideMainKey);
				IsCombineKey = true;
				IsIdleAction = true;
				return;
			}
		}
		IsCombineKey = false;
		((UUIItem)GetTexture(2)).SetUIActive(false);
		((UUIItem)GetText(1)).SetUIActive(false);
		((UUIItem)GetKeyTexture()).SetUIActive(!IsHideMainKey);
		InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding(ActionName);
		bool? flag;
		if (actionBinding == null)
		{
			flag = null;
		}
		else
		{
			Nullable actionMappingConfig = actionBinding.GetActionMappingConfig();
			if (!actionMappingConfig.HasValue)
			{
				flag = null;
			}
			else
			{
				ActionMapping valueOrDefault = actionMappingConfig.GetValueOrDefault();
				flag = valueOrDefault.IsIdleAction;
			}
		}
		bool? flag2 = flag;
		IsIdleAction = flag2 == true;
		if (actionBinding != null)
		{
			base.RefreshAction(actionName);
		}
	}

	private bool CheckGamepadSwitchInteract()
	{
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInGamepad() && (ActionName == "幻象1" || ActionName == "载具探索工具"))
		{
			SkillButtonUiGamepadDataBase? gamepadData = SkillButtonUiModel.Instance.GamepadData;
			if (gamepadData != null && gamepadData.SwitchInteractData.State == EGamepadSwitchInteractState.Explore)
			{
				InputCombinationActionBinding combinationActionBindingByActionName = InputSettingsManager.Instance.GetCombinationActionBindingByActionName("通用交互");
				if (combinationActionBindingByActionName != null)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					combinationActionBindingByActionName.GetCurrentPlatformKeyNameMap(dictionary);
					using Dictionary<string, string>.Enumerator enumerator = dictionary.GetEnumerator();
					if (enumerator.MoveNext())
					{
						KeyValuePair<string, string> current = enumerator.Current;
						string key = current.Key;
						string value = current.Value;
						RefreshKey(InputSettings.Instance.GetKey(key));
						RefreshSubKey(InputSettings.Instance.GetKey(value));
						((UUIItem)GetTexture(2)).SetUIActive(true);
						((UUIItem)GetText(1)).SetUIActive(!IsHideMainKey);
						((UUIItem)GetKeyTexture()).SetUIActive(!IsHideMainKey);
						IsCombineKey = true;
						IsIdleAction = true;
						return true;
					}
				}
				IsCombineKey = false;
				((UUIItem)GetTexture(2)).SetUIActive(false);
				((UUIItem)GetText(1)).SetUIActive(false);
				((UUIItem)GetKeyTexture()).SetUIActive(!IsHideMainKey);
				InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding("通用交互");
				bool? flag;
				if (actionBinding == null)
				{
					flag = null;
				}
				else
				{
					Nullable actionMappingConfig = actionBinding.GetActionMappingConfig();
					if (!actionMappingConfig.HasValue)
					{
						flag = null;
					}
					else
					{
						ActionMapping valueOrDefault = actionMappingConfig.GetValueOrDefault();
						flag = valueOrDefault.IsIdleAction;
					}
				}
				bool? flag2 = flag;
				IsIdleAction = flag2 == true;
				InputKey inputKey = actionBinding?.GetCurrentPlatformKey();
				if (inputKey != null)
				{
					RefreshKey(inputKey);
					return true;
				}
			}
		}
		return false;
	}

	public void RefreshSubKey(InputKey key)
	{
		string keyName = key.GetKeyName();
		if (SubKeyName == keyName)
		{
			return;
		}
		string keyTexturePath = key.GetKeyIconPath();
		if (!string.IsNullOrEmpty(keyTexturePath))
		{
			UUITexture keyTexture = GetTexture(2);
			((UUIItem)keyTexture).SetUIActive(false);
			SubKeyTexturePath = keyTexturePath;
			SetTextureByPath(keyTexturePath, keyTexture, null, (bool _) =>
			{
				if (!(SubKeyTexturePath != keyTexturePath))
				{
					((UUITextureBase)keyTexture).SetSizeFromTexture();
					((UUIItem)keyTexture).SetUIActive(true);
				}
			});
		}
		SubKeyName = keyName;
	}

	public void HideMainKey(bool bHide)
	{
		if (IsHideMainKey != bHide)
		{
			IsHideMainKey = bHide;
			((UUIItem)GetText(1)).SetUIActive(!IsHideMainKey && IsCombineKey);
			((UUIItem)GetKeyTexture()).SetUIActive(!IsHideMainKey || !IsCombineKey);
		}
	}

	protected override void OnSetGray()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(0);
		bool isGray = IsGray;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(isGray, ref val);
		UUITexture texture2 = GetTexture(2);
		bool isGray2 = IsGray;
		val = ((UUIItem)texture2).changeColor;
		((UUIItem)texture2).SetChangeColor(isGray2, ref val);
	}

	public string? GetKeyName()
	{
		return KeyName;
	}

	public bool GetIsIdleAction()
	{
		return IsIdleAction;
	}
}
