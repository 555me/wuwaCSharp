using System.Collections.Generic;
using CSharpScript.Launcher.Define.SimpleTabel;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class RecallConfigRow : TableBaseRow
{
	public int RecallId;

	public List<int> QuestIds = new List<int>();

	public override object GetId()
	{
		return RecallId;
	}
}
