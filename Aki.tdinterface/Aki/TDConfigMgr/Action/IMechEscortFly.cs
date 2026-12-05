using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMechEscortFly : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMechEscortFly? FbInstance;

	protected new IMechEscortFly_SetValue? PocoInterface;

	private List<IMechEscortPoint> _EscortPointsCache;

	private bool _EscortPointsInited;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TargetEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetEntity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetEntity;
		}
		set
		{
			GetOrCreatePoco().TargetEntity = value;
		}
	}

	public virtual int TargetSpline
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetSpline;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetSpline;
		}
		set
		{
			GetOrCreatePoco().TargetSpline = value;
		}
	}

	public virtual List<IMechEscortPoint> EscortPoints
	{
		get
		{
			if (_EscortPointsInited)
			{
				return _EscortPointsCache;
			}
			_EscortPointsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IMechEscortPoint> escortPoints = FbInstance.EscortPoints;
				if (escortPoints != null)
				{
					_EscortPointsCache = new List<IMechEscortPoint>(escortPoints.Count);
					for (int i = 0; i < escortPoints.Count; i++)
					{
						_EscortPointsCache.Add(IMechEscortPoint.Create(escortPoints[i]));
					}
				}
			}
			else
			{
				_EscortPointsCache = PocoInterface?.EscortPoints;
			}
			return _EscortPointsCache;
		}
		set
		{
			GetOrCreatePoco().EscortPoints = value;
			_EscortPointsInited = false;
		}
	}

	private IMechEscortFly_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechEscortFly 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechEscortFly_SetValue());
	}

	public static IMechEscortFly Create(Aki.TDConfigMgr.Action.Fb.IMechEscortFly? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechEscortFly
		{
			FbInstance = instance
		};
	}

	public static IMechEscortFly CreateFromSetValue(IMechEscortFly_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechEscortFly
		{
			PocoInterface = value
		};
	}

	public new IMechEscortFly_SetValue ToSetValue()
	{
		return new IMechEscortFly_SetValue
		{
			Type = Type,
			TargetEntity = TargetEntity,
			TargetSpline = TargetSpline,
			EscortPoints = EscortPoints
		};
	}
}
