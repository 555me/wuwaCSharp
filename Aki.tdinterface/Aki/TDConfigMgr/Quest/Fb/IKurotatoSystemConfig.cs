using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IKurotatoSystemConfig : IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IKurotatoSystemConfig Instance;

	private List<IKurotatoSystemVar> _VarsCache;

	private bool _VarsInited;

	public override EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public virtual List<IKurotatoSystemVar> Vars
	{
		get
		{
			if (_VarsInited)
			{
				return _VarsCache;
			}
			_VarsInited = true;
			int varsLength = Instance.VarsLength;
			_VarsCache = new List<IKurotatoSystemVar>(varsLength);
			for (int i = 0; i < varsLength; i++)
			{
				_VarsCache.Add(IKurotatoSystemVar.Create(Instance.Vars(i)));
			}
			return _VarsCache;
		}
	}

	public static IKurotatoSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IKurotatoSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IKurotatoSystemConfig
		{
			Instance = instance.Value
		};
	}
}
