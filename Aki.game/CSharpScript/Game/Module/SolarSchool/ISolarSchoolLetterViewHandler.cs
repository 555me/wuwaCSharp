namespace CSharpScript.Game.Module.SolarSchool;

public interface ISolarSchoolLetterViewHandler
{
	ELetterAnimType StartAnimType { get; set; }

	void OnViewReady(SolarSchoolLetterView view);

	void OnOpeningFinished();

	void OnPageTypingFinished();

	void OnContinueClicked();

	void OnViewClosed();
}
