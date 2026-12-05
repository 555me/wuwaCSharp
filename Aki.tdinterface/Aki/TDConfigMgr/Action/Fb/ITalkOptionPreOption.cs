using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionPreOption : ITalkOptionPreConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionPreOption Instance;

	private List<int> _PreOptionsCache;

	private bool _PreOptionsInited;

	public override ETalkOptionPreConditionType Type => (ETalkOptionPreConditionType)Instance.Type;

	public virtual List<int> PreOptions
	{
		get
		{
			if (_PreOptionsInited)
			{
				return _PreOptionsCache;
			}
			_PreOptionsInited = true;
			int preOptionsLength = Instance.PreOptionsLength;
			_PreOptionsCache = new List<int>(preOptionsLength);
			for (int i = 0; i < preOptionsLength; i++)
			{
				_PreOptionsCache.Add(Instance.PreOptions(i));
			}
			return _PreOptionsCache;
		}
	}

	public static ITalkOptionPreOption Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionPreOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionPreOption
		{
			Instance = instance.Value
		};
	}
}
