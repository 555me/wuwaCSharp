using Aki.Config;
using CSharpScript.Game.Ui;

public class Theme26UnlockTipView : UiViewBase, IUiViewResource
{
	public Theme26UnlockTipView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}

	public string GetExtraResourceId(object? param = null)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ActivityLongShanData activityLongShanData = param as ActivityLongShanData;
		LongShanUiConfig activityUiConfig = ActivityLongShanController.Instance.GetActivityUiConfig(activityLongShanData.Id);
		return activityUiConfig.OpenTipId;
	}
}
