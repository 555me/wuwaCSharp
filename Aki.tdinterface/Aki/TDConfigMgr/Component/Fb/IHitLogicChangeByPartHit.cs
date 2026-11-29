using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitLogicChangeByPartHit : IHitLogicType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicChangeByPartHit Instance;

	private List<IPartHitConfig> _PartHitConfigCache;

	private bool _PartHitConfigInited;

	public override EHitLogicType Type => (EHitLogicType)Instance.Type;

	public virtual List<IPartHitConfig> PartHitConfig
	{
		get
		{
			if (_PartHitConfigInited)
			{
				return _PartHitConfigCache;
			}
			_PartHitConfigInited = true;
			int partHitConfigLength = Instance.PartHitConfigLength;
			_PartHitConfigCache = new List<IPartHitConfig>(partHitConfigLength);
			for (int i = 0; i < partHitConfigLength; i++)
			{
				_PartHitConfigCache.Add(IPartHitConfig.Create(Instance.PartHitConfig(i)));
			}
			return _PartHitConfigCache;
		}
	}

	public static IHitLogicChangeByPartHit Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicChangeByPartHit? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitLogicChangeByPartHit
		{
			Instance = instance.Value
		};
	}
}
