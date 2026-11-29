using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorRadioDisableByRangeEntities : IMotorRadioDisableRange
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorRadioDisableByRangeEntities Instance;

	private List<int> _RangeEntitiesCache;

	private bool _RangeEntitiesInited;

	public override EMotorRadioDisableRangeType Type => (EMotorRadioDisableRangeType)Instance.Type;

	public virtual List<int> RangeEntities
	{
		get
		{
			if (_RangeEntitiesInited)
			{
				return _RangeEntitiesCache;
			}
			_RangeEntitiesInited = true;
			int rangeEntitiesLength = Instance.RangeEntitiesLength;
			_RangeEntitiesCache = new List<int>(rangeEntitiesLength);
			for (int i = 0; i < rangeEntitiesLength; i++)
			{
				_RangeEntitiesCache.Add(Instance.RangeEntities(i));
			}
			return _RangeEntitiesCache;
		}
	}

	public static IMotorRadioDisableByRangeEntities Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorRadioDisableByRangeEntities? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorRadioDisableByRangeEntities
		{
			Instance = instance.Value
		};
	}
}
