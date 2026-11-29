using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SummonEntity : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SummonEntity? FbInstance;

	protected SummonEntity_SetValue? PocoInterface;

	private ISummonVehicle _SummonEntityConfigCache;

	private bool _SummonEntityConfigInited;

	public virtual ISummonVehicle SummonEntityConfig
	{
		get
		{
			if (_SummonEntityConfigInited)
			{
				return _SummonEntityConfigCache;
			}
			_SummonEntityConfigInited = true;
			if (FbInstance != null)
			{
				_SummonEntityConfigCache = ISummonVehicle.Create(FbInstance.SummonEntityConfig);
			}
			else
			{
				_SummonEntityConfigCache = PocoInterface?.SummonEntityConfig;
			}
			return _SummonEntityConfigCache;
		}
		set
		{
			GetOrCreatePoco().SummonEntityConfig = value;
			_SummonEntityConfigInited = false;
		}
	}

	private SummonEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SummonEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SummonEntity_SetValue());
	}

	public static SummonEntity Create(Aki.TDConfigMgr.Action.Fb.SummonEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SummonEntity
		{
			FbInstance = instance
		};
	}

	public static SummonEntity CreateFromSetValue(SummonEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SummonEntity
		{
			PocoInterface = value
		};
	}

	public SummonEntity_SetValue ToSetValue()
	{
		return new SummonEntity_SetValue
		{
			SummonEntityConfig = SummonEntityConfig
		};
	}
}
