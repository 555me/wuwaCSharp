using Aki.Config;
using CSharpScript.Game.Ui;

public class Theme26MainView : SevenHillsMainView, IUiViewResource
{
	public Theme26MainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnClickStageItem(int stageId)
	{
		UiManager.Instance.OpenView(EUiViewName.Theme26StageTaskView, new object[2] { ActivityBaseData, stageId });
	}

	protected override void RefreshTitleIcon()
	{
	}

	public string GetExtraResourceId(object? param = null)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ActivityLongShanData activityLongShanData = param as ActivityLongShanData;
		LongShanUiConfig activityUiConfig = ActivityLongShanController.Instance.GetActivityUiConfig(activityLongShanData.Id);
		return activityUiConfig.MainViewId;
	}
}
