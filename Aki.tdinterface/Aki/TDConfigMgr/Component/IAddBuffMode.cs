using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAddBuffMode
{
	protected Aki.TDConfigMgr.Component.Fb.IAddBuffMode? FbInstance;

	protected IAddBuffMode_SetValue? PocoInterface;

	public virtual EBuffProducerMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBuffProducerMode.Immediate;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAddBuffMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAddBuffMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAddBuffMode_SetValue());
	}

	public static IAddBuffMode Create(Aki.TDConfigMgr.Component.Fb.IAddBuffMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAddBuffMode
		{
			FbInstance = instance
		};
	}

	public static IAddBuffMode CreateFromSetValue(IAddBuffMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAddBuffMode
		{
			PocoInterface = value
		};
	}

	public IAddBuffMode_SetValue ToSetValue()
	{
		return new IAddBuffMode_SetValue
		{
			Type = Type
		};
	}
}
