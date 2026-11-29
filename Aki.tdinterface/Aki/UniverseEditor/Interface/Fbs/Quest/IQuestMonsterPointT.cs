using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestMonsterPointT
{
	public EStatisticsEventType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public EElementCategory DamageElementType { get; set; }

	public ESkillCategory SkillCategory { get; set; }

	public List<int> KillByEntities { get; set; }

	public bool KilledByAny { get; set; }

	public List<IMonsterPointTypeConfigT> TypeConfigs { get; set; }

	public List<IMonsterPointEntityConfigT> EntityConfigs { get; set; }

	public bool OnlyCountThisTreeAwakeEntities { get; set; }

	public IBindCrossSceneSyncKillMonsterT BindCrossSceneSyncKillMonster { get; set; }

	public byte NullMask { get; set; }

	public IQuestMonsterPointT()
	{
		Type = EStatisticsEventType.Collect;
		Var = null;
		DamageElementType = EElementCategory.Element0;
		SkillCategory = ESkillCategory.Normal;
		KillByEntities = null;
		KilledByAny = false;
		TypeConfigs = null;
		EntityConfigs = null;
		OnlyCountThisTreeAwakeEntities = false;
		BindCrossSceneSyncKillMonster = null;
		NullMask = 0;
	}
}
