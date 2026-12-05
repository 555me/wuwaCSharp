using CSharpScript.Launcher.Define.SimpleTabel;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class RefResourceQuestListRow : TableBaseRow
{
	public int BitId;

	public int QuestId;

	public int HasRefResource;

	public override object GetId()
	{
		return BitId;
	}
}
