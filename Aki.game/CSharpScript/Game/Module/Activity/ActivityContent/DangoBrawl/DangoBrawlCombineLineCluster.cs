using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public struct DangoBrawlCombineLineCluster
{
	public DangoBrawlCombineRowData Row;

	public int MainUid;

	public int[] MemberUids;

	public (int FromUid, int ToUid)[] Edges;

	public Dictionary<int, FVector2D> UidToLgui;
}
