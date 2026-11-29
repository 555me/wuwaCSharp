using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInstrumentKeyConfigs
{
	protected Aki.TDConfigMgr.Action.Fb.IInstrumentKeyConfigs? FbInstance;

	protected IInstrumentKeyConfigs_SetValue? PocoInterface;

	private List<IInstrumentKeyAttribute> _GridsCache;

	private bool _GridsInited;

	private IInstrumentBoardSize _BoardSizeCache;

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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IInstrumentKeyAttribute> grids = FbInstance.Grids;
				if (grids != null)
				{
					_GridsCache = new List<IInstrumentKeyAttribute>(grids.Count);
					for (int i = 0; i < grids.Count; i++)
					{
						_GridsCache.Add(IInstrumentKeyAttribute.Create(grids[i]));
					}
				}
			}
			else
			{
				_GridsCache = PocoInterface?.Grids;
			}
			return _GridsCache;
		}
		set
		{
			GetOrCreatePoco().Grids = value;
			_GridsInited = false;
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
			if (FbInstance != null)
			{
				_BoardSizeCache = IInstrumentBoardSize.Create(FbInstance.BoardSize);
			}
			else
			{
				_BoardSizeCache = PocoInterface?.BoardSize;
			}
			return _BoardSizeCache;
		}
		set
		{
			GetOrCreatePoco().BoardSize = value;
			_BoardSizeInited = false;
		}
	}

	private IInstrumentKeyConfigs_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInstrumentKeyConfigs 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInstrumentKeyConfigs_SetValue());
	}

	public static IInstrumentKeyConfigs Create(Aki.TDConfigMgr.Action.Fb.IInstrumentKeyConfigs? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInstrumentKeyConfigs
		{
			FbInstance = instance
		};
	}

	public static IInstrumentKeyConfigs CreateFromSetValue(IInstrumentKeyConfigs_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInstrumentKeyConfigs
		{
			PocoInterface = value
		};
	}

	public IInstrumentKeyConfigs_SetValue ToSetValue()
	{
		return new IInstrumentKeyConfigs_SetValue
		{
			Grids = Grids,
			BoardSize = BoardSize
		};
	}
}
