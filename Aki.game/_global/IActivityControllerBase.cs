using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

public interface IActivityControllerBase
{
	bool Init();

	bool Clear();

	string GetActivityResource(ActivityBaseData data);

	ActivitySubViewBase CreateSubPageComponent(ActivityBaseData data);

	void OpenView(ActivityBaseData data);

	UniTask<bool> OpenViewByViewName(EUiViewName viewName, int activityId = 0);

	ActivityBaseData CreateActivityData(ActivityData data);

	bool GetIsOpeningActivityRelativeView();

	bool GetActivityLevelUnlockState(int levelId);

	bool GetActivityMapMarkState(int markId);

	void OnActivityFirstUnlock(ActivityBaseData data);

	void OnShowActivityFirstUnlockView(ActivityBaseData data);
}
