using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoGear : IWuWaGoEntityBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoGear Instance;

	private List<int> _GridEntityIdsCache;

	private bool _GridEntityIdsInited;

	public override EWuWaGoEntityType Type => (EWuWaGoEntityType)Instance.Type;

	public virtual List<int> GridEntityIds
	{
		get
		{
			if (_GridEntityIdsInited)
			{
				return _GridEntityIdsCache;
			}
			_GridEntityIdsInited = true;
			int gridEntityIdsLength = Instance.GridEntityIdsLength;
			_GridEntityIdsCache = new List<int>(gridEntityIdsLength);
			for (int i = 0; i < gridEntityIdsLength; i++)
			{
				_GridEntityIdsCache.Add(Instance.GridEntityIds(i));
			}
			return _GridEntityIdsCache;
		}
	}

	public static IWuWaGoGear Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoGear? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoGear
		{
			Instance = instance.Value
		};
	}
}
