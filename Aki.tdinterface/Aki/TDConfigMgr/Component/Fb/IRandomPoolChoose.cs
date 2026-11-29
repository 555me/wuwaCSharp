using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRandomPoolChoose : IMonsterChooseType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRandomPoolChoose Instance;

	private List<IRandomPoolConfig> _RandomPoolConfigsCache;

	private bool _RandomPoolConfigsInited;

	public override EMonsterChooseType Type => (EMonsterChooseType)Instance.Type;

	public virtual List<IRandomPoolConfig> RandomPoolConfigs
	{
		get
		{
			if (_RandomPoolConfigsInited)
			{
				return _RandomPoolConfigsCache;
			}
			_RandomPoolConfigsInited = true;
			int randomPoolConfigsLength = Instance.RandomPoolConfigsLength;
			_RandomPoolConfigsCache = new List<IRandomPoolConfig>(randomPoolConfigsLength);
			for (int i = 0; i < randomPoolConfigsLength; i++)
			{
				_RandomPoolConfigsCache.Add(IRandomPoolConfig.Create(Instance.RandomPoolConfigs(i)));
			}
			return _RandomPoolConfigsCache;
		}
	}

	public static IRandomPoolChoose Create(Aki.UniverseEditor.Interface.Fbs.Component.IRandomPoolChoose? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRandomPoolChoose
		{
			Instance = instance.Value
		};
	}
}
