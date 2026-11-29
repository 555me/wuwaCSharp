using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestMonsterHealthScoreT
{
	public EStatisticsEventType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public List<IMonsterHpPointTypeConfigT> TypeConfigs { get; set; }

	public List<IMonsterHpPointEntityConfigT> EntityConfigs { get; set; }

	public bool IsStatisticsRecoveredHp { get; set; }

	public byte NullMask { get; set; }

	public IQuestMonsterHealthScoreT()
	{
		Type = EStatisticsEventType.Collect;
		Var = null;
		TypeConfigs = null;
		EntityConfigs = null;
		IsStatisticsRecoveredHp = false;
		NullMask = 0;
	}
}
