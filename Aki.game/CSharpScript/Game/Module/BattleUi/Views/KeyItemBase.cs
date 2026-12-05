using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public abstract class KeyItemBase : UiPanelBase
{
	protected string? ActionName;

	protected string? AxisName;

	private string? CustomKeyName;

	protected string? KeyName;

	protected string? KeyTexturePath;

	protected bool IsEnable;

	protected bool IsGray;

	private const float DISABLE_ALPHA = 0.2f;

	protected override void OnStartImplement()
	{
		AddEvents();
	}

	protected override void OnBeforeDestroyImplement()
	{
		UnBindAction();
		RemoveEvents();
		Reset();
	}

	public virtual void Reset()
	{
		CustomKeyName = null;
		KeyName = null;
		ActionName = null;
		AxisName = null;
		KeyTexturePath = null;
	}

	public void SetCustomKeyName(string keyName)
	{
		CustomKeyName = keyName;
	}

	public virtual void RefreshAction(string actionName)
	{
		UnBindAction();
		ActionName = actionName;
		AxisName = null;
		if (!string.IsNullOrEmpty(CustomKeyName))
		{
			RefreshKey(InputSettings.Instance.GetKey(CustomKeyName));
		}
		else
		{
			InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding(ActionName);
			if (actionBinding == null)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "[KeyItem]刷新按键图标时找不到对应Action", new ReadOnlySpan<(string, object)>(("actionName", (object)ActionName)));
				return;
			}
			InputKey currentPlatformKey = actionBinding.GetCurrentPlatformKey();
			if (currentPlatformKey == null)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "[KeyItem]刷新按键图标时Action没有对应按键", new ReadOnlySpan<(string, object)>(("actionName", (object)ActionName)));
				return;
			}
			RefreshKey(currentPlatformKey);
		}
		BindAction();
	}

	public virtual void RefreshAxis(string axisName)
	{
		UnBindAction();
		AxisName = axisName;
		ActionName = null;
		if (!string.IsNullOrEmpty(CustomKeyName))
		{
			RefreshKey(InputSettings.Instance.GetKey(CustomKeyName));
			return;
		}
		InputAxisBinding axisBinding = InputSettingsManager.Instance.GetAxisBinding(axisName);
		if (axisBinding != null)
		{
			InputAxisKey currentPlatformKey = axisBinding.GetCurrentPlatformKey();
			if (currentPlatformKey != null)
			{
				RefreshKey(currentPlatformKey.GetKey());
			}
		}
	}

	protected void BindAction()
	{
		if (!StringUtils.IsEmpty(ActionName))
		{
			InputDistributeController.Instance.BindAction(ActionName, OnInputActionInternal);
		}
	}

	protected void UnBindAction()
	{
		if (!StringUtils.IsEmpty(ActionName))
		{
			InputDistributeController.Instance.UnBindAction(ActionName, OnInputActionInternal);
		}
	}

	protected virtual void AddEvents()
	{
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		EventSystem.Instance.Add(EEventName.OnActionKeyChanged, (Delegate)new Action<string>(OnActionKeyChanged));
		EventSystem.Instance.Add(EEventName.OnAxisKeyChanged, (Delegate)new Action<string>(OnAxisKeyChanged));
	}

	protected virtual void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		EventSystem.Instance.Remove(EEventName.OnActionKeyChanged, (Delegate)new Action<string>(OnActionKeyChanged));
		EventSystem.Instance.Remove(EEventName.OnAxisKeyChanged, (Delegate)new Action<string>(OnAxisKeyChanged));
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (RootItem != null && ((UnrealObject)RootItem).IsValid())
		{
			if (!StringUtils.IsEmpty(ActionName))
			{
				RefreshAction(ActionName);
			}
			else if (!StringUtils.IsEmpty(AxisName))
			{
				RefreshAxis(AxisName);
			}
		}
	}

	private void OnActionKeyChanged(string actionName)
	{
		if (RootItem != null && ((UnrealObject)RootItem).IsValid() && !StringUtils.IsEmpty(ActionName) && ActionName == actionName)
		{
			RefreshAction(ActionName);
		}
	}

	private void OnAxisKeyChanged(string axisName)
	{
		if (RootItem != null && ((UnrealObject)RootItem).IsValid() && !StringUtils.IsEmpty(AxisName) && AxisName == axisName)
		{
			RefreshAxis(AxisName);
		}
	}

	private void OnInputActionInternal(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		OnInputAction(actionName, actionType);
	}

	protected virtual void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType)
	{
	}

	public void RefreshKey(InputKey key)
	{
		string keyName = key.GetKeyName();
		string keyIconPath = key.GetKeyIconPath();
		if (!(KeyName == keyName) || !(KeyTexturePath == keyIconPath))
		{
			if (StringUtils.IsEmpty(keyIconPath))
			{
				SetKeyText(keyName);
			}
			else
			{
				SetKeyTexture(keyIconPath);
			}
			KeyName = keyName;
		}
	}

	public void RefreshKeyByName(string keyName)
	{
		InputKey key = InputSettings.Instance.GetKey(keyName);
		if (key != null)
		{
			RefreshKey(key);
		}
	}

	public void SetKeyText(string keyName)
	{
		UUIText keyText = GetKeyText();
		UUITexture? keyTexture = GetKeyTexture();
		if (keyTexture != null)
		{
			((UUIItem)keyTexture).SetUIActive(false);
		}
		if (keyText != null)
		{
			if (StringUtils.IsEmpty(keyName))
			{
				((UUIItem)keyText).SetUIActive(false);
				return;
			}
			keyText.SetText(keyName, true);
			((UUIItem)keyText).SetUIActive(true);
		}
	}

	public void SetLocalText(string textTableId, params object[] args)
	{
		UUIText keyText = GetKeyText();
		UUITexture? keyTexture = GetKeyTexture();
		if (keyTexture != null)
		{
			((UUIItem)keyTexture).SetUIActive(false);
		}
		if (keyText != null)
		{
			if (StringUtils.IsEmpty(textTableId))
			{
				((UUIItem)keyText).SetUIActive(false);
				return;
			}
			LguiUtil.Instance.SetLocalText(keyText, textTableId, args);
			((UUIItem)keyText).SetUIActive(true);
		}
	}

	private void SetKeyTexture(string keyTexturePath)
	{
		UUIText? keyText = GetKeyText();
		if (keyText != null)
		{
			((UUIItem)keyText).SetUIActive(false);
		}
		UUITexture keyTexture = GetKeyTexture();
		if (keyTexture == null)
		{
			return;
		}
		((UUIItem)keyTexture).SetUIActive(false);
		if (StringUtils.IsEmpty(keyTexturePath))
		{
			return;
		}
		KeyTexturePath = keyTexturePath;
		SetTextureByPath(keyTexturePath, keyTexture, null, (bool _) =>
		{
			if (!(KeyTexturePath != keyTexturePath))
			{
				((UUITextureBase)keyTexture).SetSizeFromTexture();
				((UUIItem)keyTexture).SetUIActive(true);
			}
		});
	}

	public void SetEnable(bool bEnable, bool bForce = false)
	{
		if (IsEnable != bEnable || bForce)
		{
			if (bEnable)
			{
				RootItem.SetAlpha(1f);
			}
			else
			{
				RootItem.SetAlpha(0.2f);
			}
			IsEnable = bEnable;
		}
	}

	public void SetGray(bool bIsGray)
	{
		if (IsGray != bIsGray)
		{
			IsGray = bIsGray;
			OnSetGray();
		}
	}

	protected virtual void OnSetGray()
	{
	}

	protected abstract UUIText? GetKeyText();

	protected abstract UUITexture? GetKeyTexture();
}
