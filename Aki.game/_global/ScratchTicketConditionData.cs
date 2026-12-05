using System;
using Aki.Config;
using Aki.Protocol;

public class ScratchTicketConditionData
{
	public int Id;

	private Nullable Config;

	private EScratchTicketConditionType ConditionType = EScratchTicketConditionType.DailyLogin;

	private int Progress;

	private int FinishCount;

	public void Init(ScratchCardTimeInfo condition)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Id = condition.Id;
		Config = ActivityScratchTicketConfig.Instance.GetScratchTicketConditionConfig(Id);
		if (Config.HasValue)
		{
			ScratchCardTimesRe value = Config.Value;
			ConditionType = (EScratchTicketConditionType)value.TaskType;
			RefreshCondition(condition);
		}
	}

	public void RefreshCondition(ScratchCardTimeInfo condition)
	{
		Progress = condition.Progress;
		FinishCount = condition.FinishCount;
	}

	public bool IsFinish()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		int finishCount = FinishCount;
		ScratchCardTimesRe value = Config.Value;
		return finishCount >= value.RefreshTimesLimit;
	}

	public string GetConditionDesc()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		ScratchCardTimesRe value = Config.Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.TaskName, (string)null);
		if (ConditionType == EScratchTicketConditionType.DailyLogin)
		{
			return localTextNew;
		}
		value = Config.Value;
		int[] array = value.TaskParams();
		if (array.Length == 0)
		{
			Log.Instance.Error((ELogModule)244, (ELogAuthor)59, "刮刮乐ScratchCardTimesRe参数TaskParams配置错误", new ReadOnlySpan<(string, object)>(("Id", (object)Id)));
			return "";
		}
		string[] array2 = new string[4]
		{
			array[0].ToString(),
			Progress.ToString(),
			FinishCount.ToString(),
			null
		};
		value = Config.Value;
		array2[3] = value.RefreshTimesLimit.ToString();
		return StringUtils.Format(localTextNew, array2);
	}

	public string GetConditionTypeName()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ScratchCardTimesRe value = Config.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.TaskTypeName, (string)null);
	}
}
