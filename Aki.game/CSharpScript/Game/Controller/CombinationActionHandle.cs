using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Input;
using CSharpScript.Game.Input.BattleInputData;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Controller;

public class CombinationActionHandle
{
	private string? PressMainKeyName;

	private string? PressSecondaryKeyName;

	private long PressMainKeyTimeStamp;

	private IReadOnlyList<InputCombinationActionBinding>? PressCombinationActionBindingList;

	private readonly HashSet<string> BlockInputKeySet = new HashSet<string>();

	public void Clear()
	{
		PressCombinationActionBindingList = null;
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
			IReadOnlyDictionary<string, InputCombinationActionBinding> combinationActionBindingByKeyName = InputSettingsManager.Instance.GetCombinationActionBindingByKeyName(PressMainKeyName, keyName);
			if (combinationActionBindingByKeyName == null || combinationActionBindingByKeyName.Count <= 0)
			{
				return;
			}
			List<InputCombinationActionBinding> list = new List<InputCombinationActionBinding>();
			foreach (InputCombinationActionBinding value in combinationActionBindingByKeyName.Values)
			{
				if (value.HasCombinationAction(PressMainKeyName, keyName))
				{
					list.Add(value);
				}
			}
			if (list.Count > 0)
			{
				if (PressSecondaryKeyName != null && PressSecondaryKeyName != keyName)
				{
					ReleaseAnyKey(PressSecondaryKeyName);
				}
				PressSecondaryKeyName = keyName;
				TriggerPressCombinationAction(list);
			}
		}
		else if (InputSettingsManager.Instance.IsCombinationActionMainKey(keyName))
		{
			PressMainKey(keyName);
		}
	}

	public void ReleaseAnyKey(string keyName)
	{
		if (PressSecondaryKeyName == keyName && PressCombinationActionBindingList != null)
		{
			TriggerReleaseCombinationAction();
			PressSecondaryKeyName = null;
		}
		else if (PressMainKeyName == keyName)
		{
			ReleaseMainKey();
		}
	}

	private void PressMainKey(string pressKeyName)
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[Input]按下组合Action主键", new ReadOnlySpan<(string, object)>(("MainKeyName", (object)pressKeyName)));
		PressMainKeyName = pressKeyName;
		PressMainKeyTimeStamp = (long)TimeUtil.Instance.GetServerTimeStamp();
	}

	private void ReleaseMainKey()
	{
		if (PressSecondaryKeyName != null && PressCombinationActionBindingList != null)
		{
			TriggerReleaseCombinationAction();
		}
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[Input]抬起组合Action主键", new ReadOnlySpan<(string, object)>(("MainKeyName", (object)PressMainKeyName)));
		PressCombinationActionBindingList = null;
		PressMainKeyName = null;
		PressMainKeyTimeStamp = 0L;
		PressSecondaryKeyName = null;
		BlockInputKeySet.Clear();
	}

	private void TriggerPressCombinationAction(IReadOnlyList<InputCombinationActionBinding> combinationActionBindingList)
	{
		PressCombinationActionBindingList = combinationActionBindingList;
		foreach (InputCombinationActionBinding combinationActionBinding in combinationActionBindingList)
		{
			string actionName = combinationActionBinding.GetActionName();
			double num = combinationActionBinding.GetSecondaryKeyValidTime();
			if (num > 0.0 && TimeUtil.Instance.GetServerTimeStamp() - (double)PressMainKeyTimeStamp > num)
			{
				continue;
			}
			foreach (string item in combinationActionBinding.GetBlockInputKeySet())
			{
				BlockInputKeySet.Add(item);
			}
			if (actionName != null)
			{
				InputDistributeController.Instance.InputAction(actionName, bPress: true);
			}
		}
	}

	private void TriggerReleaseCombinationAction()
	{
		if (PressCombinationActionBindingList == null)
		{
			return;
		}
		BlockInputKeySet.Clear();
		foreach (InputCombinationActionBinding pressCombinationActionBinding in PressCombinationActionBindingList)
		{
			string actionName = pressCombinationActionBinding.GetActionName();
			if (!string.IsNullOrEmpty(actionName))
			{
				try
				{
					InputDistributeController.Instance.InputAction(actionName, bPress: false);
				}
				catch (Exception)
				{
					Log.Instance.Error((ELogModule)32, (ELogAuthor)10, "抬起组合Action时出现异常", default(ReadOnlySpan<(string, object)>));
				}
			}
		}
	}

	public bool CheckCombinationAction(string actionName)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (PressMainKeyName == null)
		{
			return true;
		}
		InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding(actionName);
		if (actionBinding != null)
		{
			Nullable actionMappingConfig = actionBinding.GetActionMappingConfig();
			if (actionMappingConfig.HasValue)
			{
				ActionMapping value = actionMappingConfig.Value;
				if (value.IsIdleAction)
				{
					return true;
				}
			}
			IReadOnlyList<string> keyNameList = actionBinding.GetKeyNameList();
			bool flag = UiManager.Instance.IsViewOpen(EUiViewName.ChineseZitherView);
			foreach (string item in keyNameList)
			{
				if (InputSettingsManager.Instance.IsCombinationAction(PressMainKeyName, item) && IsCombinationActionInCurrentInputData(PressMainKeyName, item) && (!flag || IsCombinationActionOutputRespondable(PressMainKeyName, item)))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool IsCombinationActionOutputRespondable(string mainKeyName, string secondaryKeyName)
	{
		IReadOnlyDictionary<string, InputCombinationActionBinding> combinationActionBindingByKeyName = InputSettingsManager.Instance.GetCombinationActionBindingByKeyName(mainKeyName, secondaryKeyName);
		if (combinationActionBindingByKeyName == null)
		{
			return false;
		}
		foreach (InputCombinationActionBinding value in combinationActionBindingByKeyName.Values)
		{
			if (value.HasCombinationAction(mainKeyName, secondaryKeyName))
			{
				string actionName = value.GetActionName();
				if (!string.IsNullOrEmpty(actionName) && InputDistributeController.Instance.IsActionRespondable(actionName))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckCombinationActionByAxisName(string axisName)
	{
		if (PressMainKeyName == null)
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
			if (InputSettingsManager.Instance.IsCombinationAction(PressMainKeyName, item) && IsCombinationActionInCurrentInputData(PressMainKeyName, item) && IsCombinationActionOutputBound(PressMainKeyName, item))
			{
				return false;
			}
		}
		return true;
	}

	private static bool IsCombinationActionInCurrentInputData(string mainKeyName, string secondaryKeyName)
	{
		InputModel instance = InputModel.Instance;
		BattleInputData battleInputData = instance?.GetCurrentInputData();
		if (instance == null || battleInputData == null)
		{
			return true;
		}
		IReadOnlyDictionary<string, InputCombinationActionBinding> combinationActionBindingByKeyName = InputSettingsManager.Instance.GetCombinationActionBindingByKeyName(mainKeyName, secondaryKeyName);
		if (combinationActionBindingByKeyName == null)
		{
			return true;
		}
		EInputBindingType keyBindingType = battleInputData.KeyBindingType;
		foreach (InputCombinationActionBinding value in combinationActionBindingByKeyName.Values)
		{
			if (value.HasKey(mainKeyName, secondaryKeyName, keyBindingType))
			{
				string actionName = value.GetActionName();
				if (string.IsNullOrEmpty(actionName) || battleInputData.HasAction(actionName) || !instance.IsActionInAnyInputData(actionName))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsCombinationActionOutputBound(string mainKeyName, string secondaryKeyName)
	{
		IReadOnlyDictionary<string, InputCombinationActionBinding> combinationActionBindingByKeyName = InputSettingsManager.Instance.GetCombinationActionBindingByKeyName(mainKeyName, secondaryKeyName);
		if (combinationActionBindingByKeyName == null)
		{
			return false;
		}
		foreach (InputCombinationActionBinding value in combinationActionBindingByKeyName.Values)
		{
			string actionName = value.GetActionName();
			if (!string.IsNullOrEmpty(actionName) && InputDistributeController.Instance.HasActionBind(actionName))
			{
				return true;
			}
		}
		return false;
	}
}
