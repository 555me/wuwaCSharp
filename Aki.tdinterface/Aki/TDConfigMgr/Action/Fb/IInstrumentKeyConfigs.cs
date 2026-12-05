using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInstrumentKeyConfigs
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentKeyConfigs Instance;

	private List<IInstrumentKeyAttribute> _GridsCache;

	private bool _GridsInited;

	private IInstrumentBoardSize? _BoardSizeCache;

	private bool _BoardSizeInited;

	public virtual List<IInstrumentKeyAttribute> Grids
	{
		get
		{
			if (_GridsInited)
			{
				return _GridsCache;
			}
			_GridsInited = true;
			int gridsLength = Instance.GridsLength;
			_GridsCache = new List<IInstrumentKeyAttribute>(gridsLength);
			for (int i = 0; i < gridsLength; i++)
			{
				_GridsCache.Add(IInstrumentKeyAttribute.Create(Instance.Grids(i)));
			}
			return _GridsCache;
		}
	}

	public virtual IInstrumentBoardSize BoardSize
	{
		get
		{
			if (_BoardSizeInited)
			{
				return _BoardSizeCache;
			}
			_BoardSizeInited = true;
			_BoardSizeCache = IInstrumentBoardSize.Create(Instance.BoardSize);
			return _BoardSizeCache;
		}
	}

	public static IInstrumentKeyConfigs Create(Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentKeyConfigs? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInstrumentKeyConfigs
		{
			Instance = instance.Value
		};
	}
}
