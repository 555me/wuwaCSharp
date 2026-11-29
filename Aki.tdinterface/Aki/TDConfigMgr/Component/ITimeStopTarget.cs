using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITimeStopTarget
{
	protected Aki.TDConfigMgr.Component.Fb.ITimeStopTarget? FbInstance;

	protected ITimeStopTarget_SetValue? PocoInterface;

	private IDynamicEntityMatch _EntityMatchCache;

	private bool _EntityMatchInited;

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	public virtual IDynamicEntityMatch? EntityMatch
	{
		get
		{
			if (_EntityMatchInited)
			{
				return _EntityMatchCache;
			}
			_EntityMatchInited = true;
			if (FbInstance != null)
			{
				_EntityMatchCache = IDynamicEntityMatch.Create(FbInstance.EntityMatch);
			}
			else
			{
				_EntityMatchCache = PocoInterface?.EntityMatch;
			}
			return _EntityMatchCache;
		}
		set
		{
			GetOrCreatePoco().EntityMatch = value;
			_EntityMatchInited = false;
		}
	}

	private ITimeStopTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeStopTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeStopTarget_SetValue());
	}

	public static ITimeStopTarget Create(Aki.TDConfigMgr.Component.Fb.ITimeStopTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeStopTarget
		{
			FbInstance = instance
		};
	}

	public static ITimeStopTarget CreateFromSetValue(ITimeStopTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeStopTarget
		{
			PocoInterface = value
		};
	}

	public ITimeStopTarget_SetValue ToSetValue()
	{
		return new ITimeStopTarget_SetValue
		{
			EntityIds = EntityIds,
			EntityMatch = EntityMatch
		};
	}
}
