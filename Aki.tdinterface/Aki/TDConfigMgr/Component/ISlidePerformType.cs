using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISlidePerformType
{
	protected Aki.TDConfigMgr.Component.Fb.ISlidePerformType? FbInstance;

	protected ISlidePerformType_SetValue? PocoInterface;

	public virtual ESlidePerformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESlidePerformType.SlopeSlide;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISlidePerformType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISlidePerformType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISlidePerformType_SetValue());
	}

	public static ISlidePerformType Create(Aki.TDConfigMgr.Component.Fb.ISlidePerformType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISlidePerformType
		{
			FbInstance = instance
		};
	}

	public static ISlidePerformType CreateFromSetValue(ISlidePerformType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISlidePerformType
		{
			PocoInterface = value
		};
	}

	public ISlidePerformType_SetValue ToSetValue()
	{
		return new ISlidePerformType_SetValue
		{
			Type = Type
		};
	}
}
