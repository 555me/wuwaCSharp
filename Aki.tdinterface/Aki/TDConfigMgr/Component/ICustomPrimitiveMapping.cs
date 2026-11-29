using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICustomPrimitiveMapping
{
	protected Aki.TDConfigMgr.Component.Fb.ICustomPrimitiveMapping? FbInstance;

	protected ICustomPrimitiveMapping_SetValue? PocoInterface;

	public virtual string KeyPrefix
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeyPrefix;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.KeyPrefix;
		}
		set
		{
			GetOrCreatePoco().KeyPrefix = value;
		}
	}

	public virtual int Index
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Index;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Index;
		}
		set
		{
			GetOrCreatePoco().Index = value;
		}
	}

	private ICustomPrimitiveMapping_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomPrimitiveMapping 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomPrimitiveMapping_SetValue());
	}

	public static ICustomPrimitiveMapping Create(Aki.TDConfigMgr.Component.Fb.ICustomPrimitiveMapping? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomPrimitiveMapping
		{
			FbInstance = instance
		};
	}

	public static ICustomPrimitiveMapping CreateFromSetValue(ICustomPrimitiveMapping_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomPrimitiveMapping
		{
			PocoInterface = value
		};
	}

	public ICustomPrimitiveMapping_SetValue ToSetValue()
	{
		return new ICustomPrimitiveMapping_SetValue
		{
			KeyPrefix = KeyPrefix,
			Index = Index
		};
	}
}
