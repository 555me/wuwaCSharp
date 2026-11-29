using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITempleGuid
{
	protected Aki.TDConfigMgr.Component.Fb.ITempleGuid? FbInstance;

	protected ITempleGuid_SetValue? PocoInterface;

	public virtual int TempleGuid
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TempleGuid;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TempleGuid;
		}
		set
		{
			GetOrCreatePoco().TempleGuid = value;
		}
	}

	private ITempleGuid_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITempleGuid 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITempleGuid_SetValue());
	}

	public static ITempleGuid Create(Aki.TDConfigMgr.Component.Fb.ITempleGuid? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITempleGuid
		{
			FbInstance = instance
		};
	}

	public static ITempleGuid CreateFromSetValue(ITempleGuid_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITempleGuid
		{
			PocoInterface = value
		};
	}

	public ITempleGuid_SetValue ToSetValue()
	{
		return new ITempleGuid_SetValue
		{
			TempleGuid = TempleGuid
		};
	}
}
