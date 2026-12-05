using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class InputActionKey
{
	public string ActionName = "";

	public bool IsAlt;

	public bool IsCmd;

	public bool IsCtrl;

	public bool IsShift;

	public string KeyName = "";

	public FName UeActionName;

	public FName UeKeyName;

	public FKey UeKey;

	public FInputActionKeyMapping UeInputActionKeyMapping;

	public void CreateUeData()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		UeActionName = FNameUtil.GetCheckDynamicFName(ActionName);
		UeKeyName = FNameUtil.GetCheckDynamicFName(KeyName);
		UeKey = new FKey
		{
			KeyName = UeKeyName
		};
		UeInputActionKeyMapping = new FInputActionKeyMapping
		{
			ActionName = UeActionName,
			bShift = IsShift,
			bCtrl = IsCtrl,
			bAlt = IsAlt,
			bCmd = IsCmd,
			Key = UeKey
		};
	}

	public static InputActionKey New(string actionName, bool bShift, bool bCtrl, bool bAlt, bool bCmd, string keyName)
	{
		InputActionKey inputActionKey = new InputActionKey();
		inputActionKey.ActionName = actionName;
		inputActionKey.IsShift = bShift;
		inputActionKey.IsCtrl = bCtrl;
		inputActionKey.IsAlt = bAlt;
		inputActionKey.IsCmd = bCmd;
		inputActionKey.KeyName = keyName;
		inputActionKey.CreateUeData();
		return inputActionKey;
	}

	public static InputActionKey NewByInputActionKeyMapping(FInputActionKeyMapping inputActionKeyMapping)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		InputActionKey inputActionKey = new InputActionKey();
		inputActionKey.ActionName = ((object)inputActionKeyMapping.ActionName/*cast due to constrained. prefix*/).ToString();
		inputActionKey.IsShift = inputActionKeyMapping.bShift;
		inputActionKey.IsCtrl = inputActionKeyMapping.bCtrl;
		inputActionKey.IsAlt = inputActionKeyMapping.bAlt;
		inputActionKey.IsCmd = inputActionKeyMapping.bCmd;
		inputActionKey.KeyName = ((object)inputActionKeyMapping.Key.KeyName/*cast due to constrained. prefix*/).ToString();
		inputActionKey.CreateUeData();
		return inputActionKey;
	}

	public static void Refresh(InputActionKey inputActionKey, string actionName, bool bShift, bool bCtrl, bool bAlt, bool bCmd, string keyName)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		inputActionKey.ActionName = actionName;
		inputActionKey.IsShift = bShift;
		inputActionKey.IsCtrl = bCtrl;
		inputActionKey.IsAlt = bAlt;
		inputActionKey.IsCmd = bCmd;
		inputActionKey.KeyName = keyName;
		inputActionKey.UeActionName = FNameUtil.GetCheckDynamicFName(actionName);
		inputActionKey.UeKeyName = FNameUtil.GetCheckDynamicFName(keyName);
		inputActionKey.UeKey.KeyName = inputActionKey.UeKeyName;
		inputActionKey.UeInputActionKeyMapping.ActionName = inputActionKey.UeActionName;
		inputActionKey.UeInputActionKeyMapping.bShift = bShift;
		inputActionKey.UeInputActionKeyMapping.bCtrl = bCtrl;
		inputActionKey.UeInputActionKeyMapping.bAlt = bAlt;
		inputActionKey.UeInputActionKeyMapping.bCmd = bCmd;
		inputActionKey.UeInputActionKeyMapping.Key = inputActionKey.UeKey;
	}

	public FInputActionKeyMapping ToUeInputActionKeyMapping()
	{
		return UeInputActionKeyMapping;
	}

	public InputKey? GetKey()
	{
		return InputSettings.Instance.GetKey(KeyName);
	}

	public string GetKeyIconPath()
	{
		InputKey key = GetKey();
		if (key == null)
		{
			return string.Empty;
		}
		return key.GetKeyIconPath();
	}

	public bool IsEqual(FInputActionKeyMapping inputActionKeyMapping)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (ActionName == ((object)inputActionKeyMapping.ActionName/*cast due to constrained. prefix*/).ToString() && KeyName == ((object)inputActionKeyMapping.Key.KeyName/*cast due to constrained. prefix*/).ToString() && IsAlt == inputActionKeyMapping.bAlt && IsCmd == inputActionKeyMapping.bCmd && IsCtrl == inputActionKeyMapping.bCtrl)
		{
			return IsShift == inputActionKeyMapping.bShift;
		}
		return false;
	}
}
