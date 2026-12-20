using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOption Instance;

	private IChangeIcon? _ChangeIconCache;

	private bool _ChangeIconInited;

	private List<ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	private Aki.TDConfigMgr.Action.ITalkOptionPreConditionBase _PreConditionCache;

	private bool _PreConditionInited;

	private IOptionLockTip? _OptionLockTipCache;

	private bool _OptionLockTipInited;

	private Aki.TDConfigMgr.Action.ITalkOptionParamType _TypeParamsCache;

	private bool _TypeParamsInited;

	private ITalkOptionFocusPerformance? _FocusPerformanceCache;

	private bool _FocusPerformanceInited;

	public virtual string? TidTalkOption => Instance.TidTalkOption;

	public virtual int? TextId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TextId;
		}
	}

	public virtual int? PlotLineId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.PlotLineId;
		}
	}

	public virtual string? PlotLineKey => Instance.PlotLineKey;

	public virtual int? Icon
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.Icon;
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
			_ChangeIconCache = IChangeIcon.Create(Instance.ChangeIcon);
			return _ChangeIconCache;
		}
	}

	public virtual bool? ReadMarkEnabled
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.ReadMarkEnabled;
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
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			int actionsLength = Instance.ActionsLength;
			_ActionsCache = new List<ActionInfo>(actionsLength);
			for (int i = 0; i < actionsLength; i++)
			{
				_ActionsCache.Add(ActionInfo.Create(Instance.Actions(i)));
			}
			return _ActionsCache;
		}
	}

	public virtual ETalkOptionStyle? OptionStyle
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return (ETalkOptionStyle)Instance.OptionStyle;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ITalkOptionPreConditionBase PreCondition
	{
		get
		{
			if (_PreConditionInited)
			{
				return _PreConditionCache;
			}
			_PreConditionInited = true;
			_PreConditionCache = ActionReadHelper.ReadITalkOption_PreCondition(Instance);
			return _PreConditionCache;
		}
	}

	public virtual bool? _Folded
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance._Folded;
		}
	}

	public virtual EEditFlag? _EditFlag
	{
		get
		{
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			return (EEditFlag)Instance._EditFlag;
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
			_OptionLockTipCache = IOptionLockTip.Create(Instance.OptionLockTip);
			return _OptionLockTipCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ITalkOptionParamType TypeParams
	{
		get
		{
			if (_TypeParamsInited)
			{
				return _TypeParamsCache;
			}
			_TypeParamsInited = true;
			_TypeParamsCache = ActionReadHelper.ReadITalkOption_TypeParams(Instance);
			return _TypeParamsCache;
		}
	}

	public virtual bool? HiddenOption
	{
		get
		{
			if ((Instance.NullMask & 0x100) == 0)
			{
				return null;
			}
			return Instance.HiddenOption;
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
			_FocusPerformanceCache = ITalkOptionFocusPerformance.Create(Instance.FocusPerformance);
			return _FocusPerformanceCache;
		}
	}

	public virtual string? EdOptionComment => null;

	public static ITalkOption Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOption
		{
			Instance = instance.Value
		};
	}
}
