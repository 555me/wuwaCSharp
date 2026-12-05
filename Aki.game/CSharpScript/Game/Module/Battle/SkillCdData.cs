using System.Collections.Generic;

namespace CSharpScript.Game.Module.Battle;

public class SkillCdData
{
	public readonly Dictionary<int, int> SkillId2GroupIdMap = new Dictionary<int, int>();

	public readonly Dictionary<int, GroupSkillCdInfo> GroupSkillCdInfoMap = new Dictionary<int, GroupSkillCdInfo>();

	private int ShareGroupGenerator;

	public readonly Dictionary<int, List<long>> ServerSkillCd = new Dictionary<int, List<long>>();

	public readonly Dictionary<int, List<long>> ServerGroupSkillCd = new Dictionary<int, List<long>>();

	public bool NeedTick = true;

	public int GenerateCdShareGroupId(int groupId)
	{
		if (groupId == 0)
		{
			ShareGroupGenerator++;
			return ShareGroupGenerator;
		}
		return groupId;
	}

	public void Clear()
	{
		SkillId2GroupIdMap.Clear();
		GroupSkillCdInfoMap.Clear();
		ShareGroupGenerator = 0;
	}
}
