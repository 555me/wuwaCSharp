using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFillType
{
	protected Aki.TDConfigMgr.Component.Fb.IFillType? FbInstance;

	protected IFillType_SetValue? PocoInterface;

	public virtual EFillType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFillType.Fixed;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFillType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFillType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFillType_SetValue());
	}

	public static IFillType Create(Aki.TDConfigMgr.Component.Fb.IFillType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFillType
		{
			FbInstance = instance
		};
	}

	public static IFillType CreateFromSetValue(IFillType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFillType
		{
			PocoInterface = value
		};
	}

	public IFillType_SetValue ToSetValue()
	{
		return new IFillType_SetValue
		{
			Type = Type
		};
	}
}
