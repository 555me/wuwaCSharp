using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitLogicChangeByPartHit : IHitLogicType
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitLogicChangeByPartHit? FbInstance;

	protected new IHitLogicChangeByPartHit_SetValue? PocoInterface;

	private List<IPartHitConfig> _PartHitConfigCache;

	private bool _PartHitConfigInited;

	public override EHitLogicType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHitLogicType.ChangeNextState;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IPartHitConfig> PartHitConfig
	{
		get
		{
			if (_PartHitConfigInited)
			{
				return _PartHitConfigCache;
			}
			_PartHitConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IPartHitConfig> partHitConfig = FbInstance.PartHitConfig;
				if (partHitConfig != null)
				{
					_PartHitConfigCache = new List<IPartHitConfig>(partHitConfig.Count);
					for (int i = 0; i < partHitConfig.Count; i++)
					{
						_PartHitConfigCache.Add(IPartHitConfig.Create(partHitConfig[i]));
					}
				}
			}
			else
			{
				_PartHitConfigCache = PocoInterface?.PartHitConfig;
			}
			return _PartHitConfigCache;
		}
		set
		{
			GetOrCreatePoco().PartHitConfig = value;
			_PartHitConfigInited = false;
		}
	}

	private IHitLogicChangeByPartHit_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitLogicChangeByPartHit 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitLogicChangeByPartHit_SetValue());
	}

	public static IHitLogicChangeByPartHit Create(Aki.TDConfigMgr.Component.Fb.IHitLogicChangeByPartHit? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitLogicChangeByPartHit
		{
			FbInstance = instance
		};
	}

	public static IHitLogicChangeByPartHit CreateFromSetValue(IHitLogicChangeByPartHit_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitLogicChangeByPartHit
		{
			PocoInterface = value
		};
	}

	public new IHitLogicChangeByPartHit_SetValue ToSetValue()
	{
		return new IHitLogicChangeByPartHit_SetValue
		{
			Type = Type,
			PartHitConfig = PartHitConfig
		};
	}
}
