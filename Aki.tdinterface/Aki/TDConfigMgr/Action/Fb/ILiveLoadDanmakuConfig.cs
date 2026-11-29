using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveLoadDanmakuConfig : ILiveDanmakuOperation
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveLoadDanmakuConfig Instance;

	private List<ILiveDanmakuPool> _DanmakuPoolsCache;

	private bool _DanmakuPoolsInited;

	public override ELiveDanmakuOperationType Type => (ELiveDanmakuOperationType)Instance.Type;

	public virtual List<ILiveDanmakuPool> DanmakuPools
	{
		get
		{
			if (_DanmakuPoolsInited)
			{
				return _DanmakuPoolsCache;
			}
			_DanmakuPoolsInited = true;
			int danmakuPoolsLength = Instance.DanmakuPoolsLength;
			_DanmakuPoolsCache = new List<ILiveDanmakuPool>(danmakuPoolsLength);
			for (int i = 0; i < danmakuPoolsLength; i++)
			{
				_DanmakuPoolsCache.Add(ILiveDanmakuPool.Create(Instance.DanmakuPools(i)));
			}
			return _DanmakuPoolsCache;
		}
	}

	public virtual float? SendInterval
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.SendInterval;
		}
	}

	public virtual int? TrackCount
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.TrackCount;
		}
	}

	public virtual ELiveDanmakuLinkType LinkType => (ELiveDanmakuLinkType)Instance.LinkType;

	public static ILiveLoadDanmakuConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveLoadDanmakuConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveLoadDanmakuConfig
		{
			Instance = instance.Value
		};
	}
}
