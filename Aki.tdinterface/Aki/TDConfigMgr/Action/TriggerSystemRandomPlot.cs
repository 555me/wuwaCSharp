using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TriggerSystemRandomPlot : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TriggerSystemRandomPlot? FbInstance;

	protected TriggerSystemRandomPlot_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private TriggerSystemRandomPlot_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TriggerSystemRandomPlot 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TriggerSystemRandomPlot_SetValue());
	}

	public static TriggerSystemRandomPlot Create(Aki.TDConfigMgr.Action.Fb.TriggerSystemRandomPlot? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TriggerSystemRandomPlot
		{
			FbInstance = instance
		};
	}

	public static TriggerSystemRandomPlot CreateFromSetValue(TriggerSystemRandomPlot_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TriggerSystemRandomPlot
		{
			PocoInterface = value
		};
	}

	public TriggerSystemRandomPlot_SetValue ToSetValue()
	{
		return new TriggerSystemRandomPlot_SetValue
		{
			Id = Id
		};
	}
}
