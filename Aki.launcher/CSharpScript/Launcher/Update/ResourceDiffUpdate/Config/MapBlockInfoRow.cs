using System.Collections.Generic;
using CSharpScript.Launcher.Define.SimpleTabel;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class MapBlockInfoRow : TableBaseRow
{
	public int BlockId;

	public int MapId;

	public string PackName = "";

	public string BlockDatalayer = "";

	public string RegionName = "";

	public List<Vector2D> RegionBoxes = new List<Vector2D>();

	public override object GetId()
	{
		return BlockId;
	}
}
