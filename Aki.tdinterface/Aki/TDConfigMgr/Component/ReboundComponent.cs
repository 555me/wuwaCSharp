using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ReboundComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ReboundComponent? FbInstance;

	protected new ReboundComponent_SetValue? PocoInterface;

	private IForwardFrontRebound _OptionCache;

	private bool _OptionInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual long BulletId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BulletId;
			}
			if (PocoInterface == null)
			{
				return 0L;
			}
			return PocoInterface.BulletId;
		}
		set
		{
			GetOrCreatePoco().BulletId = value;
		}
	}

	public virtual IForwardFrontRebound Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			if (FbInstance != null)
			{
				_OptionCache = IForwardFrontRebound.Create(FbInstance.Option);
			}
			else
			{
				_OptionCache = PocoInterface?.Option;
			}
			return _OptionCache;
		}
		set
		{
			GetOrCreatePoco().Option = value;
			_OptionInited = false;
		}
	}

	private ReboundComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ReboundComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ReboundComponent_SetValue());
	}

	public static ReboundComponent Create(Aki.TDConfigMgr.Component.Fb.ReboundComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ReboundComponent
		{
			FbInstance = instance
		};
	}

	public static ReboundComponent CreateFromSetValue(ReboundComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ReboundComponent
		{
			PocoInterface = value
		};
	}

	public new ReboundComponent_SetValue ToSetValue()
	{
		return new ReboundComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			BulletId = BulletId,
			Option = Option
		};
	}
}
