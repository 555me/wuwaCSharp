using System;

public class LogoDefine : Singleton
{
	public string LOGO = "\r\n██╗  ██╗██╗   ██╗██████╗  ██████╗  ██████╗  █████╗ ███╗   ███╗███████╗\r\n██║ ██╔╝██║   ██║██╔══██╗██╔═══██╗██╔════╝ ██╔══██╗████╗ ████║██╔════╝\r\n█████╔╝ ██║   ██║██████╔╝██║   ██║██║  ███╗███████║██╔████╔██║█████╗  \r\n██╔═██╗ ██║   ██║██╔══██╗██║   ██║██║   ██║██╔══██║██║╚██╔╝██║██╔══╝  \r\n██║  ██╗╚██████╔╝██║  ██║╚██████╔╝╚██████╔╝██║  ██║██║ ╚═╝ ██║███████╗\r\n╚═╝  ╚═╝ ╚═════╝ ╚═╝  ╚═╝ ╚═════╝  ╚═════╝ ╚═╝  ╚═╝╚═╝     ╚═╝╚══════╝\r\n";

	private static LogoDefine? _instance;

	public static LogoDefine Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LogoDefine();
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
		LogoDefine? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LogoDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
