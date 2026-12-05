using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFailureConditionSequentialState : ITargetGearGroupFailureCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFailureConditionSequentialState Instance;

	private List<int> _OrderCache;

	private bool _OrderInited;

	public override ETargetGearGroupFailureCondition Type => (ETargetGearGroupFailureCondition)Instance.Type;

	public virtual List<int> Order
	{
		get
		{
			if (_OrderInited)
			{
				return _OrderCache;
			}
			_OrderInited = true;
			int orderLength = Instance.OrderLength;
			_OrderCache = new List<int>(orderLength);
			for (int i = 0; i < orderLength; i++)
			{
				_OrderCache.Add(Instance.Order(i));
			}
			return _OrderCache;
		}
	}

	public static IFailureConditionSequentialState Create(Aki.UniverseEditor.Interface.Fbs.Component.IFailureConditionSequentialState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFailureConditionSequentialState
		{
			Instance = instance.Value
		};
	}
}
