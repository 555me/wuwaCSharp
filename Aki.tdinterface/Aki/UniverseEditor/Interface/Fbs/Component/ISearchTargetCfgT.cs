using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISearchTargetCfgT
{
	public List<IEntityAngleWeightT> AngleWeight { get; set; }

	public List<IEntityCategoryWeightT> LockConditions { get; set; }

	public bool IgnoreDistanceWeight { get; set; }

	public byte NullMask { get; set; }

	public ISearchTargetCfgT()
	{
		AngleWeight = null;
		LockConditions = null;
		IgnoreDistanceWeight = false;
		NullMask = 0;
	}
}
