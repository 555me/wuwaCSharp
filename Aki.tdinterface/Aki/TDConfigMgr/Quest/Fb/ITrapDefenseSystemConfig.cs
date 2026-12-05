using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrapDefenseSystemConfig : IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseSystemConfig Instance;

	private List<ITrapDefenseSystemVar> _VarsCache;

	private bool _VarsInited;

	public override EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public virtual int TrapDefenseId => Instance.TrapDefenseId;

	public virtual List<ITrapDefenseSystemVar> Vars
	{
		get
		{
			if (_VarsInited)
			{
				return _VarsCache;
			}
			_VarsInited = true;
			int varsLength = Instance.VarsLength;
			_VarsCache = new List<ITrapDefenseSystemVar>(varsLength);
			for (int i = 0; i < varsLength; i++)
			{
				_VarsCache.Add(ITrapDefenseSystemVar.Create(Instance.Vars(i)));
			}
			return _VarsCache;
		}
	}

	public static ITrapDefenseSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrapDefenseSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrapDefenseSystemConfig
		{
			Instance = instance.Value
		};
	}
}
