using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInhaledPerResultType
{
	protected Aki.TDConfigMgr.Component.Fb.IInhaledPerResultType? FbInstance;

	protected IInhaledPerResultType_SetValue? PocoInterface;

	public virtual EInhaledPerResultType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInhaledPerResultType.DestroySelf;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInhaledPerResultType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInhaledPerResultType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInhaledPerResultType_SetValue());
	}

	public static IInhaledPerResultType Create(Aki.TDConfigMgr.Component.Fb.IInhaledPerResultType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInhaledPerResultType
		{
			FbInstance = instance
		};
	}

	public static IInhaledPerResultType CreateFromSetValue(IInhaledPerResultType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInhaledPerResultType
		{
			PocoInterface = value
		};
	}

	public IInhaledPerResultType_SetValue ToSetValue()
	{
		return new IInhaledPerResultType_SetValue
		{
			Type = Type
		};
	}
}
