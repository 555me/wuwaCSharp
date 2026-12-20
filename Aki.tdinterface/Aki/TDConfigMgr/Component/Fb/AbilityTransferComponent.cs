using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class AbilityTransferComponent : IComponentBase
{
	private IAbilityTransferComponent Instance;

	private List<IAbilityTransferStateConfig> _StateConfigsCache;

	private bool _StateConfigsInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<IAbilityTransferStateConfig> StateConfigs
	{
		get
		{
			if (_StateConfigsInited)
			{
				return _StateConfigsCache;
			}
			_StateConfigsInited = true;
			int stateConfigsLength = Instance.StateConfigsLength;
			_StateConfigsCache = new List<IAbilityTransferStateConfig>(stateConfigsLength);
			for (int i = 0; i < stateConfigsLength; i++)
			{
				_StateConfigsCache.Add(IAbilityTransferStateConfig.Create(Instance.StateConfigs(i)));
			}
			return _StateConfigsCache;
		}
	}

	public static AbilityTransferComponent Create(IAbilityTransferComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AbilityTransferComponent
		{
			Instance = instance.Value
		};
	}
}
