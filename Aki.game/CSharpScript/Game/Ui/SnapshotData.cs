using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class SnapshotData
{
	public int? InTimeFlowViewId;

	public UiViewInfoForTimeDilation? CacheTimeDilationData;

	public UiViewInfoForTimeDilation? TimeDilationData;

	public HashSet<string> CacheTimeDilationTagSet = new HashSet<string>();

	public HashSet<string> WaitSetTimeDilationTagSet = new HashSet<string>();

	public List<int> ViewIdList = new List<int>();

	public Dictionary<int, UiViewInfoForTimeDilation> TimeDilationMap = new Dictionary<int, UiViewInfoForTimeDilation>();
}
