using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Controller;

public class CombinationAxisHandle
{
	private string? PressMainKeyName;

	public long PressMainKeyTimeStamp;

	private readonly HashSet<string> PressOtherKeySet = new HashSet<string>();

	public bool InCombinationAxis;

	private readonly HashSet<string> BlockInputKeySet = new HashSet<string>();

	private readonly HashSet<string> FrameAxisNameSet = new HashSet<string>();

	public void Clear()
	{
		PressMainKeyName = null;
		PressMainKeyTimeStamp = 0L;
		PressOtherKeySet.Clear();
		InCombinationAxis = false;
		BlockInputKeySet.Clear();
	}

	public IReadOnlySet<string> GetBlockInputKeySet()
	{
		return BlockInputKeySet;
	}

	public void PressAnyKey(string keyName)
	{
		if (PressMainKeyName != null)
		{
			if (PressOtherKeySet.Count > 0)
			{
				PressOtherKeySet.Add(keyName);
			}
		}
		else if (InputSettingsManager.Instance.IsCombinationAxisMainKey(keyName))
		{
			PressMainKey(keyName);
		}
		else
		{
			PressOtherKeySet.Add(keyName);
		}
	}

	public void ReleaseAnyKey(string keyName)
	{
		if (PressMainKeyName == keyName)
		{
			ReleaseMainKey();
		}
		else
		{
			PressOtherKeySet.Remove(keyName);
		}
	}

	private void PressMainKey(string keyName)
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[Input]按下组合Axis主键", new ReadOnlySpan<(string, object)>(("MainKeyName", (object)keyName)));
		PressMainKeyName = keyName;
		PressMainKeyTimeStamp = (long)TimeUtil.Instance.GetServerTimeStamp();
	}

	private IReadOnlyDictionary<string, List<InputCombinationAxisBinding>>? GetPressedCombinationAxisBindingMap()
	{
		if (PressMainKeyName == null)
		{
			return null;
		}
		return InputSettingsManager.Instance.GetCombinationAxisBindingMapByMainKeyName(PressMainKeyName);
	}

	private void ReleaseMainKey()
	{
		IReadOnlyDictionary<string, List<InputCombinationAxisBinding>> pressedCombinationAxisBindingMap = GetPressedCombinationAxisBindingMap();
		PressMainKeyName = null;
		PressMainKeyTimeStamp = 0L;
		InCombinationAxis = false;
		BlockInputKeySet.Clear();
		if (pressedCombinationAxisBindingMap == null)
		{
			return;
		}
		foreach (List<InputCombinationAxisBinding> value in pressedCombinationAxisBindingMap.Values)
		{
			foreach (InputCombinationAxisBinding item in value)
			{
				string axisName = item.GetAxisName();
				InputDistributeController.Instance.InputAxis(axisName, 0f);
			}
		}
	}

	public void Tick(float delta)
	{
		BlockInputKeySet.Clear();
		if (PressOtherKeySet.Count > 0)
		{
			InCombinationAxis = false;
			return;
		}
		IReadOnlyDictionary<string, List<InputCombinationAxisBinding>> pressedCombinationAxisBindingMap = GetPressedCombinationAxisBindingMap();
		if (pressedCombinationAxisBindingMap == null || pressedCombinationAxisBindingMap.Count <= 0)
		{
			InCombinationAxis = false;
			return;
		}
		bool inCombinationAxis = false;
		TsCharacterController characterController = Global.CharacterController;
		if (Info.Instance.AxisInputOptimize)
		{
			FrameAxisNameSet.Clear();
			foreach (KeyValuePair<string, List<InputCombinationAxisBinding>> item in pressedCombinationAxisBindingMap)
			{
				string key = item.Key;
				FKey ueKey = InputSettings.Instance.GetUeKey(key);
				float inputAnalogKeyState = ((APlayerController)characterController).GetInputAnalogKeyState(ueKey);
				foreach (InputCombinationAxisBinding item2 in item.Value)
				{
					string axisName = item2.GetAxisName();
					if (!string.IsNullOrEmpty(axisName) && !FrameAxisNameSet.Contains(axisName))
					{
						if (inputAnalogKeyState != 0f)
						{
							FrameAxisNameSet.Add(axisName);
						}
						float value = inputAnalogKeyState * item2.GetSourceAxisValue(key).Value;
						TryAddBlockInputKeys(item2, axisName);
						if (Math.Abs(value) > 0.02f)
						{
							inCombinationAxis = true;
						}
						InputDistributeController.Instance.InputAxis(axisName, value);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, List<InputCombinationAxisBinding>> item3 in pressedCombinationAxisBindingMap)
			{
				string key2 = item3.Key;
				FKey ueKey2 = InputSettings.Instance.GetUeKey(key2);
				float inputAnalogKeyState2 = ((APlayerController)characterController).GetInputAnalogKeyState(ueKey2);
				foreach (InputCombinationAxisBinding item4 in item3.Value)
				{
					string axisName2 = item4.GetAxisName();
					float value2 = inputAnalogKeyState2 * item4.GetSourceAxisValue(key2).Value;
					TryAddBlockInputKeys(item4, axisName2);
					if (Math.Abs(value2) > 0.02f)
					{
						inCombinationAxis = true;
					}
					InputDistributeController.Instance.InputAxis(axisName2, value2);
				}
			}
		}
		InCombinationAxis = inCombinationAxis;
	}

	private void TryAddBlockInputKeys(InputCombinationAxisBinding combinationAxisBinding, string? axisName)
	{
		if (string.IsNullOrEmpty(axisName) || !InputDistributeController.Instance.IsAxisRespondable(axisName))
		{
			return;
		}
		foreach (string item in combinationAxisBinding.GetBlockInputKeySet())
		{
			BlockInputKeySet.Add(item);
		}
	}

	public bool CheckCombinationAxis(string axisName)
	{
		if (PressMainKeyName == null)
		{
			return true;
		}
		if (!InCombinationAxis)
		{
			return true;
		}
		InputAxisBinding axisBinding = InputSettingsManager.Instance.GetAxisBinding(axisName);
		if (axisBinding == null)
		{
			return true;
		}
		List<string> list = new List<string>();
		axisBinding.GetKeyNameList(list);
		foreach (string item in list)
		{
			if (InputSettingsManager.Instance.IsCombinationAxis(PressMainKeyName, item) && IsCombinationAxisOutputBound(PressMainKeyName, item))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsCombinationAxisOutputBound(string mainKeyName, string secondaryKeyName)
	{
		IReadOnlyList<InputCombinationAxisBinding> combinationAxisBindingByKeyName = InputSettingsManager.Instance.GetCombinationAxisBindingByKeyName(mainKeyName, secondaryKeyName);
		if (combinationAxisBindingByKeyName == null)
		{
			return false;
		}
		foreach (InputCombinationAxisBinding item in combinationAxisBindingByKeyName)
		{
			string axisName = item.GetAxisName();
			if (!string.IsNullOrEmpty(axisName) && InputDistributeController.Instance.HasAxisBind(axisName))
			{
				return true;
			}
		}
		return false;
	}
}
