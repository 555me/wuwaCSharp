using System;
using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportLevel : SdkReportData, IStaticVariableResetter
{
	public int Level;

	private static IReadOnlyList<int>? _needReportLevel;

	private static IReadOnlyDictionary<int, string>? _chinaReportMap;

	private static IReadOnlyList<int> NeedReportLevel => _needReportLevel;

	private static IReadOnlyDictionary<int, string> ChinaReportMap => _chinaReportMap;

	public SdkReportLevel(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	static SdkReportLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static bool IfNeedReport(int level)
	{
		IReadOnlyList<int> needReportLevel = NeedReportLevel;
		for (int i = 0; i < needReportLevel.Count; i++)
		{
			if (needReportLevel[i] == level)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return StringUtils.Format("Level_{0}", new string[1] { Level.ToString() });
		}
		return ChinaReportMap.GetValueOrDefault(Level, "");
	}

	public static void CreateStaticDefaultValue()
	{
		_needReportLevel = new _003C_003Ez__ReadOnlyArray<int>(new int[10] { 8, 10, 12, 15, 20, 25, 30, 35, 40, 45 });
		_chinaReportMap = new Dictionary<int, string>
		{
			{ 8, "event_20" },
			{ 10, "event_21" },
			{ 12, "event_22" },
			{ 15, "event_23" },
			{ 20, "event_24" },
			{ 25, "event_25" },
			{ 30, "event_26" },
			{ 35, "event_27" },
			{ 40, "event_28" },
			{ 45, "event_29" }
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_needReportLevel = null;
		_chinaReportMap = null;
	}
}
