using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ItemFoundation : IComponentBase
{
	private IItemFoundation Instance;

	private IAdsortTransform? _AdsorptionPointCache;

	private bool _AdsorptionPointInited;

	private IEntityMatch? _AdsorptionMatchCache;

	private bool _AdsorptionMatchInited;

	private IEntityMatch? _ActiveMatchCache;

	private bool _ActiveMatchInited;

	private IItemChangeAdsorbateState? _ChangeAdsorbateStateCache;

	private bool _ChangeAdsorbateStateInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual IAdsortTransform AdsorptionPoint
	{
		get
		{
			if (_AdsorptionPointInited)
			{
				return _AdsorptionPointCache;
			}
			_AdsorptionPointInited = true;
			_AdsorptionPointCache = IAdsortTransform.Create(Instance.AdsorptionPoint);
			return _AdsorptionPointCache;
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
			_AdsorptionMatchCache = IEntityMatch.Create(Instance.AdsorptionMatch);
			return _AdsorptionMatchCache;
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
			_ActiveMatchCache = IEntityMatch.Create(Instance.ActiveMatch);
			return _ActiveMatchCache;
		}
	}

	public virtual bool IsSilent => Instance.IsSilent;

	public virtual bool IsDestroy => Instance.IsDestroy;

	public virtual IItemChangeAdsorbateState? ChangeAdsorbateState
	{
		get
		{
			if (_ChangeAdsorbateStateInited)
			{
				return _ChangeAdsorbateStateCache;
			}
			_ChangeAdsorbateStateInited = true;
			_ChangeAdsorbateStateCache = IItemChangeAdsorbateState.Create(Instance.ChangeAdsorbateState);
			return _ChangeAdsorbateStateCache;
		}
	}

	public static ItemFoundation Create(IItemFoundation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ItemFoundation
		{
			Instance = instance.Value
		};
	}
}
