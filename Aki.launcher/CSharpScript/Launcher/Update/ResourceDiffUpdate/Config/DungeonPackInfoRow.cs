using System.Collections.Generic;
using CSharpScript.Launcher.Define.SimpleTabel;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class DungeonPackInfoRow : TableBaseRow
{
	public int DungeonId;

	public string Umap = "";

	public List<int> OwnerBlockIds = new List<int>();

	public string BlockPakName = "";

	public List<int> ReachableBlockIds = new List<int>();

	public override object GetId()
	{
		return DungeonId;
	}
}
