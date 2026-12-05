using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInhaledDestroySelf : IInhaledPerResultType
{
	protected new Aki.TDConfigMgr.Component.Fb.IInhaledDestroySelf? FbInstance;

	protected new IInhaledDestroySelf_SetValue? PocoInterface;

	public override EInhaledPerResultType Type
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

	private IInhaledDestroySelf_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInhaledDestroySelf 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInhaledDestroySelf_SetValue());
	}

	public static IInhaledDestroySelf Create(Aki.TDConfigMgr.Component.Fb.IInhaledDestroySelf? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInhaledDestroySelf
		{
			FbInstance = instance
		};
	}

	public static IInhaledDestroySelf CreateFromSetValue(IInhaledDestroySelf_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInhaledDestroySelf
		{
			PocoInterface = value
		};
	}

	public new IInhaledDestroySelf_SetValue ToSetValue()
	{
		return new IInhaledDestroySelf_SetValue
		{
			Type = Type
		};
	}
}
