namespace CSharpScript.Game.Module.SolarSchool;

public interface ISolarSchoolAffairsViewHandler
{
	void OnViewReady(SolarSchoolAffairsView view);

	void OnChoiceSelected(int optionId);

	void OnFinished();

	void OnViewClosed();
}
