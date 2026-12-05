using System;

[Controller(0)]
public class ScreenShotController : ControllerBase
{
	private static ScreenShotController? _Instance;

	public static ScreenShotController Instance => _Instance;

	protected override bool OnClear()
	{
		ScreenShotManager.Clear();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ScreenShotManager.Clear();
		return true;
	}

	public static ScreenShotController GetOrCreateInstance()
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
		_Instance = new ScreenShotController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ScreenShotController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
