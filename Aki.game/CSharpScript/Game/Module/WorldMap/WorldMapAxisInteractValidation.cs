using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.WorldMap;

public class WorldMapAxisInteractValidation
{
	private bool ViewOpened;

	private readonly Dictionary<string, bool> AxisInValidationMap = new Dictionary<string, bool>();

	public bool IsInValid
	{
		get
		{
			foreach (bool value in AxisInValidationMap.Values)
			{
				if (value)
				{
					return true;
				}
			}
			return false;
		}
	}

	public void Reset()
	{
		ViewOpened = false;
		foreach (string item in new List<string>(AxisInValidationMap.Keys))
		{
			InitAxisLock(item);
		}
	}

	public void InitAxisLock(string axisName)
	{
		bool value = InputDistributeModel.Instance.GetAxisValue(axisName) != 0f;
		AxisInValidationMap[axisName] = value;
	}

	public void Init()
	{
		AddEventListener();
	}

	public void Clear()
	{
		RemoveEventListener();
		AxisInValidationMap.Clear();
		ViewOpened = false;
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.WorldMapViewOpened, (Action)OnMapViewOpened);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.WorldMapViewOpened, (Action)OnMapViewOpened);
	}

	public void InputAxis(string axisName, float value)
	{
		if (!IsAxisInValid(axisName) || !ViewOpened || value != 0f)
		{
			return;
		}
		foreach (string item in new List<string>(AxisInValidationMap.Keys))
		{
			AxisInValidationMap[item] = false;
		}
	}

	public bool IsAxisInValid(string axisName)
	{
		return AxisInValidationMap.GetValueOrDefault(axisName, defaultValue: false);
	}

	private void OnMapViewOpened()
	{
		ViewOpened = true;
	}
}
