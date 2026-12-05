using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInstrumentQteConfig_QteSequenceRow
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentQteConfig_QteSequenceRow Instance;

	private List<int> _ItemsCache;

	private bool _ItemsInited;

	public virtual List<int> Items
	{
		get
		{
			if (_ItemsInited)
			{
				return _ItemsCache;
			}
			_ItemsInited = true;
			int itemsLength = Instance.ItemsLength;
			_ItemsCache = new List<int>(itemsLength);
			for (int i = 0; i < itemsLength; i++)
			{
				_ItemsCache.Add(Instance.Items(i));
			}
			return _ItemsCache;
		}
	}

	public static IInstrumentQteConfig_QteSequenceRow Create(Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentQteConfig_QteSequenceRow? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInstrumentQteConfig_QteSequenceRow
		{
			Instance = instance.Value
		};
	}
}
