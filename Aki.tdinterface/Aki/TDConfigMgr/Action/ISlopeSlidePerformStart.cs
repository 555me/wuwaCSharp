using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISlopeSlidePerformStart : IStartSlidePerformType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISlopeSlidePerformStart? FbInstance;

	protected new ISlopeSlidePerformStart_SetValue? PocoInterface;

	public override ESlidePerformType Type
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

	public virtual string SlopeSlidePerformDaPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SlopeSlidePerformDaPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SlopeSlidePerformDaPath;
		}
		set
		{
			GetOrCreatePoco().SlopeSlidePerformDaPath = value;
		}
	}

	private ISlopeSlidePerformStart_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISlopeSlidePerformStart 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISlopeSlidePerformStart_SetValue());
	}

	public static ISlopeSlidePerformStart Create(Aki.TDConfigMgr.Action.Fb.ISlopeSlidePerformStart? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISlopeSlidePerformStart
		{
			FbInstance = instance
		};
	}

	public static ISlopeSlidePerformStart CreateFromSetValue(ISlopeSlidePerformStart_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISlopeSlidePerformStart
		{
			PocoInterface = value
		};
	}

	public new ISlopeSlidePerformStart_SetValue ToSetValue()
	{
		return new ISlopeSlidePerformStart_SetValue
		{
			Type = Type,
			SlopeSlidePerformDaPath = SlopeSlidePerformDaPath
		};
	}
}
