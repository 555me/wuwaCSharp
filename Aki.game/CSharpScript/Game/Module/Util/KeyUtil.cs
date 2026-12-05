using System.Collections.Generic;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class KeyUtil
{
	public static TArray<FInputActionKeyMapping> GetActionMappingByName(string actionName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		UInputSettings inputSettings = UInputSettings.GetInputSettings();
		TArray<FInputActionKeyMapping> result = new TArray<FInputActionKeyMapping>();
		inputSettings.GetActionMappingByName(FNameUtil.GetDynamicFName(actionName).Value, ref result);
		return result;
	}

	public static TArray<FInputAxisKeyMapping> GetAxisMappingByName(string axisName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		UInputSettings inputSettings = UInputSettings.GetInputSettings();
		TArray<FInputAxisKeyMapping> result = new TArray<FInputAxisKeyMapping>();
		inputSettings.GetAxisMappingByName(FNameUtil.GetDynamicFName(axisName).Value, ref result);
		return result;
	}

	public static string? GetKeyName(string actionOrAxisName)
	{
		string[] keyNames = GetKeyNames(actionOrAxisName);
		if (keyNames != null && keyNames.Length != 0)
		{
			return keyNames[0];
		}
		return null;
	}

	public static string[]? GetKeyNames(string actionOrAxisName)
	{
		if (StringUtils.IsEmpty(actionOrAxisName))
		{
			return null;
		}
		string[] array = GetKeyNameByAction(actionOrAxisName);
		if (array == null || array.Length == 0)
		{
			array = GetKeyNameByAxis(actionOrAxisName);
		}
		return array;
	}

	public static string[]? GetKeyNameByAction(string actionName)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		TArray<FInputActionKeyMapping> actionMappingByName = GetActionMappingByName(actionName);
		if (actionMappingByName.Num() == 0)
		{
			return null;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < actionMappingByName.Num(); i++)
		{
			FKey key = actionMappingByName.Get(i).Key;
			if (Info.Instance.IsInKeyBoard())
			{
				bool flag = UKismetInputLibrary.Key_IsKeyboardKey(ref key);
				bool flag2 = UKismetInputLibrary.Key_IsMouseButton(ref key);
				if (flag | flag2)
				{
					list.Add(((object)key.KeyName/*cast due to constrained. prefix*/).ToString());
				}
			}
			else if (Info.Instance.IsInGamepad() && UKismetInputLibrary.Key_IsGamepadKey(ref key))
			{
				list.Add(((object)key.KeyName/*cast due to constrained. prefix*/).ToString());
			}
		}
		return list.ToArray();
	}

	public static string[]? GetKeyNameByAxis(string axisName)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		TArray<FInputAxisKeyMapping> axisMappingByName = GetAxisMappingByName(axisName);
		if (axisMappingByName.Num() == 0)
		{
			return null;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < axisMappingByName.Num(); i++)
		{
			FKey key = axisMappingByName.Get(i).Key;
			if (Info.Instance.IsInKeyBoard())
			{
				bool num = UKismetInputLibrary.Key_IsAxis1D(ref key) || UKismetInputLibrary.Key_IsAxis2D(ref key) || UKismetInputLibrary.Key_IsAxis3D(ref key);
				bool flag = UKismetInputLibrary.Key_IsKeyboardKey(ref key);
				bool flag2 = UKismetInputLibrary.Key_IsMouseButton(ref key);
				if (num && (flag | flag2))
				{
					list.Add(((object)key.KeyName/*cast due to constrained. prefix*/).ToString());
				}
				else if (flag | flag2)
				{
					list.Add(((object)key.KeyName/*cast due to constrained. prefix*/).ToString());
				}
			}
			else if (Info.Instance.IsInGamepad())
			{
				bool num2 = UKismetInputLibrary.Key_IsAxis1D(ref key) || UKismetInputLibrary.Key_IsAxis2D(ref key) || UKismetInputLibrary.Key_IsAxis3D(ref key);
				bool flag3 = UKismetInputLibrary.Key_IsGamepadKey(ref key);
				if (num2 & flag3)
				{
					list.Add(((object)key.KeyName/*cast due to constrained. prefix*/).ToString());
				}
				else if (flag3)
				{
					list.Add(((object)key.KeyName/*cast due to constrained. prefix*/).ToString());
				}
			}
		}
		return list.ToArray();
	}

	public static string[][]? GetPcKeyNameByAction(string actionName)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInKeyBoard())
		{
			return null;
		}
		TArray<FInputActionKeyMapping> actionMappingByName = GetActionMappingByName(actionName);
		if (actionMappingByName.Num() == 0)
		{
			return null;
		}
		List<string[]> list = new List<string[]>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		for (int i = 0; i < actionMappingByName.Num(); i++)
		{
			FKey key = actionMappingByName.Get(i).Key;
			bool flag = UKismetInputLibrary.Key_IsKeyboardKey(ref key);
			bool flag2 = UKismetInputLibrary.Key_IsMouseButton(ref key);
			if (flag)
			{
				list2.Add(((object)key.KeyName/*cast due to constrained. prefix*/).ToString());
			}
			else if (flag2)
			{
				list3.Add(((object)key.KeyName/*cast due to constrained. prefix*/).ToString());
			}
		}
		list.Add(list2.ToArray());
		list.Add(list3.ToArray());
		return list.ToArray();
	}
}
