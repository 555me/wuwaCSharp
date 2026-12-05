using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityBatchRefreshMode
{
	protected Aki.TDConfigMgr.Component.Fb.IEntityBatchRefreshMode? FbInstance;

	protected IEntityBatchRefreshMode_SetValue? PocoInterface;

	private List<IEntityListBatch> _EntityBatchesCache;

	private bool _EntityBatchesInited;

	public virtual EEntityBatchRefreshMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEntityBatchRefreshMode.SequenceBatch;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IEntityListBatch> EntityBatches
	{
		get
		{
			if (_EntityBatchesInited)
			{
				return _EntityBatchesCache;
			}
			_EntityBatchesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityListBatch> entityBatches = FbInstance.EntityBatches;
				if (entityBatches != null)
				{
					_EntityBatchesCache = new List<IEntityListBatch>(entityBatches.Count);
					for (int i = 0; i < entityBatches.Count; i++)
					{
						_EntityBatchesCache.Add(IEntityListBatch.Create(entityBatches[i]));
					}
				}
			}
			else
			{
				_EntityBatchesCache = PocoInterface?.EntityBatches;
			}
			return _EntityBatchesCache;
		}
		set
		{
			GetOrCreatePoco().EntityBatches = value;
			_EntityBatchesInited = false;
		}
	}

	private IEntityBatchRefreshMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityBatchRefreshMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityBatchRefreshMode_SetValue());
	}

	public static IEntityBatchRefreshMode Create(Aki.TDConfigMgr.Component.Fb.IEntityBatchRefreshMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityBatchRefreshMode
		{
			FbInstance = instance
		};
	}

	public static IEntityBatchRefreshMode CreateFromSetValue(IEntityBatchRefreshMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityBatchRefreshMode
		{
			PocoInterface = value
		};
	}

	public IEntityBatchRefreshMode_SetValue ToSetValue()
	{
		return new IEntityBatchRefreshMode_SetValue
		{
			Type = Type,
			EntityBatches = EntityBatches
		};
	}
}
