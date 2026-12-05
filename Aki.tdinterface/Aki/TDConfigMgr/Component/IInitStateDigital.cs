using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInitStateDigital : IInitState
{
	protected new Aki.TDConfigMgr.Component.Fb.IInitStateDigital? FbInstance;

	protected new IInitStateDigital_SetValue? PocoInterface;

	public override EInitStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInitStateType.Birth;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInitStateDigital_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInitStateDigital 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInitStateDigital_SetValue());
	}

	public static IInitStateDigital Create(Aki.TDConfigMgr.Component.Fb.IInitStateDigital? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInitStateDigital
		{
			FbInstance = instance
		};
	}

	public static IInitStateDigital CreateFromSetValue(IInitStateDigital_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInitStateDigital
		{
			PocoInterface = value
		};
	}

	public new IInitStateDigital_SetValue ToSetValue()
	{
		return new IInitStateDigital_SetValue
		{
			Type = Type
		};
	}
}
