using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ElementalEffectComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ElementalEffectComponent? FbInstance;

	protected new ElementalEffectComponent_SetValue? PocoInterface;

	private List<IElementalMatchActions>? _OnActiveEffectActionsCache;

	private bool _OnActiveEffectActionsInited;

	private List<IElementalMatchActions>? _OnLoseEffectActionsCache;

	private bool _OnLoseEffectActionsInited;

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

	public virtual IElementalMatchBase MatchConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MatchConfig;
			}
			return PocoInterface?.MatchConfig;
		}
		set
		{
			GetOrCreatePoco().MatchConfig = value;
		}
	}

	public virtual IElementalRangeTypeBase Range
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Range;
			}
			return PocoInterface?.Range;
		}
		set
		{
			GetOrCreatePoco().Range = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IElementalMatchActions> onActiveEffectActions = FbInstance.OnActiveEffectActions;
				if (onActiveEffectActions != null)
				{
					_OnActiveEffectActionsCache = new List<IElementalMatchActions>(onActiveEffectActions.Count);
					for (int i = 0; i < onActiveEffectActions.Count; i++)
					{
						_OnActiveEffectActionsCache.Add(IElementalMatchActions.Create(onActiveEffectActions[i]));
					}
				}
			}
			else
			{
				_OnActiveEffectActionsCache = PocoInterface?.OnActiveEffectActions;
			}
			return _OnActiveEffectActionsCache;
		}
		set
		{
			GetOrCreatePoco().OnActiveEffectActions = value;
			_OnActiveEffectActionsInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IElementalMatchActions> onLoseEffectActions = FbInstance.OnLoseEffectActions;
				if (onLoseEffectActions != null)
				{
					_OnLoseEffectActionsCache = new List<IElementalMatchActions>(onLoseEffectActions.Count);
					for (int i = 0; i < onLoseEffectActions.Count; i++)
					{
						_OnLoseEffectActionsCache.Add(IElementalMatchActions.Create(onLoseEffectActions[i]));
					}
				}
			}
			else
			{
				_OnLoseEffectActionsCache = PocoInterface?.OnLoseEffectActions;
			}
			return _OnLoseEffectActionsCache;
		}
		set
		{
			GetOrCreatePoco().OnLoseEffectActions = value;
			_OnLoseEffectActionsInited = false;
		}
	}

	private ElementalEffectComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ElementalEffectComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ElementalEffectComponent_SetValue());
	}

	public static ElementalEffectComponent Create(Aki.TDConfigMgr.Component.Fb.ElementalEffectComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ElementalEffectComponent
		{
			FbInstance = instance
		};
	}

	public static ElementalEffectComponent CreateFromSetValue(ElementalEffectComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ElementalEffectComponent
		{
			PocoInterface = value
		};
	}

	public new ElementalEffectComponent_SetValue ToSetValue()
	{
		return new ElementalEffectComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			MatchConfig = MatchConfig,
			Range = Range,
			OnActiveEffectActions = OnActiveEffectActions,
			OnLoseEffectActions = OnLoseEffectActions
		};
	}
}
