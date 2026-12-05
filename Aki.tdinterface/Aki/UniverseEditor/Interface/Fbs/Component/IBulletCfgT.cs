using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBulletCfgT
{
	public List<TBulletCreateConditionUnion> CreateConditions { get; set; }

	public IBulletCfgT()
	{
		CreateConditions = null;
	}
}
