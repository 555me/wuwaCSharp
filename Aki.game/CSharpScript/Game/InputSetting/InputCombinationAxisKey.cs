using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class InputCombinationAxisKey
{
	public string AxisName = "";

	public string MainKeyName = "";

	public string SecondaryKeyName = "";

	public float Scale;

	public static InputCombinationAxisKey New(string axisName, string mainKeyName, string secondaryKeyName, float scale)
	{
		return new InputCombinationAxisKey
		{
			AxisName = axisName,
			MainKeyName = mainKeyName,
			SecondaryKeyName = secondaryKeyName,
			Scale = scale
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
		FName value = FNameUtil.GetDynamicFName(AxisName).Value;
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

	public FInputAxisKeyMapping SecondaryKeyToUeInputActionKeyMapping()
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		FName value = FNameUtil.GetDynamicFName(AxisName).Value;
		FName value2 = FNameUtil.GetDynamicFName(SecondaryKeyName).Value;
		FKey key = new FKey
		{
			KeyName = value2
		};
		return new FInputAxisKeyMapping
		{
			AxisName = value,
			Scale = Scale,
			Key = key
		};
	}
}
