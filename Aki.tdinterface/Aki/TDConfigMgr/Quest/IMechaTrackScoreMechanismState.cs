using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IMechaTrackScoreMechanismState : IMechaTrackScoreDetectionType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IMechaTrackScoreMechanismState? FbInstance;

	protected new IMechaTrackScoreMechanismState_SetValue? PocoInterface;

	private List<IMechaTrackScoreMechanismStateType> _MechanismStateTypesCache;

	private bool _MechanismStateTypesInited;

	public override EMechaTrackScoreDetectionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMechaTrackScoreDetectionType.StuntAction;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IMechaTrackScoreMechanismStateType> MechanismStateTypes
	{
		get
		{
			if (_MechanismStateTypesInited)
			{
				return _MechanismStateTypesCache;
			}
			_MechanismStateTypesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.IMechaTrackScoreMechanismStateType> mechanismStateTypes = FbInstance.MechanismStateTypes;
				if (mechanismStateTypes != null)
				{
					_MechanismStateTypesCache = new List<IMechaTrackScoreMechanismStateType>(mechanismStateTypes.Count);
					for (int i = 0; i < mechanismStateTypes.Count; i++)
					{
						_MechanismStateTypesCache.Add(IMechaTrackScoreMechanismStateType.Create(mechanismStateTypes[i]));
					}
				}
			}
			else
			{
				_MechanismStateTypesCache = PocoInterface?.MechanismStateTypes;
			}
			return _MechanismStateTypesCache;
		}
		set
		{
			GetOrCreatePoco().MechanismStateTypes = value;
			_MechanismStateTypesInited = false;
		}
	}

	private IMechaTrackScoreMechanismState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechaTrackScoreMechanismState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechaTrackScoreMechanismState_SetValue());
	}

	public static IMechaTrackScoreMechanismState Create(Aki.TDConfigMgr.Quest.Fb.IMechaTrackScoreMechanismState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechaTrackScoreMechanismState
		{
			FbInstance = instance
		};
	}

	public static IMechaTrackScoreMechanismState CreateFromSetValue(IMechaTrackScoreMechanismState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechaTrackScoreMechanismState
		{
			PocoInterface = value
		};
	}

	public new IMechaTrackScoreMechanismState_SetValue ToSetValue()
	{
		return new IMechaTrackScoreMechanismState_SetValue
		{
			Type = Type,
			MechanismStateTypes = MechanismStateTypes
		};
	}
}
