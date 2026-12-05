using System;
using System.Collections.Generic;
using CSharpScript.Game.Render;

namespace CSharpScript.Game.Manager;

public class SwitcherManager : Singleton
{
	public readonly Dictionary<string, (Func<bool> GetValue, Action<bool> SetValue)> AllSwitcher = new Dictionary<string, (Func<bool>, Action<bool>)>();

	private static SwitcherManager? _instance;

	public static SwitcherManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SwitcherManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize()
	{
		AllSwitcher["特效生成Log"] = (() => EffectGlobal.Instance.EnableSpawnLog, (bool value) =>
		{
			EffectGlobal.Instance.EnableSpawnLog = value;
		});
		AllSwitcher["打开TOD时间同步"] = (() => TimeOfDayController.Instance.IsSyncToEngine, (bool value) =>
		{
			TimeOfDayController.Instance.IsSyncToEngine = value;
		});
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SwitcherManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static SwitcherManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
