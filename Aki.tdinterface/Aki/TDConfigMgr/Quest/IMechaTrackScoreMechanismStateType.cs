using System;
using Aki.TDConfigMgr.Component;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IMechaTrackScoreMechanismStateType
{
	protected Aki.TDConfigMgr.Quest.Fb.IMechaTrackScoreMechanismStateType? FbInstance;

	protected IMechaTrackScoreMechanismStateType_SetValue? PocoInterface;

	private IStaticEntitiyMatch _EntitiyMatchCache;

	private bool _EntitiyMatchInited;

	public virtual IStaticEntitiyMatch EntitiyMatch
	{
		get
		{
			if (_EntitiyMatchInited)
			{
				return _EntitiyMatchCache;
			}
			_EntitiyMatchInited = true;
			if (FbInstance != null)
			{
				_EntitiyMatchCache = IStaticEntitiyMatch.Create(FbInstance.EntitiyMatch);
			}
			else
			{
				_EntitiyMatchCache = PocoInterface?.EntitiyMatch;
			}
			return _EntitiyMatchCache;
		}
		set
		{
			GetOrCreatePoco().EntitiyMatch = value;
			_EntitiyMatchInited = false;
		}
	}

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	public virtual int ScoreId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScoreId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ScoreId;
		}
		set
		{
			GetOrCreatePoco().ScoreId = value;
		}
	}

	private IMechaTrackScoreMechanismStateType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechaTrackScoreMechanismStateType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechaTrackScoreMechanismStateType_SetValue());
	}

	public static IMechaTrackScoreMechanismStateType Create(Aki.TDConfigMgr.Quest.Fb.IMechaTrackScoreMechanismStateType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechaTrackScoreMechanismStateType
		{
			FbInstance = instance
		};
	}

	public static IMechaTrackScoreMechanismStateType CreateFromSetValue(IMechaTrackScoreMechanismStateType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechaTrackScoreMechanismStateType
		{
			PocoInterface = value
		};
	}

	public IMechaTrackScoreMechanismStateType_SetValue ToSetValue()
	{
		return new IMechaTrackScoreMechanismStateType_SetValue
		{
			EntitiyMatch = EntitiyMatch,
			State = State,
			ScoreId = ScoreId
		};
	}
}
