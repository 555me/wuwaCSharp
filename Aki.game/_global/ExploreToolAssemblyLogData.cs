using Aki.Config;

public class ExploreToolAssemblyLogData : AssemblyLogData
{
	public override string AssemblyId { get; set; } = "";

	public override CommonLogData AssemblyLogInfo { get; set; } = new ExploreToolUseLogData();

	public override void SetLogDataToAssembly(IUnitLogData unitLogData)
	{
		((ExploreToolUseLogData)AssemblyLogInfo).o_report.Add(unitLogData);
	}

	public override bool CheckIsSend()
	{
		return ((ExploreToolUseLogData)AssemblyLogInfo).o_report.Count != 0;
	}

	public override void AfterSend()
	{
		((ExploreToolUseLogData)AssemblyLogInfo).o_report.Clear();
	}

	public ExploreToolAssemblyLogData(string tool_id)
	{
		SendTimePeriod = ConfigCommonParamById.GetIntConfig("LogReportPeriod_ExploreTool").Value * TimeUtil.Instance.InverseMillisecond;
		((ExploreToolUseLogData)AssemblyLogInfo).i_tool_id = tool_id;
		AssemblyId = "1026_" + tool_id;
	}
}
