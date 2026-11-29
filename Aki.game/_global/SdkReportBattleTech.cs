using System;
using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportBattleTech : SdkReportData, IStaticVariableResetter
{
	public int TreeConfigId;

	public int NodeId;

	private static IReadOnlyDictionary<int, string>? _globalReportMap;

	private static IReadOnlyDictionary<int, string> GlobalReportMap => _globalReportMap;

	public SdkReportBattleTech(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	static SdkReportBattleTech()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static bool IfNeedReport(int treeId, int nodeId)
	{
		if ((treeId == 139000025 && (nodeId == 6 || nodeId == 10 || nodeId == 91)) || (treeId == 139000026 && 132 == nodeId) || (treeId == 139000026 && 16 == nodeId))
		{
			return true;
		}
		return false;
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return GlobalReportMap.GetValueOrDefault(NodeId, "");
		}
		return "";
	}

	protected override string GetEventDataJson()
	{
		base.EventData = new Dictionary<string, string>();
		base.EventData["eventId"] = "101803";
		base.EventData["TreeId"] = TreeConfigId.ToString();
		base.EventData["StepId"] = NodeId.ToString();
		return ((SdkReportData)this).GetEventDataJson();
	}

	public static void CreateStaticDefaultValue()
	{
		_globalReportMap = new Dictionary<int, string>
		{
			{ 6, "Beginner_level_Battle_Teach_Finish" },
			{ 10, "Intermediater_level_Battle_Teach_Finish" },
			{ 91, "Advanced_level_Battle_Teach_Finish" },
			{ 132, "capture_Teach_Finish" },
			{ 16, "Prologue_Task_Finish" }
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_globalReportMap = null;
	}
}
