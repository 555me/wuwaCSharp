using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILongPressInteractConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ILongPressInteractConfig? FbInstance;

	protected ILongPressInteractConfig_SetValue? PocoInterface;

	private ILongPressEffectConfig _PressEffectCache;

	private bool _PressEffectInited;

	private ILongPressButtonActionMapping _LongPressButtonActionMappingCache;

	private bool _LongPressButtonActionMappingInited;

	private List<ActionInfo>? _LongPressStartActionsCache;

	private bool _LongPressStartActionsInited;

	private List<ActionInfo>? _LongPressInterruptedActionsCache;

	private bool _LongPressInterruptedActionsInited;

	private List<ActionInfo>? _LongPressSuccessActionsCache;

	private bool _LongPressSuccessActionsInited;

	private List<ILongPressProgressAction>? _LongPressProgressActionsCache;

	private bool _LongPressProgressActionsInited;

	public virtual float PressDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PressDuration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.PressDuration;
		}
		set
		{
			GetOrCreatePoco().PressDuration = value;
		}
	}

	public virtual ILongPressEffectConfig? PressEffect
	{
		get
		{
			if (_PressEffectInited)
			{
				return _PressEffectCache;
			}
			_PressEffectInited = true;
			if (FbInstance != null)
			{
				_PressEffectCache = ILongPressEffectConfig.Create(FbInstance.PressEffect);
			}
			else
			{
				_PressEffectCache = PocoInterface?.PressEffect;
			}
			return _PressEffectCache;
		}
		set
		{
			GetOrCreatePoco().PressEffect = value;
			_PressEffectInited = false;
		}
	}

	public virtual ILongPressInteractStyleConfig? Style
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Style;
			}
			return PocoInterface?.Style;
		}
		set
		{
			GetOrCreatePoco().Style = value;
		}
	}

	public virtual bool? ResetFromCurrentProgress
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ResetFromCurrentProgress;
			}
			return PocoInterface?.ResetFromCurrentProgress;
		}
		set
		{
			GetOrCreatePoco().ResetFromCurrentProgress = value;
		}
	}

	public virtual ILongPressButtonActionMapping? LongPressButtonActionMapping
	{
		get
		{
			if (_LongPressButtonActionMappingInited)
			{
				return _LongPressButtonActionMappingCache;
			}
			_LongPressButtonActionMappingInited = true;
			if (FbInstance != null)
			{
				_LongPressButtonActionMappingCache = ILongPressButtonActionMapping.Create(FbInstance.LongPressButtonActionMapping);
			}
			else
			{
				_LongPressButtonActionMappingCache = PocoInterface?.LongPressButtonActionMapping;
			}
			return _LongPressButtonActionMappingCache;
		}
		set
		{
			GetOrCreatePoco().LongPressButtonActionMapping = value;
			_LongPressButtonActionMappingInited = false;
		}
	}

	public virtual List<ActionInfo>? LongPressStartActions
	{
		get
		{
			if (_LongPressStartActionsInited)
			{
				return _LongPressStartActionsCache;
			}
			_LongPressStartActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> longPressStartActions = FbInstance.LongPressStartActions;
				if (longPressStartActions != null)
				{
					_LongPressStartActionsCache = new List<ActionInfo>(longPressStartActions.Count);
					for (int i = 0; i < longPressStartActions.Count; i++)
					{
						_LongPressStartActionsCache.Add(ActionInfo.Create(longPressStartActions[i]));
					}
				}
			}
			else
			{
				_LongPressStartActionsCache = PocoInterface?.LongPressStartActions;
			}
			return _LongPressStartActionsCache;
		}
		set
		{
			GetOrCreatePoco().LongPressStartActions = value;
			_LongPressStartActionsInited = false;
		}
	}

	public virtual List<ActionInfo>? LongPressInterruptedActions
	{
		get
		{
			if (_LongPressInterruptedActionsInited)
			{
				return _LongPressInterruptedActionsCache;
			}
			_LongPressInterruptedActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> longPressInterruptedActions = FbInstance.LongPressInterruptedActions;
				if (longPressInterruptedActions != null)
				{
					_LongPressInterruptedActionsCache = new List<ActionInfo>(longPressInterruptedActions.Count);
					for (int i = 0; i < longPressInterruptedActions.Count; i++)
					{
						_LongPressInterruptedActionsCache.Add(ActionInfo.Create(longPressInterruptedActions[i]));
					}
				}
			}
			else
			{
				_LongPressInterruptedActionsCache = PocoInterface?.LongPressInterruptedActions;
			}
			return _LongPressInterruptedActionsCache;
		}
		set
		{
			GetOrCreatePoco().LongPressInterruptedActions = value;
			_LongPressInterruptedActionsInited = false;
		}
	}

	public virtual List<ActionInfo>? LongPressSuccessActions
	{
		get
		{
			if (_LongPressSuccessActionsInited)
			{
				return _LongPressSuccessActionsCache;
			}
			_LongPressSuccessActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> longPressSuccessActions = FbInstance.LongPressSuccessActions;
				if (longPressSuccessActions != null)
				{
					_LongPressSuccessActionsCache = new List<ActionInfo>(longPressSuccessActions.Count);
					for (int i = 0; i < longPressSuccessActions.Count; i++)
					{
						_LongPressSuccessActionsCache.Add(ActionInfo.Create(longPressSuccessActions[i]));
					}
				}
			}
			else
			{
				_LongPressSuccessActionsCache = PocoInterface?.LongPressSuccessActions;
			}
			return _LongPressSuccessActionsCache;
		}
		set
		{
			GetOrCreatePoco().LongPressSuccessActions = value;
			_LongPressSuccessActionsInited = false;
		}
	}

	public virtual List<ILongPressProgressAction>? LongPressProgressActions
	{
		get
		{
			if (_LongPressProgressActionsInited)
			{
				return _LongPressProgressActionsCache;
			}
			_LongPressProgressActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ILongPressProgressAction> longPressProgressActions = FbInstance.LongPressProgressActions;
				if (longPressProgressActions != null)
				{
					_LongPressProgressActionsCache = new List<ILongPressProgressAction>(longPressProgressActions.Count);
					for (int i = 0; i < longPressProgressActions.Count; i++)
					{
						_LongPressProgressActionsCache.Add(ILongPressProgressAction.Create(longPressProgressActions[i]));
					}
				}
			}
			else
			{
				_LongPressProgressActionsCache = PocoInterface?.LongPressProgressActions;
			}
			return _LongPressProgressActionsCache;
		}
		set
		{
			GetOrCreatePoco().LongPressProgressActions = value;
			_LongPressProgressActionsInited = false;
		}
	}

	private ILongPressInteractConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILongPressInteractConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILongPressInteractConfig_SetValue());
	}

	public static ILongPressInteractConfig Create(Aki.TDConfigMgr.Action.Fb.ILongPressInteractConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILongPressInteractConfig
		{
			FbInstance = instance
		};
	}

	public static ILongPressInteractConfig CreateFromSetValue(ILongPressInteractConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILongPressInteractConfig
		{
			PocoInterface = value
		};
	}

	public ILongPressInteractConfig_SetValue ToSetValue()
	{
		return new ILongPressInteractConfig_SetValue
		{
			PressDuration = PressDuration,
			PressEffect = PressEffect,
			Style = Style,
			ResetFromCurrentProgress = ResetFromCurrentProgress,
			LongPressButtonActionMapping = LongPressButtonActionMapping,
			LongPressStartActions = LongPressStartActions,
			LongPressInterruptedActions = LongPressInterruptedActions,
			LongPressSuccessActions = LongPressSuccessActions,
			LongPressProgressActions = LongPressProgressActions
		};
	}
}
