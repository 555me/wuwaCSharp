using System;
using System.Collections.Generic;
using UnrealEngine;

public class Application : Singleton
{
	private readonly Dictionary<EApplicationLifetimeDelegate, HashSet<Action>> HandleMap = new Dictionary<EApplicationLifetimeDelegate, HashSet<Action>>();

	private readonly HashSet<Action> EditorHandleSet = new HashSet<Action>();

	private readonly HashSet<Action<bool>> WindowActivationHandleSet = new HashSet<Action<bool>>();

	private bool IsInit;

	private bool? WindowIsActive;

	public bool GmSimulatePublication;

	private static Application? _instance;

	public static Application Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new Application();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize()
	{
		if (!IsInit)
		{
			IsInit = true;
			FOnApplicationLifeTime val = DelegateUtils.ToManualReleaseDelegate<FOnApplicationLifeTime>((Delegate)new Action<int>(OnApplicationLifetimeDelegate));
			UKuroApplicationLibrary.AddApplicationLifetimeDelegate(ref val);
			FOnEditorPreEndPIE val2 = DelegateUtils.ToManualReleaseDelegate<FOnEditorPreEndPIE>((Delegate)new Action<bool>(OnEditorPreEndPIEDelegate));
			UKuroApplicationLibrary.AddEditorPreEndPIEDelegate(ref val2);
			FWindowActivation val3 = DelegateUtils.ToManualReleaseDelegate<FWindowActivation>((Delegate)new Action<bool>(OnWindowActivationDelegate));
			UKuroApplicationLibrary.AddWindowActivationDelegate(ref val3);
		}
	}

	private void OnApplicationLifetimeDelegate(int type)
	{
		if (!HandleMap.ContainsKey((EApplicationLifetimeDelegate)type))
		{
			return;
		}
		foreach (Action item in HandleMap[(EApplicationLifetimeDelegate)type])
		{
			item();
		}
	}

	private void OnEditorPreEndPIEDelegate(bool bSimulateInEditor)
	{
		foreach (Action item in EditorHandleSet)
		{
			item();
		}
	}

	public void Destroy()
	{
		if (IsInit)
		{
			HandleMap.Clear();
			EditorHandleSet.Clear();
			WindowActivationHandleSet.Clear();
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(OnApplicationLifetimeDelegate));
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool>(OnEditorPreEndPIEDelegate));
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool>(OnWindowActivationDelegate));
			UKuroApplicationLibrary.UnBind();
			IsInit = false;
		}
	}

	private void OnWindowActivationDelegate(bool bIsActive)
	{
		if (bIsActive == WindowIsActive)
		{
			return;
		}
		WindowIsActive = bIsActive;
		foreach (Action<bool> item in WindowActivationHandleSet)
		{
			item(bIsActive);
		}
	}

	public void AddApplicationHandler(EApplicationLifetimeDelegate e, Action handler)
	{
		if (!HandleMap.ContainsKey(e))
		{
			HandleMap[e] = new HashSet<Action>();
		}
		HandleMap[e].Add(handler);
	}

	public void RemoveApplicationHandler(EApplicationLifetimeDelegate type, Action handler)
	{
		if (HandleMap.ContainsKey(type))
		{
			HandleMap[type].Remove(handler);
		}
	}

	public void AddEditorPreEndPIEHandler(Action handler)
	{
		EditorHandleSet.Add(handler);
	}

	public void RemoveEditorPreEndPIEHandler(Action handler)
	{
		EditorHandleSet.Remove(handler);
	}

	public void AddWindowActivationHandler(Action<bool> handler)
	{
		WindowActivationHandleSet.Add(handler);
	}

	public void RemoveWindowActivationHandler(Action<bool> handler)
	{
		WindowActivationHandleSet.Remove(handler);
	}

	public bool? GetWindowActivationState()
	{
		return WindowIsActive;
	}

	public bool IsPublicationApp()
	{
		if (!GmSimulatePublication)
		{
			return UKuroLauncherLibrary.GetAppInternalUseType() == "Publication";
		}
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Application? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static Application()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
