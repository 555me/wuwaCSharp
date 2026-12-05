using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClearPlayBubble : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClearPlayBubble? FbInstance;

	protected ClearPlayBubble_SetValue? PocoInterface;

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	public virtual bool? OnlyClearRedDot
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OnlyClearRedDot;
			}
			return PocoInterface?.OnlyClearRedDot;
		}
		set
		{
			GetOrCreatePoco().OnlyClearRedDot = value;
		}
	}

	private ClearPlayBubble_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ClearPlayBubble 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ClearPlayBubble_SetValue());
	}

	public static ClearPlayBubble Create(Aki.TDConfigMgr.Action.Fb.ClearPlayBubble? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClearPlayBubble
		{
			FbInstance = instance
		};
	}

	public static ClearPlayBubble CreateFromSetValue(ClearPlayBubble_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClearPlayBubble
		{
			PocoInterface = value
		};
	}

	public ClearPlayBubble_SetValue ToSetValue()
	{
		return new ClearPlayBubble_SetValue
		{
			EntityIds = EntityIds,
			OnlyClearRedDot = OnlyClearRedDot
		};
	}
}
