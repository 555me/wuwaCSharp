using System;
using System.Collections.Generic;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Platform;

namespace CSharpScript.Launcher.NetworkDetection;

public class LauncherNetworkDetectionModel
{
	public static string GetGenericErrorCodeTips(ENetworkDetectionType detectionType, int errorCode, INetworkDetectionResult result)
	{
		string value = "ERROR CODE:";
		switch (detectionType)
		{
		case ENetworkDetectionType.Proxy:
			return LauncherConfigLib.Instance.GetHotPatchText("NetworkDetection_Proxy_Wrong") + (result as INetworkDetectionProxyResult).Address;
		case ENetworkDetectionType.Domain:
			value = LauncherConfigLib.Instance.GetHotPatchText("NetworkDetection_Domain_Wrong");
			break;
		case ENetworkDetectionType.Ping:
		{
			INetworkDetectionPingResult networkDetectionPingResult = result as INetworkDetectionPingResult;
			value = $"{LauncherConfigLib.Instance.GetHotPatchText("NetworkDetection_Ping_Wrong")} Min:{networkDetectionPingResult.Result.Min},Max:{networkDetectionPingResult.Result.Max},Min:{networkDetectionPingResult.Result.Avg},Loss:{networkDetectionPingResult.Result.Loss}";
			break;
		}
		case ENetworkDetectionType.Http:
			value = LauncherConfigLib.Instance.GetHotPatchText("NetworkDetection_Http_Wrong");
			break;
		case ENetworkDetectionType.UdpPort:
			value = LauncherConfigLib.Instance.GetHotPatchText("NetworkDetection_Udp_Wrong");
			break;
		}
		return $"{value}{errorCode}";
	}

	public static string GenerateTraceCode()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < 12; i++)
		{
			int item = Random.Shared.Next(0, 10);
			list.Add(item);
		}
		return string.Join("", list);
	}

	public static List<INetworkDetectionEntry> GetDetectionDataList()
	{
		INetworkDetectionEntry[] networkDetectionEntries;
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsPlatform())
		{
			List<INetworkDetectionEntry> list = new List<INetworkDetectionEntry>();
			networkDetectionEntries = LauncherNetworkDetectionDefine.networkDetectionEntries;
			foreach (INetworkDetectionEntry item in networkDetectionEntries)
			{
				list.Add(item);
			}
			return list;
		}
		List<INetworkDetectionEntry> list2 = new List<INetworkDetectionEntry>();
		networkDetectionEntries = LauncherNetworkDetectionDefine.networkDetectionEntries;
		foreach (INetworkDetectionEntry networkDetectionEntry in networkDetectionEntries)
		{
			if (networkDetectionEntry.Type != ENetworkDetectionType.TraceRoute)
			{
				list2.Add(networkDetectionEntry);
			}
		}
		return list2;
	}
}
