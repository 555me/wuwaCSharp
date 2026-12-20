using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcSource
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSource? FbInstance;

	protected IPasserbyNpcSource_SetValue? PocoInterface;

	public virtual EPasserbyNpcSource Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcSource.Template;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPasserbyNpcSource_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcSource_SetValue());
	}

	public static IPasserbyNpcSource Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSource? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcSource
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcSource CreateFromSetValue(IPasserbyNpcSource_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcSource
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcSource_SetValue ToSetValue()
	{
		return new IPasserbyNpcSource_SetValue
		{
			Type = Type
		};
	}
}
