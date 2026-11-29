using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelDate
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelDate? FbInstance;

	protected IVisualNovelDate_SetValue? PocoInterface;

	public virtual int Month
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Month;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Month;
		}
		set
		{
			GetOrCreatePoco().Month = value;
		}
	}

	public virtual int Day
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Day;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Day;
		}
		set
		{
			GetOrCreatePoco().Day = value;
		}
	}

	private IVisualNovelDate_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelDate 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelDate_SetValue());
	}

	public static IVisualNovelDate Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelDate? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelDate
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelDate CreateFromSetValue(IVisualNovelDate_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelDate
		{
			PocoInterface = value
		};
	}

	public IVisualNovelDate_SetValue ToSetValue()
	{
		return new IVisualNovelDate_SetValue
		{
			Month = Month,
			Day = Day
		};
	}
}
