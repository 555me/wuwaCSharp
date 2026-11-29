using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcDeathInteract
{
	protected Aki.TDConfigMgr.Component.Fb.INpcDeathInteract? FbInstance;

	protected INpcDeathInteract_SetValue? PocoInterface;

	private IMontageId _MontageCache;

	private bool _MontageInited;

	public virtual IMontageId? Montage
	{
		get
		{
			if (_MontageInited)
			{
				return _MontageCache;
			}
			_MontageInited = true;
			if (FbInstance != null)
			{
				_MontageCache = IMontageId.Create(FbInstance.Montage);
			}
			else
			{
				_MontageCache = PocoInterface?.Montage;
			}
			return _MontageCache;
		}
		set
		{
			GetOrCreatePoco().Montage = value;
			_MontageInited = false;
		}
	}

	public virtual string? MaterialDa
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaterialDa;
			}
			return PocoInterface?.MaterialDa;
		}
		set
		{
			GetOrCreatePoco().MaterialDa = value;
		}
	}

	private INpcDeathInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcDeathInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcDeathInteract_SetValue());
	}

	public static INpcDeathInteract Create(Aki.TDConfigMgr.Component.Fb.INpcDeathInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcDeathInteract
		{
			FbInstance = instance
		};
	}

	public static INpcDeathInteract CreateFromSetValue(INpcDeathInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcDeathInteract
		{
			PocoInterface = value
		};
	}

	public INpcDeathInteract_SetValue ToSetValue()
	{
		return new INpcDeathInteract_SetValue
		{
			Montage = Montage,
			MaterialDa = MaterialDa
		};
	}
}
