using System;
using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportDirectBuy : SdkReportData, IStaticVariableResetter
{
	public int PayItemId;

	private static IReadOnlyDictionary<int, string>? _globalReportMap;

	private static IReadOnlyDictionary<int, string> GlobalReportMap => _globalReportMap;

	public SdkReportDirectBuy(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	static SdkReportDirectBuy()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static bool IfNeedReport(int payId)
	{
		if (payId == 42 || payId == 43 || payId == 44 || payId == 45)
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
		return "";
	}

	public static void CreateStaticDefaultValue()
	{
		_globalReportMap = new Dictionary<int, string>
		{
			{ 42, "Monthly_card" },
			{ 43, "BattlePass_Primary" },
			{ 44, "BattlePass_HIGH" },
			{ 45, "BattlePass_Primary_To_HIGH" }
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_globalReportMap = null;
	}
}
