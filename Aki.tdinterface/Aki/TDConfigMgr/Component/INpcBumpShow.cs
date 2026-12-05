using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcBumpShow
{
	protected Aki.TDConfigMgr.Component.Fb.INpcBumpShow? FbInstance;

	protected INpcBumpShow_SetValue? PocoInterface;

	private INpcPerformBubble _BumpBubbleCache;

	private bool _BumpBubbleInited;

	public virtual INpcPerformBubble? BumpBubble
	{
		get
		{
			if (_BumpBubbleInited)
			{
				return _BumpBubbleCache;
			}
			_BumpBubbleInited = true;
			if (FbInstance != null)
			{
				_BumpBubbleCache = INpcPerformBubble.Create(FbInstance.BumpBubble);
			}
			else
			{
				_BumpBubbleCache = PocoInterface?.BumpBubble;
			}
			return _BumpBubbleCache;
		}
		set
		{
			GetOrCreatePoco().BumpBubble = value;
			_BumpBubbleInited = false;
		}
	}

	private INpcBumpShow_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcBumpShow 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcBumpShow_SetValue());
	}

	public static INpcBumpShow Create(Aki.TDConfigMgr.Component.Fb.INpcBumpShow? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcBumpShow
		{
			FbInstance = instance
		};
	}

	public static INpcBumpShow CreateFromSetValue(INpcBumpShow_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcBumpShow
		{
			PocoInterface = value
		};
	}

	public INpcBumpShow_SetValue ToSetValue()
	{
		return new INpcBumpShow_SetValue
		{
			BumpBubble = BumpBubble
		};
	}
}
