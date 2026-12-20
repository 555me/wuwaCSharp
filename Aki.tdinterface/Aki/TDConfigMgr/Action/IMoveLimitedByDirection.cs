using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMoveLimitedByDirection : IMoveSceneItemType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMoveLimitedByDirection? FbInstance;

	protected new IMoveLimitedByDirection_SetValue? PocoInterface;

	private List<ILimitedMoveDirectionConfig>? _DirectionsCache;

	private bool _DirectionsInited;

	public override EMoveSceneItemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMoveSceneItemType.MoveToPoint;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ILimitedMoveDirectionConfig>? Directions
	{
		get
		{
			if (_DirectionsInited)
			{
				return _DirectionsCache;
			}
			_DirectionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ILimitedMoveDirectionConfig> directions = FbInstance.Directions;
				if (directions != null)
				{
					_DirectionsCache = new List<ILimitedMoveDirectionConfig>(directions.Count);
					for (int i = 0; i < directions.Count; i++)
					{
						_DirectionsCache.Add(ILimitedMoveDirectionConfig.Create(directions[i]));
					}
				}
			}
			else
			{
				_DirectionsCache = PocoInterface?.Directions;
			}
			return _DirectionsCache;
		}
		set
		{
			GetOrCreatePoco().Directions = value;
			_DirectionsInited = false;
		}
	}

	public virtual bool? StopOnCollision
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StopOnCollision;
			}
			return PocoInterface?.StopOnCollision;
		}
		set
		{
			GetOrCreatePoco().StopOnCollision = value;
		}
	}

	private IMoveLimitedByDirection_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMoveLimitedByDirection_SetValue());
	}

	public static IMoveLimitedByDirection Create(Aki.TDConfigMgr.Action.Fb.IMoveLimitedByDirection? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMoveLimitedByDirection
		{
			FbInstance = instance
		};
	}

	public static IMoveLimitedByDirection CreateFromSetValue(IMoveLimitedByDirection_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMoveLimitedByDirection
		{
			PocoInterface = value
		};
	}

	public new IMoveLimitedByDirection_SetValue ToSetValue()
	{
		return new IMoveLimitedByDirection_SetValue
		{
			Type = Type,
			Directions = Directions,
			StopOnCollision = StopOnCollision
		};
	}
}
