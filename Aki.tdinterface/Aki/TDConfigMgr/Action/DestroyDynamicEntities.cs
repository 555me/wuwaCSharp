using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DestroyDynamicEntities : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DestroyDynamicEntities? FbInstance;

	protected DestroyDynamicEntities_SetValue? PocoInterface;

	private IDestroyVisionDisplay _DestroyEntitiesConfigCache;

	private bool _DestroyEntitiesConfigInited;

	public virtual IDestroyVisionDisplay DestroyEntitiesConfig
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
				_DestroyEntitiesConfigCache = IDestroyVisionDisplay.Create(FbInstance.DestroyEntitiesConfig);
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

	private DestroyDynamicEntities_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DestroyDynamicEntities 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DestroyDynamicEntities_SetValue());
	}

	public static DestroyDynamicEntities Create(Aki.TDConfigMgr.Action.Fb.DestroyDynamicEntities? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DestroyDynamicEntities
		{
			FbInstance = instance
		};
	}

	public static DestroyDynamicEntities CreateFromSetValue(DestroyDynamicEntities_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DestroyDynamicEntities
		{
			PocoInterface = value
		};
	}

	public DestroyDynamicEntities_SetValue ToSetValue()
	{
		return new DestroyDynamicEntities_SetValue
		{
			DestroyEntitiesConfig = DestroyEntitiesConfig
		};
	}
}
