using System;
using UnrealEngine;

namespace Aki.Core.Net;

public class NetChannelSwitch : IStaticVariableResetter
{
	private const string USE_TCP_KEY = "bUseTcpNet";

	private static bool ForceTcpNet;

	public static bool ForceTcp => ForceTcpNet;

	static NetChannelSwitch()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		string text = "False";
		UKuroLauncherLibrary.GetConfig("bUseTcpNet", "False", ref text);
		ForceTcpNet = text.Equals("True", StringComparison.OrdinalIgnoreCase) || text == "1";
	}

	public static void ResetStaticDefaultValue()
	{
		ForceTcpNet = false;
	}
}
