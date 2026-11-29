using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterNpcInteractionEnableConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterNpcInteractionEnableConfig Instance;

	private List<Aki.TDConfigMgr.Component.IMonsterNpcInteractionConfig> _InteractionsCache;

	private bool _InteractionsInited;

	public virtual List<Aki.TDConfigMgr.Component.IMonsterNpcInteractionConfig> Interactions
	{
		get
		{
			if (_InteractionsInited)
			{
				return _InteractionsCache;
			}
			_InteractionsInited = true;
			_InteractionsCache = ComponentReadHelper.ReadIMonsterNpcInteractionEnableConfig_Interactions(Instance);
			return _InteractionsCache;
		}
	}

	public static IMonsterNpcInteractionEnableConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterNpcInteractionEnableConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterNpcInteractionEnableConfig
		{
			Instance = instance.Value
		};
	}
}
