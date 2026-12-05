using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcRandomGroup
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcRandomGroup? FbInstance;

	protected IPasserbyNpcRandomGroup_SetValue? PocoInterface;

	private List<IPasserbyNpcStandPos> _StandPositionsCache;

	private bool _StandPositionsInited;

	public virtual int Weight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Weight;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Weight;
		}
		set
		{
			GetOrCreatePoco().Weight = value;
		}
	}

	public virtual int NpcCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NpcCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.NpcCount;
		}
		set
		{
			GetOrCreatePoco().NpcCount = value;
		}
	}

	public virtual List<IPasserbyNpcStandPos> StandPositions
	{
		get
		{
			if (_StandPositionsInited)
			{
				return _StandPositionsCache;
			}
			_StandPositionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IPasserbyNpcStandPos> standPositions = FbInstance.StandPositions;
				if (standPositions != null)
				{
					_StandPositionsCache = new List<IPasserbyNpcStandPos>(standPositions.Count);
					for (int i = 0; i < standPositions.Count; i++)
					{
						_StandPositionsCache.Add(IPasserbyNpcStandPos.Create(standPositions[i]));
					}
				}
			}
			else
			{
				_StandPositionsCache = PocoInterface?.StandPositions;
			}
			return _StandPositionsCache;
		}
		set
		{
			GetOrCreatePoco().StandPositions = value;
			_StandPositionsInited = false;
		}
	}

	private IPasserbyNpcRandomGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcRandomGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcRandomGroup_SetValue());
	}

	public static IPasserbyNpcRandomGroup Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcRandomGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcRandomGroup
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcRandomGroup CreateFromSetValue(IPasserbyNpcRandomGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcRandomGroup
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcRandomGroup_SetValue ToSetValue()
	{
		return new IPasserbyNpcRandomGroup_SetValue
		{
			Weight = Weight,
			NpcCount = NpcCount,
			StandPositions = StandPositions
		};
	}
}
