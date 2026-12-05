using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcGenerateTypeBase
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcGenerateTypeBase? FbInstance;

	protected IPasserbyNpcGenerateTypeBase_SetValue? PocoInterface;

	public virtual EPasserbyNpcGenerateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcGenerateType.RandomStand;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPasserbyNpcGenerateTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcGenerateTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcGenerateTypeBase_SetValue());
	}

	public static IPasserbyNpcGenerateTypeBase Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcGenerateTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcGenerateTypeBase
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcGenerateTypeBase CreateFromSetValue(IPasserbyNpcGenerateTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcGenerateTypeBase
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcGenerateTypeBase_SetValue ToSetValue()
	{
		return new IPasserbyNpcGenerateTypeBase_SetValue
		{
			Type = Type
		};
	}
}
