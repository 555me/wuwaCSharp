using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBatchBulletItem
{
	protected Aki.TDConfigMgr.Component.Fb.IBatchBulletItem? FbInstance;

	protected IBatchBulletItem_SetValue? PocoInterface;

	private List<IBatchBulletCaster> _CasterListCache;

	private bool _CasterListInited;

	public virtual int Time
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Time;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Time;
		}
		set
		{
			GetOrCreatePoco().Time = value;
		}
	}

	public virtual List<IBatchBulletCaster> CasterList
	{
		get
		{
			if (_CasterListInited)
			{
				return _CasterListCache;
			}
			_CasterListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IBatchBulletCaster> casterList = FbInstance.CasterList;
				if (casterList != null)
				{
					_CasterListCache = new List<IBatchBulletCaster>(casterList.Count);
					for (int i = 0; i < casterList.Count; i++)
					{
						_CasterListCache.Add(IBatchBulletCaster.Create(casterList[i]));
					}
				}
			}
			else
			{
				_CasterListCache = PocoInterface?.CasterList;
			}
			return _CasterListCache;
		}
		set
		{
			GetOrCreatePoco().CasterList = value;
			_CasterListInited = false;
		}
	}

	private IBatchBulletItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBatchBulletItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBatchBulletItem_SetValue());
	}

	public static IBatchBulletItem Create(Aki.TDConfigMgr.Component.Fb.IBatchBulletItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBatchBulletItem
		{
			FbInstance = instance
		};
	}

	public static IBatchBulletItem CreateFromSetValue(IBatchBulletItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBatchBulletItem
		{
			PocoInterface = value
		};
	}

	public IBatchBulletItem_SetValue ToSetValue()
	{
		return new IBatchBulletItem_SetValue
		{
			Time = Time,
			CasterList = CasterList
		};
	}
}
