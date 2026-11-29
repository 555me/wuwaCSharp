using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetAreaTimeLock : ISetAreaTimeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetAreaTimeLock? FbInstance;

	protected new ISetAreaTimeLock_SetValue? PocoInterface;

	private IFixedTime _LockTimeCache;

	private bool _LockTimeInited;

	public override ESetAreaTime Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetAreaTime.Lock;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> AreaIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaIds;
			}
			return PocoInterface?.AreaIds;
		}
		set
		{
			GetOrCreatePoco().AreaIds = value;
		}
	}

	public virtual IFixedTime LockTime
	{
		get
		{
			if (_LockTimeInited)
			{
				return _LockTimeCache;
			}
			_LockTimeInited = true;
			if (FbInstance != null)
			{
				_LockTimeCache = IFixedTime.Create(FbInstance.LockTime);
			}
			else
			{
				_LockTimeCache = PocoInterface?.LockTime;
			}
			return _LockTimeCache;
		}
		set
		{
			GetOrCreatePoco().LockTime = value;
			_LockTimeInited = false;
		}
	}

	private ISetAreaTimeLock_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetAreaTimeLock 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetAreaTimeLock_SetValue());
	}

	public static ISetAreaTimeLock Create(Aki.TDConfigMgr.Action.Fb.ISetAreaTimeLock? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetAreaTimeLock
		{
			FbInstance = instance
		};
	}

	public static ISetAreaTimeLock CreateFromSetValue(ISetAreaTimeLock_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetAreaTimeLock
		{
			PocoInterface = value
		};
	}

	public new ISetAreaTimeLock_SetValue ToSetValue()
	{
		return new ISetAreaTimeLock_SetValue
		{
			Type = Type,
			AreaIds = AreaIds,
			LockTime = LockTime
		};
	}
}
