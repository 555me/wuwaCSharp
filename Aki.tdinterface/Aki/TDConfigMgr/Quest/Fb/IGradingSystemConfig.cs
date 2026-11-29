using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IGradingSystemConfig : IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IGradingSystemConfig Instance;

	private List<IGradingSystemVar>? _VarsCache;

	private bool _VarsInited;

	public override EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public virtual int GradingSystemId => Instance.GradingSystemId;

	public virtual List<IGradingSystemVar>? Vars
	{
		get
		{
			if (_VarsInited)
			{
				return _VarsCache;
			}
			_VarsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int varsLength = Instance.VarsLength;
			_VarsCache = new List<IGradingSystemVar>(varsLength);
			for (int i = 0; i < varsLength; i++)
			{
				_VarsCache.Add(IGradingSystemVar.Create(Instance.Vars(i)));
			}
			return _VarsCache;
		}
	}

	public static IGradingSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IGradingSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGradingSystemConfig
		{
			Instance = instance.Value
		};
	}
}
