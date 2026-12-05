using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPointGroupGenerateType
{
	protected Aki.TDConfigMgr.Component.Fb.IPointGroupGenerateType? FbInstance;

	protected IPointGroupGenerateType_SetValue? PocoInterface;

	public virtual EPointGroupGenerateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPointGroupGenerateType.Layer;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPointGroupGenerateType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPointGroupGenerateType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPointGroupGenerateType_SetValue());
	}

	public static IPointGroupGenerateType Create(Aki.TDConfigMgr.Component.Fb.IPointGroupGenerateType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPointGroupGenerateType
		{
			FbInstance = instance
		};
	}

	public static IPointGroupGenerateType CreateFromSetValue(IPointGroupGenerateType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPointGroupGenerateType
		{
			PocoInterface = value
		};
	}

	public IPointGroupGenerateType_SetValue ToSetValue()
	{
		return new IPointGroupGenerateType_SetValue
		{
			Type = Type
		};
	}
}
