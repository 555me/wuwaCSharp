using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHideSpecifyDataLayers : IHideGroupType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHideSpecifyDataLayers Instance;

	private List<int> _DataLayersCache;

	private bool _DataLayersInited;

	public override EHideType Type => (EHideType)Instance.Type;

	public virtual List<int> DataLayers
	{
		get
		{
			if (_DataLayersInited)
			{
				return _DataLayersCache;
			}
			_DataLayersInited = true;
			int dataLayersLength = Instance.DataLayersLength;
			_DataLayersCache = new List<int>(dataLayersLength);
			for (int i = 0; i < dataLayersLength; i++)
			{
				_DataLayersCache.Add(Instance.DataLayers(i));
			}
			return _DataLayersCache;
		}
	}

	public static IHideSpecifyDataLayers Create(Aki.UniverseEditor.Interface.Fbs.Action.IHideSpecifyDataLayers? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHideSpecifyDataLayers
		{
			Instance = instance.Value
		};
	}
}
