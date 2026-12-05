using System.Collections.Generic;

namespace CSharpScript.Launcher.NetworkDetection;

public static class LauncherNetworkDetectionDefine
{
	[StaticVariableRuleIgnore]
	public static readonly INetworkDetectionEntry[] networkDetectionEntries = new INetworkDetectionEntry[6]
	{
		new INetworkDetectionEntry
		{
			NameLocalKey = "NetworkDetection_Proxy",
			Type = ENetworkDetectionType.Proxy
		},
		new INetworkDetectionEntry
		{
			NameLocalKey = "NetworkDetection_Domain",
			Type = ENetworkDetectionType.Domain
		},
		new INetworkDetectionEntry
		{
			NameLocalKey = "NetworkDetection_Ping",
			Type = ENetworkDetectionType.Ping
		},
		new INetworkDetectionEntry
		{
			NameLocalKey = "NetworkDetection_Http",
			Type = ENetworkDetectionType.Http
		},
		new INetworkDetectionEntry
		{
			NameLocalKey = "NetworkDetection_Udp",
			Type = ENetworkDetectionType.UdpPort
		},
		new INetworkDetectionEntry
		{
			NameLocalKey = "NetworkDetection_Route_Detection",
			Type = ENetworkDetectionType.TraceRoute
		}
	};

	[StaticVariableRuleIgnore]
	public static Dictionary<ESendState, int> SendStateToCustomServiceLogMap = new Dictionary<ESendState, int>
	{
		{
			ESendState.ESS_None,
			6
		},
		{
			ESendState.ESS_Compressing,
			5
		},
		{
			ESendState.ESS_Sending,
			4
		},
		{
			ESendState.ESS_Interrupted,
			3
		},
		{
			ESendState.ESS_Fail,
			2
		},
		{
			ESendState.ESS_Done,
			1
		}
	};

	public const int DOUBLE_CHECK_INTERVAL = 5;

	public const float MS_TO_SECONDS = 0.001f;
}
