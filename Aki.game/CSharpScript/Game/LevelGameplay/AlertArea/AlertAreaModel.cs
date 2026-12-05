using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.AlertArea;

[Model(0)]
public class AlertAreaModel : ModelBase
{
	private readonly Dictionary<int, AlertAreaData> EnabledAreaAlertData = new Dictionary<int, AlertAreaData>();

	private static AlertAreaModel? _Instance;

	public static AlertAreaModel Instance => _Instance;

	public bool GetAreaAlertEnabled(int areaId)
	{
		return EnabledAreaAlertData.ContainsKey(areaId);
	}

	public bool GetAreaAlertUiEnabled(int areaId)
	{
		if (EnabledAreaAlertData.TryGetValue(areaId, out AlertAreaData value))
		{
			return value?.AlertUiEnabled ?? false;
		}
		return false;
	}

	public bool GetAreaAlertUiVisible(int areaId)
	{
		if (EnabledAreaAlertData.TryGetValue(areaId, out AlertAreaData value))
		{
			if (value != null && value.AlertUiEnabled)
			{
				return value.AlertUiVisible;
			}
			return false;
		}
		return false;
	}

	public int? GetAlertUiVisibleAreaId()
	{
		foreach (KeyValuePair<int, AlertAreaData> enabledAreaAlertDatum in EnabledAreaAlertData)
		{
			int key = enabledAreaAlertDatum.Key;
			AlertAreaData value = enabledAreaAlertDatum.Value;
			if (value != null && value.AlertUiEnabled && value.AlertUiVisible)
			{
				return key;
			}
		}
		return null;
	}

	public float GetAreaAlertValue(int areaId)
	{
		if (EnabledAreaAlertData.TryGetValue(areaId, out AlertAreaData value))
		{
			return value?.AlertValue ?? 0f;
		}
		return 0f;
	}

	public void UpdateAreaAlertValue(int areaId, float newValue)
	{
		if (EnabledAreaAlertData.TryGetValue(areaId, out AlertAreaData value))
		{
			float num = MathUtils.Instance.Clamp(newValue, value.MinAlertValue, value.MaxAlertValue);
			if (value.AlertValue != num)
			{
				value.AlertValue = num;
				EventSystem.Instance.Emit(EEventName.OnUpdateAreaAlertValue, areaId, newValue);
			}
		}
	}

	public void UpdateAreaAlertUiEnabled(int areaId, bool newEnabled)
	{
		if (EnabledAreaAlertData.TryGetValue(areaId, out AlertAreaData value) && value.AlertUiEnabled != newEnabled)
		{
			if (!newEnabled)
			{
				UpdateAreaAlertUiVisible(areaId, newVisible: false);
			}
			value.AlertUiEnabled = newEnabled;
			EventSystem.Instance.Emit(EEventName.OnUpdateAreaAlertUiEnable, areaId, newEnabled);
		}
	}

	public void UpdateAreaAlertUiVisible(int areaId, bool newVisible)
	{
		if (EnabledAreaAlertData.TryGetValue(areaId, out AlertAreaData value) && value.AlertUiEnabled && value.AlertUiVisible != newVisible)
		{
			value.AlertUiVisible = newVisible;
			EventSystem.Instance.Emit(EEventName.OnUpdateAreaAlertUiVisible, areaId, newVisible);
		}
	}

	public void EnableAlertArea(int areaId, float initValue, bool initUiEnable, bool initUiVisible)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (EnabledAreaAlertData.ContainsKey(areaId))
		{
			return;
		}
		Nullable config = ConfigAlertAreaConfigById.GetConfig(areaId, true);
		if (config.HasValue)
		{
			AlertAreaConfig value = config.Value;
			float minValue = value.MinValue;
			value = config.Value;
			AlertAreaData alertAreaData = new AlertAreaData(minValue, value.MaxValue);
			alertAreaData.AlertValue = MathUtils.Instance.Clamp(initValue, alertAreaData.MinAlertValue, alertAreaData.MaxAlertValue);
			alertAreaData.AlertUiEnabled = initUiEnable;
			alertAreaData.AlertUiVisible = initUiVisible;
			EnabledAreaAlertData[areaId] = alertAreaData;
			EventSystem.Instance.Emit(EEventName.OnUpdateAreaAlertEnable, areaId, p2: true);
			if (alertAreaData.AlertUiEnabled)
			{
				EventSystem.Instance.Emit(EEventName.OnUpdateAreaAlertUiEnable, areaId, p2: true);
			}
			if (alertAreaData.AlertUiVisible)
			{
				EventSystem.Instance.Emit(EEventName.OnUpdateAreaAlertUiVisible, areaId, p2: true);
			}
		}
	}

	public void DisableAlertArea(int areaId)
	{
		if (EnabledAreaAlertData.TryGetValue(areaId, out AlertAreaData value))
		{
			if (value.AlertUiEnabled && value.AlertUiVisible)
			{
				value.AlertUiVisible = false;
				EventSystem.Instance.Emit(EEventName.OnUpdateAreaAlertUiVisible, areaId, p2: false);
			}
			if (value.AlertUiEnabled)
			{
				value.AlertUiEnabled = false;
				EventSystem.Instance.Emit(EEventName.OnUpdateAreaAlertUiEnable, areaId, p2: false);
			}
			EnabledAreaAlertData.Remove(areaId);
			EventSystem.Instance.Emit(EEventName.OnUpdateAreaAlertEnable, areaId, p2: false);
		}
	}

	public static AlertAreaModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new AlertAreaModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AlertAreaModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
