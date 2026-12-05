using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRogueTowerTrialSystemConfig : IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRogueTowerTrialSystemConfig Instance;

	private List<IRogueTowerTrialSystemVar> _VarsCache;

	private bool _VarsInited;

	public override EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public virtual List<IRogueTowerTrialSystemVar> Vars
	{
		get
		{
			if (_VarsInited)
			{
				return _VarsCache;
			}
			_VarsInited = true;
			int varsLength = Instance.VarsLength;
			_VarsCache = new List<IRogueTowerTrialSystemVar>(varsLength);
			for (int i = 0; i < varsLength; i++)
			{
				_VarsCache.Add(IRogueTowerTrialSystemVar.Create(Instance.Vars(i)));
			}
			return _VarsCache;
		}
	}

	public static IRogueTowerTrialSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRogueTowerTrialSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRogueTowerTrialSystemConfig
		{
			Instance = instance.Value
		};
	}
}
