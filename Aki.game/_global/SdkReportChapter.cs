using System;
using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportChapter : SdkReportData, IStaticVariableResetter
{
	public int TreeConfigId;

	private static IReadOnlyDictionary<int, string>? _globalReportMap;

	private static IReadOnlyDictionary<int, string>? _chinaReportMap;

	private static IReadOnlyDictionary<int, string> GlobalReportMap => _globalReportMap;

	private static IReadOnlyDictionary<int, string> ChinaReportMap => _chinaReportMap;

	public SdkReportChapter(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	static SdkReportChapter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static bool IfNeedReport(int treeId, int nodeId)
	{
		if (treeId == 139000025 || treeId == 139000026 || treeId == 139000027 || treeId == 139000029 || treeId == 139000030 || treeId == 139000031 || treeId == 114000020 || treeId == 140000004)
		{
			return true;
		}
		return false;
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return GlobalReportMap.GetValueOrDefault(TreeConfigId, "");
		}
		return ChinaReportMap.GetValueOrDefault(TreeConfigId, "");
	}

	public static void CreateStaticDefaultValue()
	{
		_globalReportMap = new Dictionary<int, string>
		{
			{ 139000025, "Complete_pre_1" },
			{ 139000026, "Complete_pre_2" },
			{ 139000027, "Complete_C1_1" },
			{ 139000029, "Complete_C1_2" },
			{ 139000030, "Complete_C1_3" },
			{ 139000031, "Complete_C1_4" },
			{ 114000020, "Complete_C1_5" },
			{ 140000004, "Complete_C1_6" }
		};
		_chinaReportMap = new Dictionary<int, string>
		{
			{ 139000025, "event_12" },
			{ 139000026, "event_13" },
			{ 139000027, "event_14" },
			{ 139000029, "event_15" },
			{ 139000030, "event_16" },
			{ 139000031, "event_17" },
			{ 114000020, "event_18" },
			{ 140000004, "event_19" }
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_globalReportMap = null;
		_chinaReportMap = null;
	}
}
