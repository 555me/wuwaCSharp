using System;

namespace CSharpScript.Game.Module.Application;

[Controller(0)]
public class ApplicationController : ControllerBase
{
	private static ApplicationController? _Instance;

	public static ApplicationController Instance => _Instance;

	protected override bool OnInit()
	{
		Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)2, (Action)ApplicationWillEnterBackground);
		Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)1, (Action)ApplicationHasReactivated);
		return true;
	}

	protected override bool OnClear()
	{
		Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)2, (Action)ApplicationWillEnterBackground);
		Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)1, (Action)ApplicationHasReactivated);
		return true;
	}

	private void ApplicationWillEnterBackground()
	{
	}

	private void ApplicationHasReactivated()
	{
	}

	public static ApplicationController GetOrCreateInstance()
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
		_Instance = new ApplicationController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ApplicationController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
