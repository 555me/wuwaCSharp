namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToBusinessRoleView : SkipToMoonChasingBase
{
	protected override void OnRun(params object?[] data)
	{
		string s = (string)data[0];
		if (!CheckMainViewOpen())
		{
			SkipToMap(int.Parse(s));
		}
		else
		{
			MoonChasingController.Instance.OpenHelperView();
		}
	}
}
