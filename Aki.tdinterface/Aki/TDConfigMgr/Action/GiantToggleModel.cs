using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class GiantToggleModel : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.GiantToggleModel? FbInstance;

	protected GiantToggleModel_SetValue? PocoInterface;

	public virtual bool IsEnabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEnabled;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsEnabled;
		}
		set
		{
			GetOrCreatePoco().IsEnabled = value;
		}
	}

	private GiantToggleModel_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("GiantToggleModel 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new GiantToggleModel_SetValue());
	}

	public static GiantToggleModel Create(Aki.TDConfigMgr.Action.Fb.GiantToggleModel? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new GiantToggleModel
		{
			FbInstance = instance
		};
	}

	public static GiantToggleModel CreateFromSetValue(GiantToggleModel_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new GiantToggleModel
		{
			PocoInterface = value
		};
	}

	public GiantToggleModel_SetValue ToSetValue()
	{
		return new GiantToggleModel_SetValue
		{
			IsEnabled = IsEnabled
		};
	}
}
