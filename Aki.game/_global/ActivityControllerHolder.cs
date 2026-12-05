using System;

[Obsolete("活动控制管理废弃不使用,直接使用ActivityControllerBase.Instance")]
public class ActivityControllerHolder : Singleton
{
	private static ActivityControllerHolder? _instance;

	public static ActivityControllerHolder Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ActivityControllerHolder();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ActivityControllerHolder? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ActivityControllerHolder()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
