using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IMotorFightSystemConfig : IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IMotorFightSystemConfig Instance;

	private List<IMotorFightSystemVar> _VarsCache;

	private bool _VarsInited;

	public override EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public virtual List<IMotorFightSystemVar> Vars
	{
		get
		{
			if (_VarsInited)
			{
				return _VarsCache;
			}
			_VarsInited = true;
			int varsLength = Instance.VarsLength;
			_VarsCache = new List<IMotorFightSystemVar>(varsLength);
			for (int i = 0; i < varsLength; i++)
			{
				_VarsCache.Add(IMotorFightSystemVar.Create(Instance.Vars(i)));
			}
			return _VarsCache;
		}
	}

	public static IMotorFightSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IMotorFightSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorFightSystemConfig
		{
			Instance = instance.Value
		};
	}
}
