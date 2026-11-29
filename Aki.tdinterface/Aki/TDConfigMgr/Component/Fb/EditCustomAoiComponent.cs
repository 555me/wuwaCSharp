using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class EditCustomAoiComponent : IComponentBase
{
	private IEditCustomAoiComponent Instance;

	private List<int> _EntitiesCache;

	private bool _EntitiesInited;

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

	public virtual List<int> Entities
	{
		get
		{
			if (_EntitiesInited)
			{
				return _EntitiesCache;
			}
			_EntitiesInited = true;
			int entitiesLength = Instance.EntitiesLength;
			_EntitiesCache = new List<int>(entitiesLength);
			for (int i = 0; i < entitiesLength; i++)
			{
				_EntitiesCache.Add(Instance.Entities(i));
			}
			return _EntitiesCache;
		}
	}

	public static EditCustomAoiComponent Create(IEditCustomAoiComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EditCustomAoiComponent
		{
			Instance = instance.Value
		};
	}
}
