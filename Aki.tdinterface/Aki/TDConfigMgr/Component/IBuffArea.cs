using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBuffArea : IEffectAreaMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IBuffArea? FbInstance;

	protected new IBuffArea_SetValue? PocoInterface;

	private List<IBuffAreaStateConfig> _BuffConfigsCache;

	private bool _BuffConfigsInited;

	public override EEffectAreaType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEffectAreaType.BuffArea;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IBuffAreaStateConfig> BuffConfigs
	{
		get
		{
			if (_BuffConfigsInited)
			{
				return _BuffConfigsCache;
			}
			_BuffConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IBuffAreaStateConfig> buffConfigs = FbInstance.BuffConfigs;
				if (buffConfigs != null)
				{
					_BuffConfigsCache = new List<IBuffAreaStateConfig>(buffConfigs.Count);
					for (int i = 0; i < buffConfigs.Count; i++)
					{
						_BuffConfigsCache.Add(IBuffAreaStateConfig.Create(buffConfigs[i]));
					}
				}
			}
			else
			{
				_BuffConfigsCache = PocoInterface?.BuffConfigs;
			}
			return _BuffConfigsCache;
		}
		set
		{
			GetOrCreatePoco().BuffConfigs = value;
			_BuffConfigsInited = false;
		}
	}

	private IBuffArea_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBuffArea 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBuffArea_SetValue());
	}

	public static IBuffArea Create(Aki.TDConfigMgr.Component.Fb.IBuffArea? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBuffArea
		{
			FbInstance = instance
		};
	}

	public static IBuffArea CreateFromSetValue(IBuffArea_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBuffArea
		{
			PocoInterface = value
		};
	}

	public new IBuffArea_SetValue ToSetValue()
	{
		return new IBuffArea_SetValue
		{
			Type = Type,
			BuffConfigs = BuffConfigs
		};
	}
}
