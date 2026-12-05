using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IAtomicProcessStoveCoreFall : IAtomicProcessBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IAtomicProcessStoveCoreFall Instance;

	private List<int> _SplineEntityIdsCache;

	private bool _SplineEntityIdsInited;

	public override EAtomicProcess Type => (EAtomicProcess)Instance.Type;

	public virtual List<int> SplineEntityIds
	{
		get
		{
			if (_SplineEntityIdsInited)
			{
				return _SplineEntityIdsCache;
			}
			_SplineEntityIdsInited = true;
			int splineEntityIdsLength = Instance.SplineEntityIdsLength;
			_SplineEntityIdsCache = new List<int>(splineEntityIdsLength);
			for (int i = 0; i < splineEntityIdsLength; i++)
			{
				_SplineEntityIdsCache.Add(Instance.SplineEntityIds(i));
			}
			return _SplineEntityIdsCache;
		}
	}

	public static IAtomicProcessStoveCoreFall Create(Aki.UniverseEditor.Interface.Fbs.Quest.IAtomicProcessStoveCoreFall? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAtomicProcessStoveCoreFall
		{
			Instance = instance.Value
		};
	}
}
