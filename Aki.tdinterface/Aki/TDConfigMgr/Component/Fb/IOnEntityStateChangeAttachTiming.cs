using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IOnEntityStateChangeAttachTiming : IAttachTiming
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IOnEntityStateChangeAttachTiming Instance;

	private List<IAttachTimingEntityStateConfig> _StateConfigsCache;

	private bool _StateConfigsInited;

	public override EAttachTimingType Type => (EAttachTimingType)Instance.Type;

	public virtual List<IAttachTimingEntityStateConfig> StateConfigs
	{
		get
		{
			if (_StateConfigsInited)
			{
				return _StateConfigsCache;
			}
			_StateConfigsInited = true;
			int stateConfigsLength = Instance.StateConfigsLength;
			_StateConfigsCache = new List<IAttachTimingEntityStateConfig>(stateConfigsLength);
			for (int i = 0; i < stateConfigsLength; i++)
			{
				_StateConfigsCache.Add(IAttachTimingEntityStateConfig.Create(Instance.StateConfigs(i)));
			}
			return _StateConfigsCache;
		}
	}

	public static IOnEntityStateChangeAttachTiming Create(Aki.UniverseEditor.Interface.Fbs.Component.IOnEntityStateChangeAttachTiming? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOnEntityStateChangeAttachTiming
		{
			Instance = instance.Value
		};
	}
}
