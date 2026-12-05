using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class CombinedVisibleGroupComponent : IComponentBase
{
	private ICombinedVisibleGroupComponent Instance;

	private List<int> _AreaIdsCache;

	private bool _AreaIdsInited;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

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

	public virtual List<int> AreaIds
	{
		get
		{
			if (_AreaIdsInited)
			{
				return _AreaIdsCache;
			}
			_AreaIdsInited = true;
			int areaIdsLength = Instance.AreaIdsLength;
			_AreaIdsCache = new List<int>(areaIdsLength);
			for (int i = 0; i < areaIdsLength; i++)
			{
				_AreaIdsCache.Add(Instance.AreaIds(i));
			}
			return _AreaIdsCache;
		}
	}

	public virtual bool IncludeSubArea => Instance.IncludeSubArea;

	public virtual List<int> EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public static CombinedVisibleGroupComponent Create(ICombinedVisibleGroupComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CombinedVisibleGroupComponent
		{
			Instance = instance.Value
		};
	}
}
