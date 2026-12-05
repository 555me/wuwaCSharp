using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcHitShow
{
	protected Aki.TDConfigMgr.Component.Fb.INpcHitShow? FbInstance;

	protected INpcHitShow_SetValue? PocoInterface;

	private IBubbleIndex _HitBubbleCache;

	private bool _HitBubbleInited;

	public virtual string HitMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HitMontage;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.HitMontage;
		}
		set
		{
			GetOrCreatePoco().HitMontage = value;
		}
	}

	public virtual IBubbleIndex HitBubble
	{
		get
		{
			if (_HitBubbleInited)
			{
				return _HitBubbleCache;
			}
			_HitBubbleInited = true;
			if (FbInstance != null)
			{
				_HitBubbleCache = IBubbleIndex.Create(FbInstance.HitBubble);
			}
			else
			{
				_HitBubbleCache = PocoInterface?.HitBubble;
			}
			return _HitBubbleCache;
		}
		set
		{
			GetOrCreatePoco().HitBubble = value;
			_HitBubbleInited = false;
		}
	}

	public virtual int BubbleRate
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BubbleRate;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BubbleRate;
		}
		set
		{
			GetOrCreatePoco().BubbleRate = value;
		}
	}

	private INpcHitShow_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcHitShow 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcHitShow_SetValue());
	}

	public static INpcHitShow Create(Aki.TDConfigMgr.Component.Fb.INpcHitShow? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcHitShow
		{
			FbInstance = instance
		};
	}

	public static INpcHitShow CreateFromSetValue(INpcHitShow_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcHitShow
		{
			PocoInterface = value
		};
	}

	public INpcHitShow_SetValue ToSetValue()
	{
		return new INpcHitShow_SetValue
		{
			HitMontage = HitMontage,
			HitBubble = HitBubble,
			BubbleRate = BubbleRate
		};
	}
}
