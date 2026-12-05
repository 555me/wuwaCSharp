using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorRadioDisableByAreaId : IMotorRadioDisableRange
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorRadioDisableByAreaId Instance;

	private List<int> _AreaIdListCache;

	private bool _AreaIdListInited;

	public override EMotorRadioDisableRangeType Type => (EMotorRadioDisableRangeType)Instance.Type;

	public virtual List<int> AreaIdList
	{
		get
		{
			if (_AreaIdListInited)
			{
				return _AreaIdListCache;
			}
			_AreaIdListInited = true;
			int areaIdListLength = Instance.AreaIdListLength;
			_AreaIdListCache = new List<int>(areaIdListLength);
			for (int i = 0; i < areaIdListLength; i++)
			{
				_AreaIdListCache.Add(Instance.AreaIdList(i));
			}
			return _AreaIdListCache;
		}
	}

	public static IMotorRadioDisableByAreaId Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorRadioDisableByAreaId? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorRadioDisableByAreaId
		{
			Instance = instance.Value
		};
	}
}
