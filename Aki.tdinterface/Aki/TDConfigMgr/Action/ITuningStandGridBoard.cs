using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITuningStandGridBoard
{
	protected Aki.TDConfigMgr.Action.Fb.ITuningStandGridBoard? FbInstance;

	protected ITuningStandGridBoard_SetValue? PocoInterface;

	public virtual List<ETuningStandGridType> Grids
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Grids;
			}
			return PocoInterface?.Grids;
		}
		set
		{
			GetOrCreatePoco().Grids = value;
		}
	}

	private ITuningStandGridBoard_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITuningStandGridBoard 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITuningStandGridBoard_SetValue());
	}

	public static ITuningStandGridBoard Create(Aki.TDConfigMgr.Action.Fb.ITuningStandGridBoard? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITuningStandGridBoard
		{
			FbInstance = instance
		};
	}

	public static ITuningStandGridBoard CreateFromSetValue(ITuningStandGridBoard_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITuningStandGridBoard
		{
			PocoInterface = value
		};
	}

	public ITuningStandGridBoard_SetValue ToSetValue()
	{
		return new ITuningStandGridBoard_SetValue
		{
			Grids = Grids
		};
	}
}
