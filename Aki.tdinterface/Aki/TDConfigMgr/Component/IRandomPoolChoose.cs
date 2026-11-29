using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRandomPoolChoose : IMonsterChooseType
{
	protected new Aki.TDConfigMgr.Component.Fb.IRandomPoolChoose? FbInstance;

	protected new IRandomPoolChoose_SetValue? PocoInterface;

	private List<IRandomPoolConfig> _RandomPoolConfigsCache;

	private bool _RandomPoolConfigsInited;

	public override EMonsterChooseType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMonsterChooseType.RandomPoolChoose;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IRandomPoolConfig> RandomPoolConfigs
	{
		get
		{
			if (_RandomPoolConfigsInited)
			{
				return _RandomPoolConfigsCache;
			}
			_RandomPoolConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IRandomPoolConfig> randomPoolConfigs = FbInstance.RandomPoolConfigs;
				if (randomPoolConfigs != null)
				{
					_RandomPoolConfigsCache = new List<IRandomPoolConfig>(randomPoolConfigs.Count);
					for (int i = 0; i < randomPoolConfigs.Count; i++)
					{
						_RandomPoolConfigsCache.Add(IRandomPoolConfig.Create(randomPoolConfigs[i]));
					}
				}
			}
			else
			{
				_RandomPoolConfigsCache = PocoInterface?.RandomPoolConfigs;
			}
			return _RandomPoolConfigsCache;
		}
		set
		{
			GetOrCreatePoco().RandomPoolConfigs = value;
			_RandomPoolConfigsInited = false;
		}
	}

	private IRandomPoolChoose_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRandomPoolChoose 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRandomPoolChoose_SetValue());
	}

	public static IRandomPoolChoose Create(Aki.TDConfigMgr.Component.Fb.IRandomPoolChoose? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRandomPoolChoose
		{
			FbInstance = instance
		};
	}

	public static IRandomPoolChoose CreateFromSetValue(IRandomPoolChoose_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRandomPoolChoose
		{
			PocoInterface = value
		};
	}

	public new IRandomPoolChoose_SetValue ToSetValue()
	{
		return new IRandomPoolChoose_SetValue
		{
			Type = Type,
			RandomPoolConfigs = RandomPoolConfigs
		};
	}
}
