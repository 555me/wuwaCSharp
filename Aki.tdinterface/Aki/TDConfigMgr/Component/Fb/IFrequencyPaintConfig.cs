using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFrequencyPaintConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFrequencyPaintConfig Instance;

	private Aki.TDConfigMgr.Component.IFrequencyPaintLineBase _LineTypeCache;

	private bool _LineTypeInited;

	private List<ActionInfo> _SuccessActionsCache;

	private bool _SuccessActionsInited;

	public virtual string EntityState => Instance.EntityState;

	public virtual Aki.TDConfigMgr.Component.IFrequencyPaintLineBase LineType
	{
		get
		{
			if (_LineTypeInited)
			{
				return _LineTypeCache;
			}
			_LineTypeInited = true;
			_LineTypeCache = ComponentReadHelper.ReadIFrequencyPaintConfig_LineType(Instance);
			return _LineTypeCache;
		}
	}

	public virtual List<ActionInfo> SuccessActions
	{
		get
		{
			if (_SuccessActionsInited)
			{
				return _SuccessActionsCache;
			}
			_SuccessActionsInited = true;
			int successActionsLength = Instance.SuccessActionsLength;
			_SuccessActionsCache = new List<ActionInfo>(successActionsLength);
			for (int i = 0; i < successActionsLength; i++)
			{
				_SuccessActionsCache.Add(ActionInfo.Create(Instance.SuccessActions(i)));
			}
			return _SuccessActionsCache;
		}
	}

	public static IFrequencyPaintConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IFrequencyPaintConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFrequencyPaintConfig
		{
			Instance = instance.Value
		};
	}
}
