using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DestroySummonedEntities : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DestroySummonedEntities? FbInstance;

	protected DestroySummonedEntities_SetValue? PocoInterface;

	private IDestroySummonedVehicle _DestroyEntitiesConfigCache;

	private bool _DestroyEntitiesConfigInited;

	public virtual IDestroySummonedVehicle DestroyEntitiesConfig
	{
		get
		{
			if (_DestroyEntitiesConfigInited)
			{
				return _DestroyEntitiesConfigCache;
			}
			_DestroyEntitiesConfigInited = true;
			if (FbInstance != null)
			{
				_DestroyEntitiesConfigCache = IDestroySummonedVehicle.Create(FbInstance.DestroyEntitiesConfig);
			}
			else
			{
				_DestroyEntitiesConfigCache = PocoInterface?.DestroyEntitiesConfig;
			}
			return _DestroyEntitiesConfigCache;
		}
		set
		{
			GetOrCreatePoco().DestroyEntitiesConfig = value;
			_DestroyEntitiesConfigInited = false;
		}
	}

	private DestroySummonedEntities_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DestroySummonedEntities 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DestroySummonedEntities_SetValue());
	}

	public static DestroySummonedEntities Create(Aki.TDConfigMgr.Action.Fb.DestroySummonedEntities? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DestroySummonedEntities
		{
			FbInstance = instance
		};
	}

	public static DestroySummonedEntities CreateFromSetValue(DestroySummonedEntities_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DestroySummonedEntities
		{
			PocoInterface = value
		};
	}

	public DestroySummonedEntities_SetValue ToSetValue()
	{
		return new DestroySummonedEntities_SetValue
		{
			DestroyEntitiesConfig = DestroyEntitiesConfig
		};
	}
}
