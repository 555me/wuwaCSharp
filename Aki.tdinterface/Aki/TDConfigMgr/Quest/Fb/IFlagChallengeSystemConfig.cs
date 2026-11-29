using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IFlagChallengeSystemConfig : IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IFlagChallengeSystemConfig Instance;

	private List<IFlagChallengeSystemVar> _VarsCache;

	private bool _VarsInited;

	public override EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public virtual List<IFlagChallengeSystemVar> Vars
	{
		get
		{
			if (_VarsInited)
			{
				return _VarsCache;
			}
			_VarsInited = true;
			int varsLength = Instance.VarsLength;
			_VarsCache = new List<IFlagChallengeSystemVar>(varsLength);
			for (int i = 0; i < varsLength; i++)
			{
				_VarsCache.Add(IFlagChallengeSystemVar.Create(Instance.Vars(i)));
			}
			return _VarsCache;
		}
	}

	public static IFlagChallengeSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IFlagChallengeSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlagChallengeSystemConfig
		{
			Instance = instance.Value
		};
	}
}
