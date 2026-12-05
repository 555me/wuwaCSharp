using System.Collections.Generic;
using CSharpScript.Launcher.InputDevice;
using CSharpScript.Launcher.PlayerInput;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixListenDeviceSwitchText
{
	protected string CurrentTextId = "";

	protected List<string> CurrentArgs = new List<string>();

	protected UUIText UiText;

	protected Dictionary<string, (string, actionMappings)> GamepadDataMap;

	public HotFixListenDeviceSwitchText(UUIText uiText, Dictionary<string, (string, actionMappings)> gamepadDataMap)
	{
		UiText = uiText;
		GamepadDataMap = gamepadDataMap;
	}

	private void SetGamepadText(string textId, actionMappings actionName)
	{
		if (HotPatchInputDefine.Instance.gamepadActionInputMap.TryGetValue(actionName.ToString(), out var value) && HotPatchInputDefine.Instance.gamepadKeyPathMap.TryGetValue(value, out IKeyPath value2))
		{
			string text = null;
			if (CSharpScript.Launcher.InputDevice.InputDevice.Instance.IsXboxGamepad() && value2.XBox != null)
			{
				text = value2.XBox;
			}
			else if (CSharpScript.Launcher.InputDevice.InputDevice.Instance.IsPsGamepad())
			{
				text = value2.Ps;
			}
			if (text != null)
			{
				UiText.SetRichText(true);
				HotFixManager.SetLocalText(UiText, textId, "<texture=" + text + ">");
			}
		}
	}

	private void RefreshText(EInputControllerType a, EInputControllerType b)
	{
		if (CurrentTextId != null && !(CurrentTextId == ""))
		{
			SetLocalText(CurrentTextId, CurrentArgs.ToArray());
		}
	}

	public void AddGamepadChange()
	{
		CSharpScript.Launcher.InputDevice.InputDevice.Instance.RegisterInputChangeDelegate(RefreshText);
	}

	public void RemoveGamepadChange()
	{
		CSharpScript.Launcher.InputDevice.InputDevice.Instance.UnRegisterInputChangeDelegate(RefreshText);
	}

	public void SetLocalText(string textId, params string[] args)
	{
		CurrentTextId = textId;
		CurrentArgs.Clear();
		CurrentArgs.AddRange(args);
		if (!GamepadDataMap.TryGetValue(textId, out (string, actionMappings) value) || !CSharpScript.Launcher.InputDevice.InputDevice.Instance.IsInGamepad())
		{
			HotFixManager.SetLocalText(UiText, textId, args);
		}
		else
		{
			SetGamepadText(value.Item1, value.Item2);
		}
	}

	public void SetEmptyText()
	{
		CurrentTextId = "";
		CurrentArgs.Clear();
		UiText.SetText("", true);
	}

	public void SetUiActive(bool isActive)
	{
		((UUIItem)UiText).SetUIActive(isActive);
	}
}
