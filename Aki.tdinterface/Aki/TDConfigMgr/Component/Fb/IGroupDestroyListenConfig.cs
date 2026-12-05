using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGroupDestroyListenConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGroupDestroyListenConfig Instance;

	private List<ActionInfo> _OnTriggerActionsCache;

	private bool _OnTriggerActionsInited;

	private IChangeTemplateInstanceStateConfig? _ChangeInstanceStateConfigCache;

	private bool _ChangeInstanceStateConfigInited;

	public virtual ETemplateEntityGroupType GroupType => (ETemplateEntityGroupType)Instance.GroupType;

	public virtual List<ActionInfo> OnTriggerActions
	{
		get
		{
			if (_OnTriggerActionsInited)
			{
				return _OnTriggerActionsCache;
			}
			_OnTriggerActionsInited = true;
			int onTriggerActionsLength = Instance.OnTriggerActionsLength;
			_OnTriggerActionsCache = new List<ActionInfo>(onTriggerActionsLength);
			for (int i = 0; i < onTriggerActionsLength; i++)
			{
				_OnTriggerActionsCache.Add(ActionInfo.Create(Instance.OnTriggerActions(i)));
			}
			return _OnTriggerActionsCache;
		}
	}

	public virtual IChangeTemplateInstanceStateConfig? ChangeInstanceStateConfig
	{
		get
		{
			if (_ChangeInstanceStateConfigInited)
			{
				return _ChangeInstanceStateConfigCache;
			}
			_ChangeInstanceStateConfigInited = true;
			_ChangeInstanceStateConfigCache = IChangeTemplateInstanceStateConfig.Create(Instance.ChangeInstanceStateConfig);
			return _ChangeInstanceStateConfigCache;
		}
	}

	public static IGroupDestroyListenConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IGroupDestroyListenConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGroupDestroyListenConfig
		{
			Instance = instance.Value
		};
	}
}
