using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.LevelGamePlay.AlertArea;

[Controller(0)]
public class AlertAreaController : ControllerBase
{
	private const int ALERT_VAL_PROGRESS_INTERVAL = 1000;

	private readonly Dictionary<int, TimerHandle?> AlertValueProgressTimerHandle = new Dictionary<int, TimerHandle>();

	private static AlertAreaController? _Instance;

	public static AlertAreaController Instance => _Instance;

	protected override bool OnClear()
	{
		List<int> list = new List<int>();
		foreach (int key in AlertValueProgressTimerHandle.Keys)
		{
			list.Add(key);
		}
		foreach (int item in list)
		{
			DisableAlertValueProgressTimer(item);
		}
		AlertValueProgressTimerHandle.Clear();
		return true;
	}

	public void UpdateAlertDataByServerNotify(AlertAreaNotify notify)
	{
		AlertAreaModel instance = AlertAreaModel.Instance;
		foreach (int removeAreaId in notify.RemoveAreaIds)
		{
			DisableAlertValueProgressTimer(removeAreaId);
			instance.DisableAlertArea(removeAreaId);
		}
		foreach (AlertArea alertArea in notify.AlertAreas)
		{
			if (!instance.GetAreaAlertEnabled(alertArea.AreaId))
			{
				instance.EnableAlertArea(alertArea.AreaId, alertArea.AlertValue, alertArea.EnableUi, alertArea.VisibleUi);
				if (alertArea.ChangeSpeed != 0f)
				{
					EnableAlertValueProgressTimer(alertArea.AreaId, alertArea.ChangeSpeed, 1000);
				}
				continue;
			}
			instance.UpdateAreaAlertValue(alertArea.AreaId, alertArea.AlertValue);
			instance.UpdateAreaAlertUiEnabled(alertArea.AreaId, alertArea.EnableUi);
			instance.UpdateAreaAlertUiVisible(alertArea.AreaId, alertArea.VisibleUi);
			if (alertArea.ChangeSpeed != 0f)
			{
				EnableAlertValueProgressTimer(alertArea.AreaId, alertArea.ChangeSpeed, 1000);
			}
			else
			{
				DisableAlertValueProgressTimer(alertArea.AreaId);
			}
		}
	}

	public void EnableAlertValueProgressTimer(int areaId, float deltaVal, int interval)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		DisableAlertValueProgressTimer(areaId);
		TimerHandle value = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			if (!AlertAreaModel.Instance.GetAreaAlertEnabled(areaId))
			{
				DisableAlertValueProgressTimer(areaId);
			}
			else
			{
				float areaAlertValue = AlertAreaModel.Instance.GetAreaAlertValue(areaId);
				AlertAreaModel.Instance.UpdateAreaAlertValue(areaId, areaAlertValue + deltaVal);
			}
		}), (float)interval, 1f, (Stat)null, (string)null, true);
		AlertValueProgressTimerHandle[areaId] = value;
	}

	public void DisableAlertValueProgressTimer(int areaId)
	{
		if (AlertValueProgressTimerHandle.TryGetValue(areaId, out TimerHandle value) && value != null)
		{
			if (TimerSystem.Instance.Has(value))
			{
				TimerSystem.Instance.Remove(value);
			}
			AlertValueProgressTimerHandle.Remove(areaId);
		}
	}

	public static AlertAreaController GetOrCreateInstance()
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
		_Instance = new AlertAreaController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AlertAreaController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
