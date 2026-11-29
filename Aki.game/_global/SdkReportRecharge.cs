using System;
using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportRecharge : SdkReportData, IStaticVariableResetter
{
	public int PayItemId;

	private static IReadOnlyDictionary<int, string>? _globalReportMap;

	private static IReadOnlyDictionary<int, string>? _chinaReportMap;

	private static IReadOnlyDictionary<int, string> GlobalReportMap => _globalReportMap;

	private static IReadOnlyDictionary<int, string> ChinaReportMap => _chinaReportMap;

	public SdkReportRecharge(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	static SdkReportRecharge()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static bool IfNeedReport(int payId)
	{
		if (payId >= 1 && payId <= 6)
		{
			return true;
		}
		return false;
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return GlobalReportMap.GetValueOrDefault(PayItemId, "");
		}
		return ChinaReportMap.GetValueOrDefault(PayItemId, "");
	}

	public static void CreateStaticDefaultValue()
	{
		_globalReportMap = new Dictionary<int, string>
		{
			{ 1, "Purchase_099" },
			{ 2, "Purchase_499" },
			{ 3, "Purchase_1499" },
			{ 4, "Purchase_2999" },
			{ 5, "Purchase_4999" },
			{ 6, "Purchase_9999" }
		};
		_chinaReportMap = new Dictionary<int, string>
		{
			{ 1, "event_5" },
			{ 2, "event_6" },
			{ 3, "event_7" },
			{ 4, "event_8" },
			{ 5, "event_9" },
			{ 6, "event_10" }
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_globalReportMap = null;
		_chinaReportMap = null;
	}
}
