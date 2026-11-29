using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStateRepPerfItem
{
	protected Aki.TDConfigMgr.Component.Fb.IStateRepPerfItem? FbInstance;

	protected IStateRepPerfItem_SetValue? PocoInterface;

	public virtual string StateTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StateTag;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.StateTag;
		}
		set
		{
			GetOrCreatePoco().StateTag = value;
		}
	}

	public virtual IStateRepPerfBase ReplacePerformance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ReplacePerformance;
			}
			return PocoInterface?.ReplacePerformance;
		}
		set
		{
			GetOrCreatePoco().ReplacePerformance = value;
		}
	}

	private IStateRepPerfItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateRepPerfItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateRepPerfItem_SetValue());
	}

	public static IStateRepPerfItem Create(Aki.TDConfigMgr.Component.Fb.IStateRepPerfItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateRepPerfItem
		{
			FbInstance = instance
		};
	}

	public static IStateRepPerfItem CreateFromSetValue(IStateRepPerfItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateRepPerfItem
		{
			PocoInterface = value
		};
	}

	public IStateRepPerfItem_SetValue ToSetValue()
	{
		return new IStateRepPerfItem_SetValue
		{
			StateTag = StateTag,
			ReplacePerformance = ReplacePerformance
		};
	}
}
