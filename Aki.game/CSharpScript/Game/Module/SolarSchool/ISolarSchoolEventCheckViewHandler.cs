namespace CSharpScript.Game.Module.SolarSchool;

public interface ISolarSchoolEventCheckViewHandler
{
	void OnViewReady(SolarSchoolEventCheckView view);

	void OnChoiceSelected(int optionId);

	void OnJudgeAnimFinished();

	void OnResultConfirmed();

	void OnViewClosed();
}
