using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcPerformBubble
{
	protected Aki.TDConfigMgr.Component.Fb.INpcPerformBubble? FbInstance;

	protected INpcPerformBubble_SetValue? PocoInterface;

	private IBubbleIndex _BubbleCache;

	private bool _BubbleInited;

	public virtual IBubbleIndex Bubble
	{
		get
		{
			if (_BubbleInited)
			{
				return _BubbleCache;
			}
			_BubbleInited = true;
			if (FbInstance != null)
			{
				_BubbleCache = IBubbleIndex.Create(FbInstance.Bubble);
			}
			else
			{
				_BubbleCache = PocoInterface?.Bubble;
			}
			return _BubbleCache;
		}
		set
		{
			GetOrCreatePoco().Bubble = value;
			_BubbleInited = false;
		}
	}

	public virtual int Rate
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Rate;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Rate;
		}
		set
		{
			GetOrCreatePoco().Rate = value;
		}
	}

	private INpcPerformBubble_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcPerformBubble 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcPerformBubble_SetValue());
	}

	public static INpcPerformBubble Create(Aki.TDConfigMgr.Component.Fb.INpcPerformBubble? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcPerformBubble
		{
			FbInstance = instance
		};
	}

	public static INpcPerformBubble CreateFromSetValue(INpcPerformBubble_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcPerformBubble
		{
			PocoInterface = value
		};
	}

	public INpcPerformBubble_SetValue ToSetValue()
	{
		return new INpcPerformBubble_SetValue
		{
			Bubble = Bubble,
			Rate = Rate
		};
	}
}
