namespace CSharpScript.Game.Module.SolarSchool;

public interface ISolarSchoolForumViewHandler
{
	void OnViewReady(SolarSchoolForumView view);

	void OnLikeSelected();

	void OnContinueClicked();

	void OnViewClosed();
}
