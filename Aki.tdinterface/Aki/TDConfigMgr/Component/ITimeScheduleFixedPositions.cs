using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITimeScheduleFixedPositions : ITimeScheduleRefreshPosition
{
	protected new Aki.TDConfigMgr.Component.Fb.ITimeScheduleFixedPositions? FbInstance;

	protected new ITimeScheduleFixedPositions_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.PosA> _PositionsCache;

	private bool _PositionsInited;

	public override ETimeScheduleRefreshPositionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETimeScheduleRefreshPositionType.FixedPositions;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.PosA> Positions
	{
		get
		{
			if (_PositionsInited)
			{
				return _PositionsCache;
			}
			_PositionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.PosA> positions = FbInstance.Positions;
				if (positions != null)
				{
					_PositionsCache = new List<Aki.TDConfigMgr.Action.PosA>(positions.Count);
					for (int i = 0; i < positions.Count; i++)
					{
						_PositionsCache.Add(Aki.TDConfigMgr.Action.PosA.Create(positions[i]));
					}
				}
			}
			else
			{
				_PositionsCache = PocoInterface?.Positions;
			}
			return _PositionsCache;
		}
		set
		{
			GetOrCreatePoco().Positions = value;
			_PositionsInited = false;
		}
	}

	private ITimeScheduleFixedPositions_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeScheduleFixedPositions 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeScheduleFixedPositions_SetValue());
	}

	public static ITimeScheduleFixedPositions Create(Aki.TDConfigMgr.Component.Fb.ITimeScheduleFixedPositions? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeScheduleFixedPositions
		{
			FbInstance = instance
		};
	}

	public static ITimeScheduleFixedPositions CreateFromSetValue(ITimeScheduleFixedPositions_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeScheduleFixedPositions
		{
			PocoInterface = value
		};
	}

	public new ITimeScheduleFixedPositions_SetValue ToSetValue()
	{
		return new ITimeScheduleFixedPositions_SetValue
		{
			Type = Type,
			Positions = Positions
		};
	}
}
