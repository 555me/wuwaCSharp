using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPullingFoundationType
{
	protected Aki.TDConfigMgr.Component.Fb.IPullingFoundationType? FbInstance;

	protected IPullingFoundationType_SetValue? PocoInterface;

	public virtual EPullingFoundation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPullingFoundation.CategoryMatching;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPullingFoundationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPullingFoundationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPullingFoundationType_SetValue());
	}

	public static IPullingFoundationType Create(Aki.TDConfigMgr.Component.Fb.IPullingFoundationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPullingFoundationType
		{
			FbInstance = instance
		};
	}

	public static IPullingFoundationType CreateFromSetValue(IPullingFoundationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPullingFoundationType
		{
			PocoInterface = value
		};
	}

	public IPullingFoundationType_SetValue ToSetValue()
	{
		return new IPullingFoundationType_SetValue
		{
			Type = Type
		};
	}
}
