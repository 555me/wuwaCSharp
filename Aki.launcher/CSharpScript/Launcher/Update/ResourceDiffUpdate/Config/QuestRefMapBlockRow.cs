using System.Collections.Generic;
using CSharpScript.Launcher.Define.SimpleTabel;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class QuestRefMapBlockRow : TableBaseRow
{
	public int QuestId;

	public List<int> MapBlockId = new List<int>();

	public override object GetId()
	{
		return QuestId;
	}
}
