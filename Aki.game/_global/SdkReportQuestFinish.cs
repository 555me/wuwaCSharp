using System;
using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportQuestFinish : SdkReportData, IStaticVariableResetter
{
	public int QuestId;

	private static IReadOnlyDictionary<int, string>? _globalReportMap;

	private static IReadOnlyDictionary<int, string> GlobalReportMap => _globalReportMap;

	public SdkReportQuestFinish(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	static SdkReportQuestFinish()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static bool IfNeedReport(int questId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (questId == 139000026 && (int)QuestNewModel.Instance.GetQuestState(questId) == 3)
		{
			return true;
		}
		return false;
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return GlobalReportMap.GetValueOrDefault(QuestId, "");
		}
		return "";
	}

	protected override string GetEventDataJson()
	{
		if (QuestId == 139000026)
		{
			base.EventData = new Dictionary<string, string>();
			base.EventData["eventId"] = "101805";
			base.EventData["QuestId"] = QuestId.ToString();
		}
		return ((SdkReportData)this).GetEventDataJson();
	}

	public static void CreateStaticDefaultValue()
	{
		_globalReportMap = new Dictionary<int, string> { { 139000026, "Prologue_Task_Finish" } };
	}

	public static void ResetStaticDefaultValue()
	{
		_globalReportMap = null;
	}
}
