using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcAwakeShow
{
	protected Aki.TDConfigMgr.Component.Fb.INpcAwakeShow? FbInstance;

	protected INpcAwakeShow_SetValue? PocoInterface;

	private IMontageId _RegisteredMontageIdCache;

	private bool _RegisteredMontageIdInited;

	public virtual IMontageId? RegisteredMontageId
	{
		get
		{
			if (_RegisteredMontageIdInited)
			{
				return _RegisteredMontageIdCache;
			}
			_RegisteredMontageIdInited = true;
			if (FbInstance != null)
			{
				_RegisteredMontageIdCache = IMontageId.Create(FbInstance.RegisteredMontageId);
			}
			else
			{
				_RegisteredMontageIdCache = PocoInterface?.RegisteredMontageId;
			}
			return _RegisteredMontageIdCache;
		}
		set
		{
			GetOrCreatePoco().RegisteredMontageId = value;
			_RegisteredMontageIdInited = false;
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

	private INpcAwakeShow_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcAwakeShow 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcAwakeShow_SetValue());
	}

	public static INpcAwakeShow Create(Aki.TDConfigMgr.Component.Fb.INpcAwakeShow? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcAwakeShow
		{
			FbInstance = instance
		};
	}

	public static INpcAwakeShow CreateFromSetValue(INpcAwakeShow_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcAwakeShow
		{
			PocoInterface = value
		};
	}

	public INpcAwakeShow_SetValue ToSetValue()
	{
		return new INpcAwakeShow_SetValue
		{
			RegisteredMontageId = RegisteredMontageId,
			MaterialDa = MaterialDa
		};
	}
}
