using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ElementalEffectComponent : IComponentBase
{
	private IElementalEffectComponent Instance;

	private Aki.TDConfigMgr.Component.IElementalMatchBase _MatchConfigCache;

	private bool _MatchConfigInited;

	private Aki.TDConfigMgr.Component.IElementalRangeTypeBase _RangeCache;

	private bool _RangeInited;

	private List<IElementalMatchActions>? _OnActiveEffectActionsCache;

	private bool _OnActiveEffectActionsInited;

	private List<IElementalMatchActions>? _OnLoseEffectActionsCache;

	private bool _OnLoseEffectActionsInited;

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

	public virtual Aki.TDConfigMgr.Component.IElementalMatchBase MatchConfig
	{
		get
		{
			if (_MatchConfigInited)
			{
				return _MatchConfigCache;
			}
			_MatchConfigInited = true;
			_MatchConfigCache = ComponentReadHelper.ReadElementalEffectComponent_MatchConfig(Instance);
			return _MatchConfigCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IElementalRangeTypeBase Range
	{
		get
		{
			if (_RangeInited)
			{
				return _RangeCache;
			}
			_RangeInited = true;
			_RangeCache = ComponentReadHelper.ReadElementalEffectComponent_Range(Instance);
			return _RangeCache;
		}
	}

	public virtual List<IElementalMatchActions>? OnActiveEffectActions
	{
		get
		{
			if (_OnActiveEffectActionsInited)
			{
				return _OnActiveEffectActionsCache;
			}
			_OnActiveEffectActionsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int onActiveEffectActionsLength = Instance.OnActiveEffectActionsLength;
			_OnActiveEffectActionsCache = new List<IElementalMatchActions>(onActiveEffectActionsLength);
			for (int i = 0; i < onActiveEffectActionsLength; i++)
			{
				_OnActiveEffectActionsCache.Add(IElementalMatchActions.Create(Instance.OnActiveEffectActions(i)));
			}
			return _OnActiveEffectActionsCache;
		}
	}

	public virtual List<IElementalMatchActions>? OnLoseEffectActions
	{
		get
		{
			if (_OnLoseEffectActionsInited)
			{
				return _OnLoseEffectActionsCache;
			}
			_OnLoseEffectActionsInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int onLoseEffectActionsLength = Instance.OnLoseEffectActionsLength;
			_OnLoseEffectActionsCache = new List<IElementalMatchActions>(onLoseEffectActionsLength);
			for (int i = 0; i < onLoseEffectActionsLength; i++)
			{
				_OnLoseEffectActionsCache.Add(IElementalMatchActions.Create(Instance.OnLoseEffectActions(i)));
			}
			return _OnLoseEffectActionsCache;
		}
	}

	public static ElementalEffectComponent Create(IElementalEffectComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ElementalEffectComponent
		{
			Instance = instance.Value
		};
	}
}
