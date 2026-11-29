using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITemplateMatrixRow
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITemplateMatrixRow Instance;

	private List<ISpawnTemplateEntityConfig> _ItemsCache;

	private bool _ItemsInited;

	public virtual List<ISpawnTemplateEntityConfig> Items
	{
		get
		{
			if (_ItemsInited)
			{
				return _ItemsCache;
			}
			_ItemsInited = true;
			int itemsLength = Instance.ItemsLength;
			_ItemsCache = new List<ISpawnTemplateEntityConfig>(itemsLength);
			for (int i = 0; i < itemsLength; i++)
			{
				_ItemsCache.Add(ISpawnTemplateEntityConfig.Create(Instance.Items(i)));
			}
			return _ItemsCache;
		}
	}

	public static ITemplateMatrixRow Create(Aki.UniverseEditor.Interface.Fbs.Component.ITemplateMatrixRow? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITemplateMatrixRow
		{
			Instance = instance.Value
		};
	}
}
