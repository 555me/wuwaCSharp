namespace CSharpScript.Game.Module.SolarSchool;

public interface ISolarSchoolProgressCondition
{
	void RestoreProgress(int progress);

	int GetSaveProgress();
}
