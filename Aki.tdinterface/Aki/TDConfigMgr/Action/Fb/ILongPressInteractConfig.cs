using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILongPressInteractConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILongPressInteractConfig Instance;

	private ILongPressEffectConfig? _PressEffectCache;

	private bool _PressEffectInited;

	private Aki.TDConfigMgr.Action.ILongPressInteractStyleConfig _StyleCache;

	private bool _StyleInited;

	private ILongPressButtonActionMapping? _LongPressButtonActionMappingCache;

	private bool _LongPressButtonActionMappingInited;

	private List<ActionInfo>? _LongPressStartActionsCache;

	private bool _LongPressStartActionsInited;

	private List<ActionInfo>? _LongPressInterruptedActionsCache;

	private bool _LongPressInterruptedActionsInited;

	private List<ActionInfo>? _LongPressSuccessActionsCache;

	private bool _LongPressSuccessActionsInited;

	private List<ILongPressProgressAction>? _LongPressProgressActionsCache;

	private bool _LongPressProgressActionsInited;

	public virtual float PressDuration => Instance.PressDuration;

	public virtual ILongPressEffectConfig? PressEffect
	{
		get
		{
			if (_PressEffectInited)
			{
				return _PressEffectCache;
			}
			_PressEffectInited = true;
			_PressEffectCache = ILongPressEffectConfig.Create(Instance.PressEffect);
			return _PressEffectCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ILongPressInteractStyleConfig Style
	{
		get
		{
			if (_StyleInited)
			{
				return _StyleCache;
			}
			_StyleInited = true;
			_StyleCache = ActionReadHelper.ReadILongPressInteractConfig_Style(Instance);
			return _StyleCache;
		}
	}

	public virtual bool? ResetFromCurrentProgress
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ResetFromCurrentProgress;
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
			_LongPressButtonActionMappingCache = ILongPressButtonActionMapping.Create(Instance.LongPressButtonActionMapping);
			return _LongPressButtonActionMappingCache;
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
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int longPressStartActionsLength = Instance.LongPressStartActionsLength;
			_LongPressStartActionsCache = new List<ActionInfo>(longPressStartActionsLength);
			for (int i = 0; i < longPressStartActionsLength; i++)
			{
				_LongPressStartActionsCache.Add(ActionInfo.Create(Instance.LongPressStartActions(i)));
			}
			return _LongPressStartActionsCache;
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
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int longPressInterruptedActionsLength = Instance.LongPressInterruptedActionsLength;
			_LongPressInterruptedActionsCache = new List<ActionInfo>(longPressInterruptedActionsLength);
			for (int i = 0; i < longPressInterruptedActionsLength; i++)
			{
				_LongPressInterruptedActionsCache.Add(ActionInfo.Create(Instance.LongPressInterruptedActions(i)));
			}
			return _LongPressInterruptedActionsCache;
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
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			int longPressSuccessActionsLength = Instance.LongPressSuccessActionsLength;
			_LongPressSuccessActionsCache = new List<ActionInfo>(longPressSuccessActionsLength);
			for (int i = 0; i < longPressSuccessActionsLength; i++)
			{
				_LongPressSuccessActionsCache.Add(ActionInfo.Create(Instance.LongPressSuccessActions(i)));
			}
			return _LongPressSuccessActionsCache;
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
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			int longPressProgressActionsLength = Instance.LongPressProgressActionsLength;
			_LongPressProgressActionsCache = new List<ILongPressProgressAction>(longPressProgressActionsLength);
			for (int i = 0; i < longPressProgressActionsLength; i++)
			{
				_LongPressProgressActionsCache.Add(ILongPressProgressAction.Create(Instance.LongPressProgressActions(i)));
			}
			return _LongPressProgressActionsCache;
		}
	}

	public static ILongPressInteractConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILongPressInteractConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILongPressInteractConfig
		{
			Instance = instance.Value
		};
	}
}
