using CSharpScript.Launcher.Define.SimpleTabel;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class QuestRefVideoConfigRow : TableBaseRow
{
	public int Id;

	public int QuestId;

	public int GirlOrBoy;

	public string PakName = "";

	public override object GetId()
	{
		return Id;
	}
}
