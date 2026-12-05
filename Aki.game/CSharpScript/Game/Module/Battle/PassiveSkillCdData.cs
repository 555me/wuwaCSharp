using System.Collections.Generic;

namespace CSharpScript.Game.Module.Battle;

public class PassiveSkillCdData
{
	public readonly Dictionary<long, PassiveSkillCdInfo> SkillCdInfoMap = new Dictionary<long, PassiveSkillCdInfo>();

	public readonly Dictionary<long, long> ServerSkillCd = new Dictionary<long, long>();

	public void Clear()
	{
		SkillCdInfoMap.Clear();
	}
}
