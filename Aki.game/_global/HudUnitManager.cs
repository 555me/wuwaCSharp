using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class HudUnitManager : Singleton
{
	public Type[] HudUnitHandleClassArray = new Type[0];

	public Dictionary<EHudUnitType, Type> HudUnitHandleClassMap = new Dictionary<EHudUnitType, Type>();

	private readonly Dictionary<string, HudUnitHandleBase> HudUnitHandleMap = new Dictionary<string, HudUnitHandleBase>();

	private bool IsInitHud;

	public int TickCount;

	private static HudUnitManager? _instance;

	public static HudUnitManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new HudUnitManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool GetIsInitHud()
	{
		return IsInitHud;
	}

	public HudUnitHandleBase New(Type hudUnitHandleClass)
	{
		HudUnitHandleBase hudUnitHandleBase = Activator.CreateInstance(hudUnitHandleClass) as HudUnitHandleBase;
		hudUnitHandleBase.Initialize();
		string name = hudUnitHandleClass.Name;
		HudUnitHandleMap[name] = hudUnitHandleBase;
		return hudUnitHandleBase;
	}

	public void TryNew(Type hudUnitHandleClass)
	{
		if (Get(hudUnitHandleClass) == null)
		{
			New(hudUnitHandleClass).OnShowHud();
		}
	}

	public void Destroy(Type hudUnitHandleClass)
	{
		Get(hudUnitHandleClass)?.Destroy();
		string name = hudUnitHandleClass.Name;
		HudUnitHandleMap.Remove(name);
	}

	public void ShowHud()
	{
		if (!IsInitHud)
		{
			Type[] hudUnitHandleClassArray = HudUnitHandleClassArray;
			foreach (Type hudUnitHandleClass in hudUnitHandleClassArray)
			{
				New(hudUnitHandleClass);
			}
			IsInitHud = true;
			EventSystem.Instance.Emit(EEventName.HudInited);
		}
		foreach (HudUnitHandleBase value in HudUnitHandleMap.Values)
		{
			value.OnShowHud();
		}
	}

	public void HideHud()
	{
		foreach (HudUnitHandleBase value in HudUnitHandleMap.Values)
		{
			value.OnHideHud();
		}
	}

	public HudUnitHandleBase? Get(Type hudUnitHandleClass)
	{
		string name = hudUnitHandleClass.Name;
		HudUnitHandleMap.TryGetValue(name, out HudUnitHandleBase value);
		return value;
	}

	public void Clear()
	{
		foreach (HudUnitHandleBase value in HudUnitHandleMap.Values)
		{
			value.Destroy();
		}
		HudUnitHandleMap.Clear();
		IsInitHud = false;
	}

	public void RefreshHudOnInputControllerChanged(EInputControllerType last, EInputControllerType now)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		foreach (HudUnitHandleBase value in HudUnitHandleMap.Values)
		{
			value.OnInputControllerChanged(last, now);
		}
	}

	public void Tick(float delta)
	{
		foreach (HudUnitHandleBase value in HudUnitHandleMap.Values)
		{
			value.Tick(delta);
		}
		TickCount++;
	}

	public void AfterTick(float delta)
	{
		foreach (HudUnitHandleBase value in HudUnitHandleMap.Values)
		{
			value.AfterTick(delta);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		HudUnitManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static HudUnitManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
