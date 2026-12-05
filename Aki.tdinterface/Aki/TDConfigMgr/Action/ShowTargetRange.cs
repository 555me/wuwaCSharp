using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ShowTargetRange : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ShowTargetRange? FbInstance;

	protected ShowTargetRange_SetValue? PocoInterface;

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

	private ShowTargetRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ShowTargetRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ShowTargetRange_SetValue());
	}

	public static ShowTargetRange Create(Aki.TDConfigMgr.Action.Fb.ShowTargetRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ShowTargetRange
		{
			FbInstance = instance
		};
	}

	public static ShowTargetRange CreateFromSetValue(ShowTargetRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ShowTargetRange
		{
			PocoInterface = value
		};
	}

	public ShowTargetRange_SetValue ToSetValue()
	{
		return new ShowTargetRange_SetValue
		{
			RangeEntities = RangeEntities,
			DelayShow = DelayShow
		};
	}
}
