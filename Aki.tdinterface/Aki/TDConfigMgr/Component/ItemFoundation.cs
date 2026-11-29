using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ItemFoundation : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ItemFoundation? FbInstance;

	protected new ItemFoundation_SetValue? PocoInterface;

	private IAdsortTransform _AdsorptionPointCache;

	private bool _AdsorptionPointInited;

	private IEntityMatch _AdsorptionMatchCache;

	private bool _AdsorptionMatchInited;

	private IEntityMatch _ActiveMatchCache;

	private bool _ActiveMatchInited;

	private IItemChangeAdsorbateState _ChangeAdsorbateStateCache;

	private bool _ChangeAdsorbateStateInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual IAdsortTransform AdsorptionPoint
	{
		get
		{
			if (_AdsorptionPointInited)
			{
				return _AdsorptionPointCache;
			}
			_AdsorptionPointInited = true;
			if (FbInstance != null)
			{
				_AdsorptionPointCache = IAdsortTransform.Create(FbInstance.AdsorptionPoint);
			}
			else
			{
				_AdsorptionPointCache = PocoInterface?.AdsorptionPoint;
			}
			return _AdsorptionPointCache;
		}
		set
		{
			GetOrCreatePoco().AdsorptionPoint = value;
			_AdsorptionPointInited = false;
		}
	}

	public virtual IEntityMatch AdsorptionMatch
	{
		get
		{
			if (_AdsorptionMatchInited)
			{
				return _AdsorptionMatchCache;
			}
			_AdsorptionMatchInited = true;
			if (FbInstance != null)
			{
				_AdsorptionMatchCache = IEntityMatch.Create(FbInstance.AdsorptionMatch);
			}
			else
			{
				_AdsorptionMatchCache = PocoInterface?.AdsorptionMatch;
			}
			return _AdsorptionMatchCache;
		}
		set
		{
			GetOrCreatePoco().AdsorptionMatch = value;
			_AdsorptionMatchInited = false;
		}
	}

	public virtual IEntityMatch ActiveMatch
	{
		get
		{
			if (_ActiveMatchInited)
			{
				return _ActiveMatchCache;
			}
			_ActiveMatchInited = true;
			if (FbInstance != null)
			{
				_ActiveMatchCache = IEntityMatch.Create(FbInstance.ActiveMatch);
			}
			else
			{
				_ActiveMatchCache = PocoInterface?.ActiveMatch;
			}
			return _ActiveMatchCache;
		}
		set
		{
			GetOrCreatePoco().ActiveMatch = value;
			_ActiveMatchInited = false;
		}
	}

	public virtual bool IsSilent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsSilent;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsSilent;
		}
		set
		{
			GetOrCreatePoco().IsSilent = value;
		}
	}

	public virtual bool IsDestroy
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDestroy;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsDestroy;
		}
		set
		{
			GetOrCreatePoco().IsDestroy = value;
		}
	}

	public virtual IItemChangeAdsorbateState? ChangeAdsorbateState
	{
		get
		{
			if (_ChangeAdsorbateStateInited)
			{
				return _ChangeAdsorbateStateCache;
			}
			_ChangeAdsorbateStateInited = true;
			if (FbInstance != null)
			{
				_ChangeAdsorbateStateCache = IItemChangeAdsorbateState.Create(FbInstance.ChangeAdsorbateState);
			}
			else
			{
				_ChangeAdsorbateStateCache = PocoInterface?.ChangeAdsorbateState;
			}
			return _ChangeAdsorbateStateCache;
		}
		set
		{
			GetOrCreatePoco().ChangeAdsorbateState = value;
			_ChangeAdsorbateStateInited = false;
		}
	}

	private ItemFoundation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ItemFoundation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ItemFoundation_SetValue());
	}

	public static ItemFoundation Create(Aki.TDConfigMgr.Component.Fb.ItemFoundation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ItemFoundation
		{
			FbInstance = instance
		};
	}

	public static ItemFoundation CreateFromSetValue(ItemFoundation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ItemFoundation
		{
			PocoInterface = value
		};
	}

	public new ItemFoundation_SetValue ToSetValue()
	{
		return new ItemFoundation_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			AdsorptionPoint = AdsorptionPoint,
			AdsorptionMatch = AdsorptionMatch,
			ActiveMatch = ActiveMatch,
			IsSilent = IsSilent,
			IsDestroy = IsDestroy,
			ChangeAdsorbateState = ChangeAdsorbateState
		};
	}
}
