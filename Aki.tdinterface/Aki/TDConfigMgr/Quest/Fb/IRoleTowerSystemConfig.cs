using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRoleTowerSystemConfig : IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerSystemConfig Instance;

	private List<IRoleTowerSystemVar> _VarsCache;

	private bool _VarsInited;

	public override EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public virtual List<IRoleTowerSystemVar> Vars
	{
		get
		{
			if (_VarsInited)
			{
				return _VarsCache;
			}
			_VarsInited = true;
			int varsLength = Instance.VarsLength;
			_VarsCache = new List<IRoleTowerSystemVar>(varsLength);
			for (int i = 0; i < varsLength; i++)
			{
				_VarsCache.Add(IRoleTowerSystemVar.Create(Instance.Vars(i)));
			}
			return _VarsCache;
		}
	}

	public static IRoleTowerSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTowerSystemConfig
		{
			Instance = instance.Value
		};
	}
}
