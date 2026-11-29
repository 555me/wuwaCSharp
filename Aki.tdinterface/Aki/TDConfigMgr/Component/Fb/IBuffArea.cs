using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBuffArea : IEffectAreaMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBuffArea Instance;

	private List<IBuffAreaStateConfig> _BuffConfigsCache;

	private bool _BuffConfigsInited;

	public override EEffectAreaType Type => (EEffectAreaType)Instance.Type;

	public virtual List<IBuffAreaStateConfig> BuffConfigs
	{
		get
		{
			if (_BuffConfigsInited)
			{
				return _BuffConfigsCache;
			}
			_BuffConfigsInited = true;
			int buffConfigsLength = Instance.BuffConfigsLength;
			_BuffConfigsCache = new List<IBuffAreaStateConfig>(buffConfigsLength);
			for (int i = 0; i < buffConfigsLength; i++)
			{
				_BuffConfigsCache.Add(IBuffAreaStateConfig.Create(Instance.BuffConfigs(i)));
			}
			return _BuffConfigsCache;
		}
	}

	public static IBuffArea Create(Aki.UniverseEditor.Interface.Fbs.Component.IBuffArea? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBuffArea
		{
			Instance = instance.Value
		};
	}
}
