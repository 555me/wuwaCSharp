using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay;

public class LevelEventLockInputState : Singleton
{
	private bool InnerLockInput;

	public bool GmViewOpening;

	public List<string> InputTagNames = new List<string>();

	public List<EUiViewName> InputLimitView = new List<EUiViewName>();

	public bool InputLimitEsc;

	private static LevelEventLockInputState? _instance;

	public bool RealLockInput => InnerLockInput;

	public bool IsInputTagHasUiInputRoot
	{
		get
		{
			if (InputTagNames == null || InputTagNames.Count == 0)
			{
				return false;
			}
			return InputTagNames.Contains("UiInputRoot");
		}
	}

	public static LevelEventLockInputState Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LevelEventLockInputState();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Lock(List<string> tagNames)
	{
		bool flag = !InnerLockInput;
		InnerLockInput = true;
		InputTagNames = tagNames;
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.OnLevelInputLockChanged, p1: true);
		}
	}

	public void Unlock()
	{
		bool innerLockInput = InnerLockInput;
		InnerLockInput = false;
		InputLimitEsc = false;
		InputTagNames.Clear();
		if (innerLockInput)
		{
			EventSystem.Instance.Emit(EEventName.OnLevelInputLockChanged, p1: false);
		}
	}

	public bool IsLockInput()
	{
		if (GmViewOpening)
		{
			return false;
		}
		return InnerLockInput;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LevelEventLockInputState? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LevelEventLockInputState()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
