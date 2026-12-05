using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IComponentConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IComponentConfig Instance;

	private List<EAction> _BaseActionsCache;

	private bool _BaseActionsInited;

	public virtual List<EAction> BaseActions
	{
		get
		{
			if (_BaseActionsInited)
			{
				return _BaseActionsCache;
			}
			_BaseActionsInited = true;
			int baseActionsLength = Instance.BaseActionsLength;
			_BaseActionsCache = new List<EAction>(baseActionsLength);
			for (int i = 0; i < baseActionsLength; i++)
			{
				_BaseActionsCache.Add((EAction)Instance.BaseActions(i));
			}
			return _BaseActionsCache;
		}
	}

	public virtual string ActionsByComponent => Instance.ActionsByComponent;

	public static IComponentConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IComponentConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IComponentConfig
		{
			Instance = instance.Value
		};
	}
}
