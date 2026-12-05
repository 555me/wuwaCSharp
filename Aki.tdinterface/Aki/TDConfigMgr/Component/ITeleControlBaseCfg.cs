using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITeleControlBaseCfg
{
	protected Aki.TDConfigMgr.Component.Fb.ITeleControlBaseCfg? FbInstance;

	protected ITeleControlBaseCfg_SetValue? PocoInterface;

	public virtual string CommonConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CommonConfig;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.CommonConfig;
		}
		set
		{
			GetOrCreatePoco().CommonConfig = value;
		}
	}

	public virtual bool? CanRotate
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CanRotate;
			}
			return PocoInterface?.CanRotate;
		}
		set
		{
			GetOrCreatePoco().CanRotate = value;
		}
	}

	public virtual bool? InitialGravity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitialGravity;
			}
			return PocoInterface?.InitialGravity;
		}
		set
		{
			GetOrCreatePoco().InitialGravity = value;
		}
	}

	private ITeleControlBaseCfg_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleControlBaseCfg 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleControlBaseCfg_SetValue());
	}

	public static ITeleControlBaseCfg Create(Aki.TDConfigMgr.Component.Fb.ITeleControlBaseCfg? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleControlBaseCfg
		{
			FbInstance = instance
		};
	}

	public static ITeleControlBaseCfg CreateFromSetValue(ITeleControlBaseCfg_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleControlBaseCfg
		{
			PocoInterface = value
		};
	}

	public ITeleControlBaseCfg_SetValue ToSetValue()
	{
		return new ITeleControlBaseCfg_SetValue
		{
			CommonConfig = CommonConfig,
			CanRotate = CanRotate,
			InitialGravity = InitialGravity
		};
	}
}
