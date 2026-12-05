using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckMonsterBattleAttributeT
{
	public ETargetBattleAttribute Type { get; set; }

	public IHealthAttributeToTargetT Option { get; set; }

	public List<int> EntityIds { get; set; }

	public ICheckMonsterBattleAttributeT()
	{
		Type = ETargetBattleAttribute.Player;
		Option = null;
		EntityIds = null;
	}
}
