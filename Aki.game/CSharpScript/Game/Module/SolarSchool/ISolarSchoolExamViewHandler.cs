namespace CSharpScript.Game.Module.SolarSchool;

public interface ISolarSchoolExamViewHandler
{
	void OnViewReady(SolarSchoolExamView view);

	void OnChoiceSelected(int choiceId);

	void OnResultConfirmed();

	void OnViewClosed();
}
