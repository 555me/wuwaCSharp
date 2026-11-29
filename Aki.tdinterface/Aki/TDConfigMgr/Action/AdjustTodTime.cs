using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AdjustTodTime : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AdjustTodTime? FbInstance;

	protected AdjustTodTime_SetValue? PocoInterface;

	public virtual int Hour
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Hour;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Hour;
		}
		set
		{
			GetOrCreatePoco().Hour = value;
		}
	}

	public virtual int Min
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Min;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Min;
		}
		set
		{
			GetOrCreatePoco().Min = value;
		}
	}

	public virtual bool ShowUi
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowUi;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.ShowUi;
		}
		set
		{
			GetOrCreatePoco().ShowUi = value;
		}
	}

	private AdjustTodTime_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AdjustTodTime 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AdjustTodTime_SetValue());
	}

	public static AdjustTodTime Create(Aki.TDConfigMgr.Action.Fb.AdjustTodTime? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AdjustTodTime
		{
			FbInstance = instance
		};
	}

	public static AdjustTodTime CreateFromSetValue(AdjustTodTime_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AdjustTodTime
		{
			PocoInterface = value
		};
	}

	public AdjustTodTime_SetValue ToSetValue()
	{
		return new AdjustTodTime_SetValue
		{
			Hour = Hour,
			Min = Min,
			ShowUi = ShowUi
		};
	}
}
