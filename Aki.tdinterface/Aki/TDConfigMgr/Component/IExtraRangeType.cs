using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExtraRangeType
{
	protected Aki.TDConfigMgr.Component.Fb.IExtraRangeType? FbInstance;

	protected IExtraRangeType_SetValue? PocoInterface;

	public virtual EExtraRangeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExtraRangeType.SunSpiritBlock;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IExtraRangeType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExtraRangeType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExtraRangeType_SetValue());
	}

	public static IExtraRangeType Create(Aki.TDConfigMgr.Component.Fb.IExtraRangeType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExtraRangeType
		{
			FbInstance = instance
		};
	}

	public static IExtraRangeType CreateFromSetValue(IExtraRangeType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExtraRangeType
		{
			PocoInterface = value
		};
	}

	public IExtraRangeType_SetValue ToSetValue()
	{
		return new IExtraRangeType_SetValue
		{
			Type = Type
		};
	}
}
