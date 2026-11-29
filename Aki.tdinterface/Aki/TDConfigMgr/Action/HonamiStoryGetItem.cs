using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class HonamiStoryGetItem : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.HonamiStoryGetItem? FbInstance;

	protected HonamiStoryGetItem_SetValue? PocoInterface;

	public virtual int ActivityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActivityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ActivityId;
		}
		set
		{
			GetOrCreatePoco().ActivityId = value;
		}
	}

	public virtual List<int> ItemId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ItemId;
			}
			return PocoInterface?.ItemId;
		}
		set
		{
			GetOrCreatePoco().ItemId = value;
		}
	}

	private HonamiStoryGetItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("HonamiStoryGetItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new HonamiStoryGetItem_SetValue());
	}

	public static HonamiStoryGetItem Create(Aki.TDConfigMgr.Action.Fb.HonamiStoryGetItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new HonamiStoryGetItem
		{
			FbInstance = instance
		};
	}

	public static HonamiStoryGetItem CreateFromSetValue(HonamiStoryGetItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new HonamiStoryGetItem
		{
			PocoInterface = value
		};
	}

	public HonamiStoryGetItem_SetValue ToSetValue()
	{
		return new HonamiStoryGetItem_SetValue
		{
			ActivityId = ActivityId,
			ItemId = ItemId
		};
	}
}
