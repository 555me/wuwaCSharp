using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveSendScConfig : ILiveScOperation
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveSendScConfig Instance;

	private List<ILiveScConfig> _ScListCache;

	private bool _ScListInited;

	public override ELiveScOperationType Type => (ELiveScOperationType)Instance.Type;

	public virtual List<ILiveScConfig> ScList
	{
		get
		{
			if (_ScListInited)
			{
				return _ScListCache;
			}
			_ScListInited = true;
			int scListLength = Instance.ScListLength;
			_ScListCache = new List<ILiveScConfig>(scListLength);
			for (int i = 0; i < scListLength; i++)
			{
				_ScListCache.Add(ILiveScConfig.Create(Instance.ScList(i)));
			}
			return _ScListCache;
		}
	}

	public static ILiveSendScConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveSendScConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveSendScConfig
		{
			Instance = instance.Value
		};
	}
}
