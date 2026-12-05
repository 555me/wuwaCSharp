using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class InputAxisKey
{
	public string AxisName = "";

	public float Scale;

	public string KeyName = "";

	public FName UeAxisName;

	public FName UeKeyName;

	public FKey UeKey;

	public FInputAxisKeyMapping UeInputAxisKeyMapping;

	public void CreateUeData()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		UeAxisName = FNameUtil.GetDynamicFName(AxisName).Value;
		UeKeyName = FNameUtil.GetDynamicFName(KeyName).Value;
		UeKey = new FKey
		{
			KeyName = UeKeyName
		};
		UeInputAxisKeyMapping = new FInputAxisKeyMapping
		{
			AxisName = UeAxisName,
			Scale = Scale,
			Key = UeKey
		};
	}

	public static InputAxisKey New(string axisName, float scale, string keyName)
	{
		InputAxisKey inputAxisKey = new InputAxisKey();
		inputAxisKey.AxisName = axisName;
		inputAxisKey.Scale = scale;
		inputAxisKey.KeyName = keyName;
		inputAxisKey.CreateUeData();
		return inputAxisKey;
	}

	public static InputAxisKey NewByInputAxisKeyMapping(FInputAxisKeyMapping inputAxisKeyMapping)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		InputAxisKey inputAxisKey = new InputAxisKey();
		inputAxisKey.AxisName = ((object)inputAxisKeyMapping.AxisName/*cast due to constrained. prefix*/).ToString();
		inputAxisKey.Scale = inputAxisKeyMapping.Scale;
		inputAxisKey.KeyName = ((object)inputAxisKeyMapping.Key.KeyName/*cast due to constrained. prefix*/).ToString();
		inputAxisKey.CreateUeData();
		return inputAxisKey;
	}

	public static void Refresh(InputAxisKey inputAxisKey, string axisName, float scale, string keyName)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		inputAxisKey.AxisName = axisName;
		inputAxisKey.Scale = scale;
		inputAxisKey.KeyName = keyName;
		inputAxisKey.UeAxisName = FNameUtil.GetDynamicFName(axisName).Value;
		inputAxisKey.UeKeyName = FNameUtil.GetDynamicFName(keyName).Value;
		inputAxisKey.UeKey.KeyName = inputAxisKey.UeKeyName;
		inputAxisKey.UeInputAxisKeyMapping.AxisName = inputAxisKey.UeAxisName;
		inputAxisKey.UeInputAxisKeyMapping.Scale = scale;
		inputAxisKey.UeInputAxisKeyMapping.Key = inputAxisKey.UeKey;
	}

	public FInputAxisKeyMapping ToUeInputAxisKeyMapping()
	{
		return UeInputAxisKeyMapping;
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
			return "";
		}
		return key.GetKeyIconPath();
	}

	public bool IsEqual(FInputAxisKeyMapping inputAxisKeyMapping)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (AxisName == ((object)inputAxisKeyMapping.AxisName/*cast due to constrained. prefix*/).ToString() && KeyName == ((object)inputAxisKeyMapping.Key.KeyName/*cast due to constrained. prefix*/).ToString())
		{
			return Scale == inputAxisKeyMapping.Scale;
		}
		return false;
	}
}
