using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IStartSlidePerformType
{
	protected Aki.TDConfigMgr.Action.Fb.IStartSlidePerformType? FbInstance;

	protected IStartSlidePerformType_SetValue? PocoInterface;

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

	private IStartSlidePerformType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStartSlidePerformType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStartSlidePerformType_SetValue());
	}

	public static IStartSlidePerformType Create(Aki.TDConfigMgr.Action.Fb.IStartSlidePerformType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStartSlidePerformType
		{
			FbInstance = instance
		};
	}

	public static IStartSlidePerformType CreateFromSetValue(IStartSlidePerformType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStartSlidePerformType
		{
			PocoInterface = value
		};
	}

	public IStartSlidePerformType_SetValue ToSetValue()
	{
		return new IStartSlidePerformType_SetValue
		{
			Type = Type
		};
	}
}
