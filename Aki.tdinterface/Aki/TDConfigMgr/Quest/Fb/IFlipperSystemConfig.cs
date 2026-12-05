using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IFlipperSystemConfig : IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IFlipperSystemConfig Instance;

	private List<IFlipperSystemVar> _VarsCache;

	private bool _VarsInited;

	public override EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public virtual List<IFlipperSystemVar> Vars
	{
		get
		{
			if (_VarsInited)
			{
				return _VarsCache;
			}
			_VarsInited = true;
			int varsLength = Instance.VarsLength;
			_VarsCache = new List<IFlipperSystemVar>(varsLength);
			for (int i = 0; i < varsLength; i++)
			{
				_VarsCache.Add(IFlipperSystemVar.Create(Instance.Vars(i)));
			}
			return _VarsCache;
		}
	}

	public static IFlipperSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IFlipperSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlipperSystemConfig
		{
			Instance = instance.Value
		};
	}
}
