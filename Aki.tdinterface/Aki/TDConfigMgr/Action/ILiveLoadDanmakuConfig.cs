using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveLoadDanmakuConfig : ILiveDanmakuOperation
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveLoadDanmakuConfig? FbInstance;

	protected new ILiveLoadDanmakuConfig_SetValue? PocoInterface;

	private List<ILiveDanmakuPool> _DanmakuPoolsCache;

	private bool _DanmakuPoolsInited;

	public override ELiveDanmakuOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveDanmakuOperationType.Load;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ILiveDanmakuPool> DanmakuPools
	{
		get
		{
			if (_DanmakuPoolsInited)
			{
				return _DanmakuPoolsCache;
			}
			_DanmakuPoolsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ILiveDanmakuPool> danmakuPools = FbInstance.DanmakuPools;
				if (danmakuPools != null)
				{
					_DanmakuPoolsCache = new List<ILiveDanmakuPool>(danmakuPools.Count);
					for (int i = 0; i < danmakuPools.Count; i++)
					{
						_DanmakuPoolsCache.Add(ILiveDanmakuPool.Create(danmakuPools[i]));
					}
				}
			}
			else
			{
				_DanmakuPoolsCache = PocoInterface?.DanmakuPools;
			}
			return _DanmakuPoolsCache;
		}
		set
		{
			GetOrCreatePoco().DanmakuPools = value;
			_DanmakuPoolsInited = false;
		}
	}

	public virtual float? SendInterval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SendInterval;
			}
			return PocoInterface?.SendInterval;
		}
		set
		{
			GetOrCreatePoco().SendInterval = value;
		}
	}

	public virtual int? TrackCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrackCount;
			}
			return PocoInterface?.TrackCount;
		}
		set
		{
			GetOrCreatePoco().TrackCount = value;
		}
	}

	public virtual ELiveDanmakuLinkType LinkType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LinkType;
			}
			if (PocoInterface == null)
			{
				return ELiveDanmakuLinkType.KeepCurrent;
			}
			return PocoInterface.LinkType;
		}
		set
		{
			GetOrCreatePoco().LinkType = value;
		}
	}

	private ILiveLoadDanmakuConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveLoadDanmakuConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveLoadDanmakuConfig_SetValue());
	}

	public static ILiveLoadDanmakuConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveLoadDanmakuConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveLoadDanmakuConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveLoadDanmakuConfig CreateFromSetValue(ILiveLoadDanmakuConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveLoadDanmakuConfig
		{
			PocoInterface = value
		};
	}

	public new ILiveLoadDanmakuConfig_SetValue ToSetValue()
	{
		return new ILiveLoadDanmakuConfig_SetValue
		{
			Type = Type,
			DanmakuPools = DanmakuPools,
			SendInterval = SendInterval,
			TrackCount = TrackCount,
			LinkType = LinkType
		};
	}
}
