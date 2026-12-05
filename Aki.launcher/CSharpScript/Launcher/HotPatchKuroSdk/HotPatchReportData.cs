using System;
using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class HotPatchReportData : IStaticVariableResetter
{
	private static Dictionary<int, Func<Dictionary<string, string>?, SdkReportData>> SdkReportTypeMap;

	static HotPatchReportData()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static SdkReportData? CreateData(ESdkHotPatchReportEnum type, Dictionary<string, string>? dataMap)
	{
		if (BaseConfigController.Instance.GetPublicValue("SdkArea") == "CN")
		{
			return null;
		}
		if (SdkReportTypeMap.Count == 0)
		{
			SdkReportTypeMap[0] = (Dictionary<string, string>? eventData) => new SdkLogoReportData(eventData);
			SdkReportTypeMap[1] = (Dictionary<string, string>? eventData) => new SdkCheckVersionStart(eventData);
			SdkReportTypeMap[2] = (Dictionary<string, string>? eventData) => new SdkCheckVersionEnd(eventData);
			SdkReportTypeMap[3] = (Dictionary<string, string>? eventData) => new SdkCheckVersionFail(eventData);
			SdkReportTypeMap[4] = (Dictionary<string, string>? eventData) => new SdkResourceDownloadStart(eventData);
			SdkReportTypeMap[5] = (Dictionary<string, string>? eventData) => new SdkResourceDownloadEnd(eventData);
			SdkReportTypeMap[6] = (Dictionary<string, string>? eventData) => new SdkResourceDownloadFail(eventData);
		}
		if (!SdkReportTypeMap.TryGetValue((int)type, out Func<Dictionary<string, string>, SdkReportData> value))
		{
			return null;
		}
		return value(dataMap);
	}

	public static void CreateStaticDefaultValue()
	{
		SdkReportTypeMap = new Dictionary<int, Func<Dictionary<string, string>, SdkReportData>>();
	}

	public static void ResetStaticDefaultValue()
	{
		SdkReportTypeMap = null;
	}
}
