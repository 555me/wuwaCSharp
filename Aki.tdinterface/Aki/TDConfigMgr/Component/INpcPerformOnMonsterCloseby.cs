using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcPerformOnMonsterCloseby
{
	protected Aki.TDConfigMgr.Component.Fb.INpcPerformOnMonsterCloseby? FbInstance;

	protected INpcPerformOnMonsterCloseby_SetValue? PocoInterface;

	private IMontageId _MontageCache;

	private bool _MontageInited;

	private IBubbleIndex _BubbleCache;

	private bool _BubbleInited;

	public virtual float Range
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Range;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Range;
		}
		set
		{
			GetOrCreatePoco().Range = value;
		}
	}

	public virtual IMontageId Montage
	{
		get
		{
			if (_MontageInited)
			{
				return _MontageCache;
			}
			_MontageInited = true;
			if (FbInstance != null)
			{
				_MontageCache = IMontageId.Create(FbInstance.Montage);
			}
			else
			{
				_MontageCache = PocoInterface?.Montage;
			}
			return _MontageCache;
		}
		set
		{
			GetOrCreatePoco().Montage = value;
			_MontageInited = false;
		}
	}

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

	private INpcPerformOnMonsterCloseby_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcPerformOnMonsterCloseby 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcPerformOnMonsterCloseby_SetValue());
	}

	public static INpcPerformOnMonsterCloseby Create(Aki.TDConfigMgr.Component.Fb.INpcPerformOnMonsterCloseby? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcPerformOnMonsterCloseby
		{
			FbInstance = instance
		};
	}

	public static INpcPerformOnMonsterCloseby CreateFromSetValue(INpcPerformOnMonsterCloseby_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcPerformOnMonsterCloseby
		{
			PocoInterface = value
		};
	}

	public INpcPerformOnMonsterCloseby_SetValue ToSetValue()
	{
		return new INpcPerformOnMonsterCloseby_SetValue
		{
			Range = Range,
			Montage = Montage,
			Bubble = Bubble,
			BubbleRate = BubbleRate
		};
	}
}
