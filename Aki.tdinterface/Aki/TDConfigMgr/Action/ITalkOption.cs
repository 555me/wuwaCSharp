using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOption
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkOption? FbInstance;

	protected ITalkOption_SetValue? PocoInterface;

	private IChangeIcon _ChangeIconCache;

	private bool _ChangeIconInited;

	private List<ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	private IOptionLockTip _OptionLockTipCache;

	private bool _OptionLockTipInited;

	private ITalkOptionFocusPerformance _FocusPerformanceCache;

	private bool _FocusPerformanceInited;

	public virtual string? TidTalkOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidTalkOption;
			}
			return PocoInterface?.TidTalkOption;
		}
		set
		{
			GetOrCreatePoco().TidTalkOption = value;
		}
	}

	public virtual int? TextId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TextId;
			}
			return PocoInterface?.TextId;
		}
		set
		{
			GetOrCreatePoco().TextId = value;
		}
	}

	public virtual int? PlotLineId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlotLineId;
			}
			return PocoInterface?.PlotLineId;
		}
		set
		{
			GetOrCreatePoco().PlotLineId = value;
		}
	}

	public virtual string? PlotLineKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlotLineKey;
			}
			return PocoInterface?.PlotLineKey;
		}
		set
		{
			GetOrCreatePoco().PlotLineKey = value;
		}
	}

	public virtual int? Icon
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Icon;
			}
			return PocoInterface?.Icon;
		}
		set
		{
			GetOrCreatePoco().Icon = value;
		}
	}

	public virtual IChangeIcon? ChangeIcon
	{
		get
		{
			if (_ChangeIconInited)
			{
				return _ChangeIconCache;
			}
			_ChangeIconInited = true;
			if (FbInstance != null)
			{
				_ChangeIconCache = IChangeIcon.Create(FbInstance.ChangeIcon);
			}
			else
			{
				_ChangeIconCache = PocoInterface?.ChangeIcon;
			}
			return _ChangeIconCache;
		}
		set
		{
			GetOrCreatePoco().ChangeIcon = value;
			_ChangeIconInited = false;
		}
	}

	public virtual bool? ReadMarkEnabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ReadMarkEnabled;
			}
			return PocoInterface?.ReadMarkEnabled;
		}
		set
		{
			GetOrCreatePoco().ReadMarkEnabled = value;
		}
	}

	public virtual List<ActionInfo>? Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> actions = FbInstance.Actions;
				if (actions != null)
				{
					_ActionsCache = new List<ActionInfo>(actions.Count);
					for (int i = 0; i < actions.Count; i++)
					{
						_ActionsCache.Add(ActionInfo.Create(actions[i]));
					}
				}
			}
			else
			{
				_ActionsCache = PocoInterface?.Actions;
			}
			return _ActionsCache;
		}
		set
		{
			GetOrCreatePoco().Actions = value;
			_ActionsInited = false;
		}
	}

	public virtual ETalkOptionStyle? OptionStyle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OptionStyle;
			}
			return PocoInterface?.OptionStyle;
		}
		set
		{
			GetOrCreatePoco().OptionStyle = value;
		}
	}

	public virtual ITalkOptionPreConditionBase? PreCondition
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PreCondition;
			}
			return PocoInterface?.PreCondition;
		}
		set
		{
			GetOrCreatePoco().PreCondition = value;
		}
	}

	public virtual bool? _Folded
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._Folded;
			}
			return PocoInterface?._folded;
		}
		set
		{
			GetOrCreatePoco()._folded = value;
		}
	}

	public virtual EEditFlag? _EditFlag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._EditFlag;
			}
			return PocoInterface?._editFlag;
		}
		set
		{
			GetOrCreatePoco()._editFlag = value;
		}
	}

	public virtual IOptionLockTip? OptionLockTip
	{
		get
		{
			if (_OptionLockTipInited)
			{
				return _OptionLockTipCache;
			}
			_OptionLockTipInited = true;
			if (FbInstance != null)
			{
				_OptionLockTipCache = IOptionLockTip.Create(FbInstance.OptionLockTip);
			}
			else
			{
				_OptionLockTipCache = PocoInterface?.OptionLockTip;
			}
			return _OptionLockTipCache;
		}
		set
		{
			GetOrCreatePoco().OptionLockTip = value;
			_OptionLockTipInited = false;
		}
	}

	public virtual ITalkOptionParamType? TypeParams
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TypeParams;
			}
			return PocoInterface?.TypeParams;
		}
		set
		{
			GetOrCreatePoco().TypeParams = value;
		}
	}

	public virtual bool? HiddenOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HiddenOption;
			}
			return PocoInterface?.HiddenOption;
		}
		set
		{
			GetOrCreatePoco().HiddenOption = value;
		}
	}

	public virtual ITalkOptionFocusPerformance? FocusPerformance
	{
		get
		{
			if (_FocusPerformanceInited)
			{
				return _FocusPerformanceCache;
			}
			_FocusPerformanceInited = true;
			if (FbInstance != null)
			{
				_FocusPerformanceCache = ITalkOptionFocusPerformance.Create(FbInstance.FocusPerformance);
			}
			else
			{
				_FocusPerformanceCache = PocoInterface?.FocusPerformance;
			}
			return _FocusPerformanceCache;
		}
		set
		{
			GetOrCreatePoco().FocusPerformance = value;
			_FocusPerformanceInited = false;
		}
	}

	public virtual string? EdOptionComment
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdOptionComment;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdOptionComment = value;
		}
	}

	private ITalkOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOption_SetValue());
	}

	public static ITalkOption Create(Aki.TDConfigMgr.Action.Fb.ITalkOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOption
		{
			FbInstance = instance
		};
	}

	public static ITalkOption CreateFromSetValue(ITalkOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOption
		{
			PocoInterface = value
		};
	}

	public ITalkOption_SetValue ToSetValue()
	{
		return new ITalkOption_SetValue
		{
			TidTalkOption = TidTalkOption,
			TextId = TextId,
			PlotLineId = PlotLineId,
			PlotLineKey = PlotLineKey,
			Icon = Icon,
			ChangeIcon = ChangeIcon,
			ReadMarkEnabled = ReadMarkEnabled,
			Actions = Actions,
			OptionStyle = OptionStyle,
			PreCondition = PreCondition,
			_folded = _Folded,
			_editFlag = _EditFlag,
			OptionLockTip = OptionLockTip,
			TypeParams = TypeParams,
			HiddenOption = HiddenOption,
			FocusPerformance = FocusPerformance,
			EdOptionComment = EdOptionComment
		};
	}
}
