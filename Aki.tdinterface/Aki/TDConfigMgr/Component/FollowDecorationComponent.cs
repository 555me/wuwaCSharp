using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class FollowDecorationComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.FollowDecorationComponent? FbInstance;

	protected new FollowDecorationComponent_SetValue? PocoInterface;

	private IFollowDecorationChairConfig _DecorationConfigCache;

	private bool _DecorationConfigInited;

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

	public virtual IFollowDecorationChairConfig DecorationConfig
	{
		get
		{
			if (_DecorationConfigInited)
			{
				return _DecorationConfigCache;
			}
			_DecorationConfigInited = true;
			if (FbInstance != null)
			{
				_DecorationConfigCache = IFollowDecorationChairConfig.Create(FbInstance.DecorationConfig);
			}
			else
			{
				_DecorationConfigCache = PocoInterface?.DecorationConfig;
			}
			return _DecorationConfigCache;
		}
		set
		{
			GetOrCreatePoco().DecorationConfig = value;
			_DecorationConfigInited = false;
		}
	}

	private FollowDecorationComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FollowDecorationComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FollowDecorationComponent_SetValue());
	}

	public static FollowDecorationComponent Create(Aki.TDConfigMgr.Component.Fb.FollowDecorationComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FollowDecorationComponent
		{
			FbInstance = instance
		};
	}

	public static FollowDecorationComponent CreateFromSetValue(FollowDecorationComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FollowDecorationComponent
		{
			PocoInterface = value
		};
	}

	public new FollowDecorationComponent_SetValue ToSetValue()
	{
		return new FollowDecorationComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			DecorationConfig = DecorationConfig
		};
	}
}
