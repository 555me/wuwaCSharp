using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class InputCombinationActionKey
{
	public string ActionName = "";

	public string MainKeyName = "";

	public string SecondaryKeyName = "";

	public static InputCombinationActionKey New(string actionName, string mainKeyName, string secondaryKeyName)
	{
		return new InputCombinationActionKey
		{
			ActionName = actionName,
			MainKeyName = mainKeyName,
			SecondaryKeyName = secondaryKeyName
		};
	}

	public InputKey? GetMainKey()
	{
		return InputSettings.Instance.GetKey(MainKeyName);
	}

	public InputKey? GetSecondaryKey()
	{
		return InputSettings.Instance.GetKey(SecondaryKeyName);
	}

	public FInputActionKeyMapping MainKeyToUeInputActionKeyMapping()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		FName value = FNameUtil.GetDynamicFName(ActionName).Value;
		FName value2 = FNameUtil.GetDynamicFName(MainKeyName).Value;
		FKey key = new FKey
		{
			KeyName = value2
		};
		return new FInputActionKeyMapping
		{
			ActionName = value,
			Key = key
		};
	}

	public FInputActionKeyMapping SecondaryKeyToUeInputActionKeyMapping()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		FName value = FNameUtil.GetDynamicFName(ActionName).Value;
		FName value2 = FNameUtil.GetDynamicFName(SecondaryKeyName).Value;
		FKey key = new FKey
		{
			KeyName = value2
		};
		return new FInputActionKeyMapping
		{
			ActionName = value,
			Key = key
		};
	}
}
