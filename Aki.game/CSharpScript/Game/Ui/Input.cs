using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.UI.Framework;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class Input : Singleton
{
	private readonly Dictionary<string, bool> KeyMap = new Dictionary<string, bool>();

	private readonly Dictionary<int, TouchData> TouchMap = new Dictionary<int, TouchData>();

	private float AxisValue;

	public string OnlyRespondToKey = "";

	public bool Enable = true;

	private static Input? _instance;

	public static Input Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new Input();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize(LGUIEventSystemActor_C eventActor)
	{
		if (eventActor != null)
		{
			eventActor.OnClickKey.Add(OnKeyClick);
			eventActor.OnMiddleMouseScroll.Add(OnMiddleMouseScroll);
			eventActor.OnTouch.Add(OnTouch);
			eventActor.OnTouchMove.Add(OnTouchMove);
		}
	}

	public bool IsKeyPress(string key)
	{
		if (!KeyMap.TryGetValue(key, out var value))
		{
			return false;
		}
		return value;
	}

	public float GetAxisValue()
	{
		return AxisValue;
	}

	public IReadOnlyDictionary<int, TouchData> GetTouchMap()
	{
		return TouchMap;
	}

	private void OnKeyClick(FKey key, bool isPress)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		string text = ((object)key.KeyName/*cast due to constrained. prefix*/).ToString();
		KeyMap[text] = isPress;
		if ((StringUtils.IsEmpty(OnlyRespondToKey) || text == OnlyRespondToKey || text.Contains("Mouse")) && Enable)
		{
			KeyMap[text] = isPress;
			EventSystem.Instance.Emit<bool, FKey>(EEventName.KeyClick, isPress, key);
		}
	}

	private void OnMiddleMouseScroll(float axisValue)
	{
		if (Enable)
		{
			AxisValue = axisValue;
		}
	}

	private void OnTouch(bool isPress, int touchId, FVector touchPosition)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (Enable && !TouchMap.TryGetValue(touchId, out TouchData value))
		{
			value = new TouchData(isPress, touchId, touchPosition);
			TouchMap[touchId] = value;
		}
	}

	private void OnTouchMove(int touchId, FVector touchPosition)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (Enable && TouchMap.TryGetValue(touchId, out TouchData value))
		{
			value.TouchPosition = touchPosition;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Input? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static Input()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
