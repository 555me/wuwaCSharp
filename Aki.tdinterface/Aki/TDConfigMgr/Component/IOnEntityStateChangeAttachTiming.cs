using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IOnEntityStateChangeAttachTiming : IAttachTiming
{
	protected new Aki.TDConfigMgr.Component.Fb.IOnEntityStateChangeAttachTiming? FbInstance;

	protected new IOnEntityStateChangeAttachTiming_SetValue? PocoInterface;

	private List<IAttachTimingEntityStateConfig> _StateConfigsCache;

	private bool _StateConfigsInited;

	public override EAttachTimingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAttachTimingType.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IAttachTimingEntityStateConfig> StateConfigs
	{
		get
		{
			if (_StateConfigsInited)
			{
				return _StateConfigsCache;
			}
			_StateConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IAttachTimingEntityStateConfig> stateConfigs = FbInstance.StateConfigs;
				if (stateConfigs != null)
				{
					_StateConfigsCache = new List<IAttachTimingEntityStateConfig>(stateConfigs.Count);
					for (int i = 0; i < stateConfigs.Count; i++)
					{
						_StateConfigsCache.Add(IAttachTimingEntityStateConfig.Create(stateConfigs[i]));
					}
				}
			}
			else
			{
				_StateConfigsCache = PocoInterface?.StateConfigs;
			}
			return _StateConfigsCache;
		}
		set
		{
			GetOrCreatePoco().StateConfigs = value;
			_StateConfigsInited = false;
		}
	}

	private IOnEntityStateChangeAttachTiming_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOnEntityStateChangeAttachTiming 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOnEntityStateChangeAttachTiming_SetValue());
	}

	public static IOnEntityStateChangeAttachTiming Create(Aki.TDConfigMgr.Component.Fb.IOnEntityStateChangeAttachTiming? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOnEntityStateChangeAttachTiming
		{
			FbInstance = instance
		};
	}

	public static IOnEntityStateChangeAttachTiming CreateFromSetValue(IOnEntityStateChangeAttachTiming_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOnEntityStateChangeAttachTiming
		{
			PocoInterface = value
		};
	}

	public new IOnEntityStateChangeAttachTiming_SetValue ToSetValue()
	{
		return new IOnEntityStateChangeAttachTiming_SetValue
		{
			Type = Type,
			StateConfigs = StateConfigs
		};
	}
}
