using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckGiantRegionCultivationTriggeredUpgradeLevelT
{
	public ECondition Type { get; set; }

	public EGiantEcoType EcoType { get; set; }

	public List<int> Levels { get; set; }

	public ICheckGiantRegionCultivationTriggeredUpgradeLevelT()
	{
		Type = ECondition.CompareVar;
		EcoType = EGiantEcoType.Fire;
		Levels = null;
	}
}
