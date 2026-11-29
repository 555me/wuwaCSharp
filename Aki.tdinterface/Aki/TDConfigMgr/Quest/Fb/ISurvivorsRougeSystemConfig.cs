using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISurvivorsRougeSystemConfig : IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISurvivorsRougeSystemConfig Instance;

	private List<ISurvivorsRougeSystemVar> _VarsCache;

	private bool _VarsInited;

	public override EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public virtual List<ISurvivorsRougeSystemVar> Vars
	{
		get
		{
			if (_VarsInited)
			{
				return _VarsCache;
			}
			_VarsInited = true;
			int varsLength = Instance.VarsLength;
			_VarsCache = new List<ISurvivorsRougeSystemVar>(varsLength);
			for (int i = 0; i < varsLength; i++)
			{
				_VarsCache.Add(ISurvivorsRougeSystemVar.Create(Instance.Vars(i)));
			}
			return _VarsCache;
		}
	}

	public static ISurvivorsRougeSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISurvivorsRougeSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISurvivorsRougeSystemConfig
		{
			Instance = instance.Value
		};
	}
}
