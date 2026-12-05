using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICheckFlowLookAt : IOverrideLookAtType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICheckFlowLookAt Instance;

	private List<ICheckFlowLookAtConfig> _CheckFlowLookAtConfigsCache;

	private bool _CheckFlowLookAtConfigsInited;

	public override EOverrideLookAtType Type => (EOverrideLookAtType)Instance.Type;

	public virtual List<ICheckFlowLookAtConfig> CheckFlowLookAtConfigs
	{
		get
		{
			if (_CheckFlowLookAtConfigsInited)
			{
				return _CheckFlowLookAtConfigsCache;
			}
			_CheckFlowLookAtConfigsInited = true;
			int checkFlowLookAtConfigsLength = Instance.CheckFlowLookAtConfigsLength;
			_CheckFlowLookAtConfigsCache = new List<ICheckFlowLookAtConfig>(checkFlowLookAtConfigsLength);
			for (int i = 0; i < checkFlowLookAtConfigsLength; i++)
			{
				_CheckFlowLookAtConfigsCache.Add(ICheckFlowLookAtConfig.Create(Instance.CheckFlowLookAtConfigs(i)));
			}
			return _CheckFlowLookAtConfigsCache;
		}
	}

	public static ICheckFlowLookAt Create(Aki.UniverseEditor.Interface.Fbs.Action.ICheckFlowLookAt? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckFlowLookAt
		{
			Instance = instance.Value
		};
	}
}
