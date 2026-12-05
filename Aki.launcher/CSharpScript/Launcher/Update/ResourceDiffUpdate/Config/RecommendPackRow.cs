using System.Collections.Generic;
using CSharpScript.Launcher.Define.SimpleTabel;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class RecommendPackRow : TableBaseRow
{
	public int Id;

	public List<int> FinishQuest = new List<int>();

	public List<int> UnfinishQuest = new List<int>();

	public List<int> Source = new List<int>();

	public List<int> VideoQuestId = new List<int>();

	public override object GetId()
	{
		return Id;
	}
}
