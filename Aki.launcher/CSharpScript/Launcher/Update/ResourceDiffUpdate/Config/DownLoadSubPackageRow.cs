using System.Collections.Generic;
using CSharpScript.Launcher.Define.SimpleTabel;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class DownLoadSubPackageRow : TableBaseRow
{
	public int Id;

	public int Version;

	public int SortId;

	public int Type;

	public int BelongBranch = 1;

	public List<int> Area = new List<int>();

	public bool BelongKey;

	public string Title = "";

	public override object GetId()
	{
		return Id;
	}
}
