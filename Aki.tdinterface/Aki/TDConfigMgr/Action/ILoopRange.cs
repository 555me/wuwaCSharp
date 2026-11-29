using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILoopRange
{
	protected Aki.TDConfigMgr.Action.Fb.ILoopRange? FbInstance;

	protected ILoopRange_SetValue? PocoInterface;

	public virtual string LeftMark
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LeftMark;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.LeftMark;
		}
		set
		{
			GetOrCreatePoco().LeftMark = value;
		}
	}

	public virtual string RightMark
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RightMark;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.RightMark;
		}
		set
		{
			GetOrCreatePoco().RightMark = value;
		}
	}

	private ILoopRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILoopRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILoopRange_SetValue());
	}

	public static ILoopRange Create(Aki.TDConfigMgr.Action.Fb.ILoopRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILoopRange
		{
			FbInstance = instance
		};
	}

	public static ILoopRange CreateFromSetValue(ILoopRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILoopRange
		{
			PocoInterface = value
		};
	}

	public ILoopRange_SetValue ToSetValue()
	{
		return new ILoopRange_SetValue
		{
			LeftMark = LeftMark,
			RightMark = RightMark
		};
	}
}
