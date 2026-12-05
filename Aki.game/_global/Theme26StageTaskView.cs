using Aki.Config;
using CSharpScript.Game.Ui;

public class Theme26StageTaskView : SevenHillsStageTaskView, IUiViewResource
{
	protected override bool IsRefreshNow => false;

	public Theme26StageTaskView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void RefreshTitleIcon()
	{
	}

	public string GetExtraResourceId(object? param = null)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!(param is object[] array) || array.Length < 2)
		{
			return "";
		}
		if (!(array[0] is ActivityLongShanData activityLongShanData))
		{
			return "";
		}
		LongShanUiConfig activityUiConfig = ActivityLongShanController.Instance.GetActivityUiConfig(activityLongShanData.Id);
		return activityUiConfig.RewardViewId;
	}
}
