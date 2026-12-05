using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitLogicActionByHitType : IHitLogicType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicActionByHitType Instance;

	private List<IActionByHitTypeConfig> _ConfigsCache;

	private bool _ConfigsInited;

	public override EHitLogicType Type => (EHitLogicType)Instance.Type;

	public virtual List<IActionByHitTypeConfig> Configs
	{
		get
		{
			if (_ConfigsInited)
			{
				return _ConfigsCache;
			}
			_ConfigsInited = true;
			int configsLength = Instance.ConfigsLength;
			_ConfigsCache = new List<IActionByHitTypeConfig>(configsLength);
			for (int i = 0; i < configsLength; i++)
			{
				_ConfigsCache.Add(IActionByHitTypeConfig.Create(Instance.Configs(i)));
			}
			return _ConfigsCache;
		}
	}

	public static IHitLogicActionByHitType Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicActionByHitType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitLogicActionByHitType
		{
			Instance = instance.Value
		};
	}
}
