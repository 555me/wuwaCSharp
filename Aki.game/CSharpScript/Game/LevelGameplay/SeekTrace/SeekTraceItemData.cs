using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.SeekTrace;

public class SeekTraceItemData
{
	public ESeekTraceItemEffectType ItemType;

	public int[] BasePosition = new int[2];

	public readonly List<int[]> FilledPositionOffsetList = new List<int[]>();

	public readonly HashSet<int> FilledIndexSet = new HashSet<int>();

	public bool IsValid = true;
}
