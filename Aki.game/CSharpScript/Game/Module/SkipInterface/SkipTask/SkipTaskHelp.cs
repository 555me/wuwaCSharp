namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskHelp : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		int helpGroupId = ((!(data[0] is string s)) ? ((int)data[0]) : int.Parse(s));
		HelpController.Instance.OpenHelpById(helpGroupId);
		Finish();
	}
}
