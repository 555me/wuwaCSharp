using CSharpScript.Launcher.Define.SimpleTabel;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class RoleVoiceLanguageTableRow : TableBaseRow
{
	public int LanguageId;

	public string Text = "";

	public override object GetId()
	{
		return LanguageId;
	}
}
