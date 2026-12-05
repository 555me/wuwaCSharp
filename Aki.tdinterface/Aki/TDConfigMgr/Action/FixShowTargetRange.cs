using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FixShowTargetRange : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FixShowTargetRange? FbInstance;

	protected FixShowTargetRange_SetValue? PocoInterface;

	public virtual List<int> RangeEntities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RangeEntities;
			}
			return PocoInterface?.RangeEntities;
		}
		set
		{
			GetOrCreatePoco().RangeEntities = value;
		}
	}

	public virtual bool DelayShow
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayShow;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.DelayShow;
		}
		set
		{
			GetOrCreatePoco().DelayShow = value;
		}
	}

	private FixShowTargetRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FixShowTargetRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FixShowTargetRange_SetValue());
	}

	public static FixShowTargetRange Create(Aki.TDConfigMgr.Action.Fb.FixShowTargetRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FixShowTargetRange
		{
			FbInstance = instance
		};
	}

	public static FixShowTargetRange CreateFromSetValue(FixShowTargetRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FixShowTargetRange
		{
			PocoInterface = value
		};
	}

	public FixShowTargetRange_SetValue ToSetValue()
	{
		return new FixShowTargetRange_SetValue
		{
			RangeEntities = RangeEntities,
			DelayShow = DelayShow
		};
	}
}
