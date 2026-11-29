using System;
using System.Collections.Generic;

namespace CSharpScript.Launcher.Server;

public class LauncherServerDefine : Singleton
{
	public const string DEFAULTSERVERREGION = "America";

	public const string SEASERVER = "SEA";

	public const string CNSERVERNAME = "Default";

	public const int DEFAULTPING = 9999;

	public const int ICMP_TIME_OUT = 2;

	private readonly Dictionary<string, string[]> RegionMap = new Dictionary<string, string[]>();

	private readonly string[] America = new string[18]
	{
		"ar", "bo", "br", "ca", "cl", "co", "cr", "ec", "sv", "gt",
		"hn", "mx", "ni", "pa", "py", "pe", "us", "uy"
	};

	private readonly string[] Asia = new string[2] { "jp", "kr" };

	private readonly string[] Europe = new string[40]
	{
		"at", "bh", "be", "bg", "hr", "cy", "cz", "dk", "fi", "fr",
		"de", "gr", "hu", "is", "ie", "il", "it", "kw", "lb", "lu",
		"mt", "nl", "no", "om", "pl", "pt", "qa", "ro", "ru", "sa",
		"sk", "si", "za", "es", "se", "ch", "tr", "ua", "ae", "gb"
	};

	private readonly string[] HMT = new string[2] { "tw", "hk" };

	private readonly string[] SEA = new string[7] { "au", "nz", "in", "id", "my", "sg", "th" };

	private static LauncherServerDefine? _instance;

	public static LauncherServerDefine Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LauncherServerDefine();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public string[] GetServerLimitConfig(string region)
	{
		if (RegionMap.Count == 0)
		{
			RegionMap["America"] = America;
			RegionMap["Asia"] = Asia;
			RegionMap["Europe"] = Europe;
			RegionMap["HMT"] = HMT;
			RegionMap["SEA"] = SEA;
		}
		if (!RegionMap.TryGetValue(region, out string[] value))
		{
			return Array.Empty<string>();
		}
		return value;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LauncherServerDefine? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LauncherServerDefine()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
