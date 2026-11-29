using Aki.TDConfigMgr.Quest;

public class BtCustomUiConfig(int sourceOfAdd, IQuestScheduleConfig customUiConfig)
{
	public readonly int SourceOfAdd = sourceOfAdd;

	public IQuestScheduleConfig CustomUiConfig = customUiConfig;
}
