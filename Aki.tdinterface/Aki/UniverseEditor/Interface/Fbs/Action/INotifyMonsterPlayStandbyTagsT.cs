using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INotifyMonsterPlayStandbyTagsT
{
	public ESetBattleStateType Type { get; set; }

	public List<IMonsterStandByConfigT> StandbyConfigs { get; set; }

	public byte NullMask { get; set; }

	public INotifyMonsterPlayStandbyTagsT()
	{
		Type = ESetBattleStateType.SetBattleTag;
		StandbyConfigs = null;
		NullMask = 0;
	}
}
